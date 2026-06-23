using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace LootableTileEntitySpawner
{
    [Preserve]
    public static class LootableTileEntityCatalog
    {
        private static readonly List<LootableTileEntityEntry> cachedEntries = new List<LootableTileEntityEntry>();
        private static bool loaded;

        public static IReadOnlyList<LootableTileEntityEntry> Entries
        {
            get
            {
                EnsureLoaded();
                return cachedEntries;
            }
        }

        public static void Reload()
        {
            loaded = false;
            EnsureLoaded();
        }

        public static bool IsLootableBlock(Block block, out LootableTileEntityEntry entry)
        {
            EnsureLoaded();
            entry = null;

            if (block == null)
            {
                return false;
            }

            string blockName = block.GetBlockName();
            for (int i = 0; i < cachedEntries.Count; i++)
            {
                if (cachedEntries[i].BlockName.Equals(blockName, StringComparison.OrdinalIgnoreCase))
                {
                    entry = cachedEntries[i];
                    return true;
                }
            }

            return false;
        }

        private static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            cachedEntries.Clear();

            if (!Block.BlocksLoaded || Block.list == null)
            {
                return;
            }

            loaded = true;

            for (int i = 0; i < Block.list.Length; i++)
            {
                Block block = Block.list[i];
                if (block == null || block.blockID == 0)
                {
                    continue;
                }

                if (!(block is BlockCompositeTileEntity composite) || composite.CompositeData == null)
                {
                    continue;
                }

                if (!composite.CompositeData.TryGetFeatureData<TEFeatureStorage>(out TileEntityFeatureData storageFeature))
                {
                    continue;
                }

                if (!storageFeature.Props.Values.TryGetValue(TEFeatureStorage.PropLootList, out string lootList) ||
                    string.IsNullOrEmpty(lootList))
                {
                    continue;
                }

                string blockName = block.GetBlockName();
                cachedEntries.Add(new LootableTileEntityEntry(
                    blockName,
                    GetDisplayName(block, blockName),
                    lootList,
                    BuildFlags(composite, storageFeature, lootList)));
            }

            cachedEntries.Sort();
        }

        private static string GetDisplayName(Block block, string fallback)
        {
            try
            {
                string localizedName = block.GetLocalizedBlockName();
                return string.IsNullOrEmpty(localizedName) ? fallback : localizedName;
            }
            catch (Exception)
            {
                return fallback;
            }
        }

        private static string BuildFlags(BlockCompositeTileEntity block, TileEntityFeatureData storageFeature, string lootList)
        {
            var flags = new List<string>();

            if (block.CompositeData.HasFeature<TEFeatureLockable>() ||
                block.CompositeData.HasFeature<TEFeatureLockPickable>())
            {
                flags.Add("locked");
            }

            if (lootList.StartsWith("player", StringComparison.OrdinalIgnoreCase))
            {
                flags.Add("player");
            }

            foreach (string key in storageFeature.Props.Values.Keys)
            {
                if (key.StartsWith(TEFeatureStorage.PropAlternateLootList, StringComparison.OrdinalIgnoreCase))
                {
                    flags.Add("alt loot");
                    break;
                }
            }

            return string.Join(", ", flags.ToArray());
        }
    }
}
