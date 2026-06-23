using UnityEngine.Scripting;

namespace LootableTileEntitySpawner
{
    [Preserve]
    public class LootableTileEntitySpawnerModApi : IModApi
    {
        public void InitMod(Mod _modInstance)
        {
            Log.Out("[LootableTileEntitySpawner] Loaded. Use 'ltes' to open the lootable tile entity spawner.");
        }
    }
}
