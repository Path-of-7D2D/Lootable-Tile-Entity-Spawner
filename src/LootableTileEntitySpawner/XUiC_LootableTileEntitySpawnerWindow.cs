using UnityEngine.Scripting;

namespace LootableTileEntitySpawner
{
    [Preserve]
    public class XUiC_LootableTileEntitySpawnerWindow : XUiController
    {
        public const string WindowGroupName = "lootableTileEntitySpawner";

        private XUiC_LootableTileEntityList entityList;
        private XUiC_SimpleButton spawnButton;
        private XUiC_SimpleButton closeButton;

        public override void Init()
        {
            base.Init();

            entityList = GetChildById("lootableTileEntities") as XUiC_LootableTileEntityList;
            if (entityList != null)
            {
                entityList.ListEntryDoubleClicked += EntityList_ListEntryDoubleClicked;
            }

            XUiController spawnController = GetChildById("btnSpawn");
            if (spawnController != null)
            {
                spawnButton = spawnController.GetChildByType<XUiC_SimpleButton>();
                if (spawnButton != null)
                {
                    spawnButton.OnPressed += SpawnButton_OnPressed;
                }
            }

            XUiController closeController = GetChildById("btnClose");
            if (closeController != null)
            {
                closeButton = closeController.GetChildByType<XUiC_SimpleButton>();
                if (closeButton != null)
                {
                    closeButton.OnPressed += CloseButton_OnPressed;
                }
            }
        }

        private void SpawnButton_OnPressed(XUiController sender, int mouseButton)
        {
            SpawnSelected();
        }

        private void CloseButton_OnPressed(XUiController sender, int mouseButton)
        {
            xui.playerUI.windowManager.Close(WindowGroupName);
        }

        private void EntityList_ListEntryDoubleClicked(XUiC_List<LootableTileEntityEntry> list, LootableTileEntityEntry entry)
        {
            Spawn(entry);
        }

        private void SpawnSelected()
        {
            if (entityList == null)
            {
                Output("Lootable tile entity list is not available.");
                return;
            }

            LootableTileEntityEntry entry = entityList.SelectedEntryData;
            if (entry == null)
            {
                Output("Select a lootable tile entity first.");
                return;
            }

            Spawn(entry);
        }

        private static void Spawn(LootableTileEntityEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            LootableTileEntitySpawnService.RequestSpawnInFrontOfPrimaryPlayer(entry.BlockName, out string message);
            Output(message);
        }

        private static void Output(string message)
        {
            SingletonMonoBehaviour<SdtdConsole>.Instance.Output("[LootableTileEntitySpawner] " + message);
        }
    }
}
