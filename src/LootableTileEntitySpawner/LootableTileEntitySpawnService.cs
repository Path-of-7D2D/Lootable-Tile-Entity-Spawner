using System;
using UnityEngine;
using UnityEngine.Scripting;

namespace LootableTileEntitySpawner
{
    [Preserve]
    public static class LootableTileEntitySpawnService
    {
        private const float SpawnDistance = 2.5f;
        private const int SearchRadius = 3;

        public static bool RequestSpawnInFrontOfPrimaryPlayer(string blockName, out string message)
        {
            message = null;

            if (GameManager.IsDedicatedServer)
            {
                message = "No local player exists on a dedicated server. Use 'ltes spawn <blockName> x y z [rotation]'.";
                return false;
            }

            World world = GameManager.Instance?.World;
            EntityPlayerLocal player = world?.GetPrimaryPlayer();
            if (world == null || player == null)
            {
                message = "No local player is available.";
                return false;
            }

            if (!TryGetLootableBlock(blockName, out Block block, out LootableTileEntityEntry entry, out message))
            {
                return false;
            }

            if (!TryFindPlacementInFront(player, block, out Vector3i blockPos, out byte rotation, out message))
            {
                return false;
            }

            if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
            {
                return TrySpawnAt(entry.BlockName, blockPos, rotation, player, out message);
            }

            SendServerSpawnCommand(entry.BlockName, blockPos, rotation);
            message = "Requested spawn for " + entry.BlockName + " at " + FormatPosition(blockPos) + ".";
            return true;
        }

        public static bool TrySpawnAt(string blockName, Vector3i blockPos, byte rotation, EntityAlive placingEntity, out string message)
        {
            message = null;

            if (GameManager.Instance?.World == null)
            {
                message = "No world is loaded.";
                return false;
            }

            if (!TryGetLootableBlock(blockName, out Block block, out LootableTileEntityEntry entry, out message))
            {
                return false;
            }

            BlockValue blockValue = block.ToBlockValue();
            blockValue.rotation = block.SupportsRotation(rotation) ? rotation : (byte)0;

            World world = GameManager.Instance.World;
            if (!block.CanPlaceBlockAt(world, blockPos, blockValue))
            {
                message = "Cannot place " + entry.BlockName + " at " + FormatPosition(blockPos) + ". Move to a clearer spot or pass exact coordinates.";
                return false;
            }

            var result = new BlockPlacement.Result(
                BlockPlacement.EnumPlacement.Voxel,
                blockPos + Vector3.one * 0.5f,
                blockPos,
                BlockFace.None,
                blockValue,
                default(PropTransform));

            block.PlaceBlock(world, result, null);
            ResetSpawnedLootState(world, blockPos);

            message = "Spawned untouched " + entry.BlockName + " at " + FormatPosition(blockPos) + ".";
            return true;
        }

        private static bool TryGetLootableBlock(string blockName, out Block block, out LootableTileEntityEntry entry, out string message)
        {
            block = Block.GetBlockByName(blockName, _caseInsensitive: true);
            entry = null;
            message = null;

            if (block == null)
            {
                message = "Unknown block: " + blockName;
                return false;
            }

            if (!LootableTileEntityCatalog.IsLootableBlock(block, out entry))
            {
                message = block.GetBlockName() + " is not a lootable composite tile entity with " + TEFeatureStorage.PropLootList + ".";
                return false;
            }

            return true;
        }

        private static bool TryFindPlacementInFront(EntityPlayerLocal player, Block block, out Vector3i blockPos, out byte rotation, out string message)
        {
            blockPos = Vector3i.zero;
            rotation = 0;
            message = null;

            Vector3 forward = GetFlatForward(player);
            Vector3 target = player.position + forward * SpawnDistance;
            Vector3i basePos = World.worldToBlockPos(target);

            BlockValue blockValue = block.ToBlockValue();
            rotation = GetSimpleRotation(player);
            if (!block.SupportsRotation(rotation))
            {
                rotation = 0;
            }

            blockValue.rotation = rotation;
            WorldBase world = GameManager.Instance.World;

            int[] yOffsets = { 0, 1, -1, 2, 3 };

            for (int radius = 0; radius <= SearchRadius; radius++)
            {
                for (int yIndex = 0; yIndex < yOffsets.Length; yIndex++)
                {
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        for (int dz = -radius; dz <= radius; dz++)
                        {
                            if (radius > 0 && Math.Max(Math.Abs(dx), Math.Abs(dz)) != radius)
                            {
                                continue;
                            }

                            var candidate = new Vector3i(basePos.x + dx, basePos.y + yOffsets[yIndex], basePos.z + dz);
                            if (candidate.y < 1 || candidate.y > 253)
                            {
                                continue;
                            }

                            if (block.CanPlaceBlockAt(world, candidate, blockValue))
                            {
                                blockPos = candidate;
                                return true;
                            }
                        }
                    }
                }
            }

            message = "Could not find a clear placement spot in front of the player.";
            return false;
        }

        private static void ResetSpawnedLootState(World world, Vector3i blockPos)
        {
            TileEntity tileEntity = GetTileEntityAtOrParent(world, blockPos);
            if (!(tileEntity is TileEntityComposite composite))
            {
                return;
            }

            ITileEntityLootable lootable = composite.GetFeature<ITileEntityLootable>();
            if (lootable == null)
            {
                return;
            }

            if (composite.Owner != null)
            {
                composite.SetOwner(null);
            }

            lootable.bPlayerStorage = false;
            lootable.bTouched = false;
            lootable.bWasTouched = false;
            lootable.worldTimeTouched = 0UL;

            ItemStack[] items = lootable.items;
            for (int i = 0; i < items.Length; i++)
            {
                items[i].Clear();
            }

            lootable.SlotLocks?.Clear();
            composite.SetModified();
        }

        private static TileEntity GetTileEntityAtOrParent(World world, Vector3i blockPos)
        {
            BlockValue blockValue = world.GetBlock(blockPos);
            if (blockValue.ischild)
            {
                blockPos += blockValue.parent;
            }

            return world.GetTileEntity(blockPos);
        }

        private static Vector3 GetFlatForward(EntityPlayerLocal player)
        {
            Vector3 forward = player.finalCamera != null
                ? player.finalCamera.transform.forward
                : player.GetLookVector();

            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f)
            {
                forward = player.GetLookVector();
                forward.y = 0f;
            }

            return forward.sqrMagnitude < 0.001f ? Vector3.forward : forward.normalized;
        }

        private static byte GetSimpleRotation(EntityPlayerLocal player)
        {
            int rotation = Mathf.RoundToInt(player.rotation.y / 90f) & 3;
            return (byte)rotation;
        }

        private static void SendServerSpawnCommand(string blockName, Vector3i blockPos, byte rotation)
        {
            string command = "ltes spawn " + Quote(blockName) + " " +
                blockPos.x + " " + blockPos.y + " " + blockPos.z + " " + rotation;

            SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(
                NetPackageManager.GetPackage<NetPackageConsoleCmdServer>().Setup(command));
        }

        private static string Quote(string value)
        {
            return "\"" + value.Replace("\"", "\\\"") + "\"";
        }

        private static string FormatPosition(Vector3i blockPos)
        {
            return blockPos.x + "," + blockPos.y + "," + blockPos.z;
        }
    }
}
