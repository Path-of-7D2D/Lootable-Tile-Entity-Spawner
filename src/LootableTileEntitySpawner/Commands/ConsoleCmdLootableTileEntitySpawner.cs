using System;
using System.Collections.Generic;
using Platform;
using UnityEngine.Scripting;

namespace LootableTileEntitySpawner.Commands
{
    [Preserve]
    public class ConsoleCmdLootableTileEntitySpawner : ConsoleCmdAbstract
    {
        public override bool IsExecuteOnClient => true;

        public override DeviceFlag AllowedDeviceTypesClient =>
            DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX;

        public override string[] getCommands()
        {
            return new[] { "lootabletileentityspawner", "ltes" };
        }

        public override string getDescription()
        {
            return "Opens a lootable tile entity spawner GUI or spawns a lootable tile entity.";
        }

        public override string getHelp()
        {
            return "Usage:\n" +
                "  ltes\n" +
                "  ltes open\n" +
                "  ltes list [filter]\n" +
                "  ltes spawn <blockName> [x y z] [rotation]\n" +
                "  ltes reload\n" +
                "\n" +
                "Examples:\n" +
                "  ltes\n" +
                "  ltes list chest\n" +
                "  ltes spawn lootChestHero";
        }

        public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
        {
            if (_params.Count == 0 || IsSubcommand(_params[0], "open"))
            {
                OpenWindow();
                return;
            }

            if (IsSubcommand(_params[0], "help"))
            {
                Output(getHelp());
                return;
            }

            if (IsSubcommand(_params[0], "list"))
            {
                ListEntries(_params);
                return;
            }

            if (IsSubcommand(_params[0], "reload"))
            {
                LootableTileEntityCatalog.Reload();
                Output("Reloaded catalog. Found " + LootableTileEntityCatalog.Entries.Count + " lootable tile entities.");
                return;
            }

            if (IsSubcommand(_params[0], "spawn"))
            {
                Spawn(_params, _senderInfo);
                return;
            }

            Output("Unknown subcommand: " + _params[0]);
            Output(getHelp());
        }

        private static void OpenWindow()
        {
            if (GameManager.IsDedicatedServer)
            {
                Output("The picker can only be opened on a client. Use 'ltes spawn <blockName> x y z [rotation]' on a server.");
                return;
            }

            LocalPlayerUI playerUi = LocalPlayerUI.GetUIForPrimaryPlayer();
            if (playerUi == null || playerUi.windowManager == null)
            {
                Output("No local player UI is available.");
                return;
            }

            playerUi.windowManager.Open(XUiC_LootableTileEntitySpawnerWindow.WindowGroupName, _bModal: true);
        }

        private static void ListEntries(List<string> parameters)
        {
            string filter = parameters.Count > 1 ? string.Join(" ", parameters.GetRange(1, parameters.Count - 1).ToArray()) : null;
            int shown = 0;

            Output("Lootable tile entities: " + LootableTileEntityCatalog.Entries.Count);
            foreach (LootableTileEntityEntry entry in LootableTileEntityCatalog.Entries)
            {
                if (!string.IsNullOrEmpty(filter) && !entry.MatchesSearch(filter))
                {
                    continue;
                }

                Output(entry.BlockName + " - " + entry.DisplayName + " - loot: " + entry.LootList + FormatFlags(entry.Flags));
                shown++;
                if (shown >= 80)
                {
                    Output("Output capped at 80 entries. Refine the filter to narrow the list.");
                    break;
                }
            }
        }

        private static void Spawn(List<string> parameters, CommandSenderInfo senderInfo)
        {
            if (parameters.Count < 2)
            {
                Output("Usage: ltes spawn <blockName> [x y z] [rotation]");
                return;
            }

            string blockName = parameters[1];
            if (parameters.Count >= 5)
            {
                if (!TryParsePosition(parameters, 2, out Vector3i blockPos))
                {
                    Output("Invalid position. Usage: ltes spawn <blockName> [x y z] [rotation]");
                    return;
                }

                byte rotation = 0;
                if (parameters.Count >= 6 && !byte.TryParse(parameters[5], out rotation))
                {
                    Output("Invalid rotation. Use a value from 0 to 27.");
                    return;
                }

                EntityAlive entity = GetSenderEntity(senderInfo);
                if (LootableTileEntitySpawnService.TrySpawnAt(blockName, blockPos, rotation, entity, out string spawnMessage))
                {
                    Output(spawnMessage);
                }
                else
                {
                    Output(spawnMessage);
                }

                return;
            }

            if (LootableTileEntitySpawnService.RequestSpawnInFrontOfPrimaryPlayer(blockName, out string message))
            {
                Output(message);
            }
            else
            {
                Output(message);
            }
        }

        private static bool TryParsePosition(List<string> parameters, int startIndex, out Vector3i blockPos)
        {
            blockPos = Vector3i.zero;
            if (!int.TryParse(parameters[startIndex], out int x) ||
                !int.TryParse(parameters[startIndex + 1], out int y) ||
                !int.TryParse(parameters[startIndex + 2], out int z))
            {
                return false;
            }

            blockPos = new Vector3i(x, y, z);
            return true;
        }

        private static EntityAlive GetSenderEntity(CommandSenderInfo senderInfo)
        {
            if (GameManager.Instance?.World == null)
            {
                return null;
            }

            if (senderInfo.RemoteClientInfo != null)
            {
                return GameManager.Instance.World.GetEntity(senderInfo.RemoteClientInfo.entityId) as EntityAlive;
            }

            if (!GameManager.IsDedicatedServer)
            {
                return GameManager.Instance.World.GetPrimaryPlayer();
            }

            return null;
        }

        private static bool IsSubcommand(string value, string expected)
        {
            return value.Equals(expected, StringComparison.OrdinalIgnoreCase);
        }

        private static string FormatFlags(string flags)
        {
            return string.IsNullOrEmpty(flags) ? "" : " - " + flags;
        }

        private static void Output(string message)
        {
            SingletonMonoBehaviour<SdtdConsole>.Instance.Output("[LootableTileEntitySpawner] " + message);
        }
    }
}
