using FunctionalUtilities;
using Strawhenge.Spawning.Unity.Items.Spawns;

namespace Strawhenge.Spawning.Unity.Items.SpawnSources
{
    public interface IItemSpawnSource
    {
        Maybe<ItemSpawnScript> TryGetSpawn();
    }
}