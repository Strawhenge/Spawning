using FunctionalUtilities;
using Strawhenge.Spawning.Unity.Items.Spawns;

namespace Strawhenge.Spawning.Unity.Items.SpawnSources
{
    public class NullItemSpawnSource : IItemSpawnSource
    {
        public static IItemSpawnSource Instance { get; } = new NullItemSpawnSource();

        NullItemSpawnSource()
        {
        }

        public Maybe<ItemSpawnScript> TryGetSpawn() => Maybe.None<ItemSpawnScript>();
    }
}