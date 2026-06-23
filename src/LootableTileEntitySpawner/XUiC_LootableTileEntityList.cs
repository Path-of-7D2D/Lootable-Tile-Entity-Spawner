using UnityEngine.Scripting;

namespace LootableTileEntitySpawner
{
    [Preserve]
    public class XUiC_LootableTileEntityList : XUiC_List<LootableTileEntityEntry>
    {
        public override void RebuildList(bool _resetFilter = false)
        {
            allEntries.Clear();
            allEntries.AddRange(LootableTileEntityCatalog.Entries);
            allEntries.Sort();
            base.RebuildList(_resetFilter);
        }

        public override void OnOpen()
        {
            RebuildList(_resetFilter: true);
            base.OnOpen();
        }

        [Preserve]
        public class EntryController : XUiC_ListEntry
        {
            [XuiXmlBinding("name")]
            public string BindingName()
            {
                return entryData?.DisplayName ?? "";
            }

            [XuiXmlBinding("blockname")]
            public string BindingBlockName()
            {
                return entryData?.BlockName ?? "";
            }

            [XuiXmlBinding("lootlist")]
            public string BindingLootList()
            {
                return entryData?.LootList ?? "";
            }

            [XuiXmlBinding("flags")]
            public string BindingFlags()
            {
                return entryData?.Flags ?? "";
            }
        }
    }
}
