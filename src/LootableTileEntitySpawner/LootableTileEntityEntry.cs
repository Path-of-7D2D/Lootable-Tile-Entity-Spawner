using System;

namespace LootableTileEntitySpawner
{
    public sealed class LootableTileEntityEntry : XUiListEntry<LootableTileEntityEntry>
    {
        public readonly string BlockName;
        public readonly string DisplayName;
        public readonly string LootList;
        public readonly string Flags;

        private readonly string searchText;

        public LootableTileEntityEntry(string blockName, string displayName, string lootList, string flags)
        {
            BlockName = blockName ?? "";
            DisplayName = string.IsNullOrEmpty(displayName) ? BlockName : displayName;
            LootList = lootList ?? "";
            Flags = flags ?? "";
            searchText = (BlockName + " " + DisplayName + " " + LootList + " " + Flags).ToLowerInvariant();
        }

        public override int CompareTo(LootableTileEntityEntry other)
        {
            if (other == null)
            {
                return 1;
            }

            int displayCompare = string.Compare(DisplayName, other.DisplayName, StringComparison.OrdinalIgnoreCase);
            return displayCompare != 0
                ? displayCompare
                : string.Compare(BlockName, other.BlockName, StringComparison.OrdinalIgnoreCase);
        }

        public override bool MatchesSearch(string searchString)
        {
            return string.IsNullOrEmpty(searchString) ||
                searchText.IndexOf(searchString.ToLowerInvariant(), StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
