using FunctionalUtilities;
using Strawhenge.Spawning.Unity.Items.Spawns;

namespace Strawhenge.Spawning.Unity.Items.SpawnSources
{
    public class ItemSpawnSource : IItemSpawnSource
    {
        readonly PooledItemSpawnSource _pooledSource;
        readonly SpawnPointItemSpawnSource _spawnPointSource;

        internal ItemSpawnSource(PooledItemSpawnSource pooledSource, SpawnPointItemSpawnSource spawnPointSource)
        {
            _pooledSource = pooledSource;
            _spawnPointSource = spawnPointSource;
        }

        public Maybe<ItemSpawnScript> TryGetSpawn()
        {
            return _pooledSource.TryGetSpawn()
                .Combine(() => _spawnPointSource.TryGetSpawn());
        }
    }
}