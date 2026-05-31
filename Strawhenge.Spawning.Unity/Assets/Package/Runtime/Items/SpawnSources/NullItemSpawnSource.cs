using FunctionalUtilities;

namespace Strawhenge.Spawning.Unity.Items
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