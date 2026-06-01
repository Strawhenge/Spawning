using System.Collections.Generic;

namespace Strawhenge.Spawning.Unity.Items.Spawns
{
    public interface IItemSpawnCollection
    {
        IReadOnlyList<ItemSpawnScript> GetSpawnPrefabs();
    }
}