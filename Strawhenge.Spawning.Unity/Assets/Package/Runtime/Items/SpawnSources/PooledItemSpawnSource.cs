using FunctionalUtilities;
using Strawhenge.Common.Collections;
using Strawhenge.Spawning.Unity.Items.Pooling;
using Strawhenge.Spawning.Unity.Items.Spawns;

namespace Strawhenge.Spawning.Unity.Items.SpawnSources
{
    class PooledItemSpawnSource : IItemSpawnSource
    {
        readonly CycleList<ItemSpawnPool> _pools;

        public PooledItemSpawnSource(
            ItemSpawnPoolContainer itemSpawnPoolContainer,
            IItemSpawnCollection itemSpawnCollection)
        {
            _pools = new CycleList<ItemSpawnPool>(predicate: pool => pool.HasAvailableSpawn);

            _pools.Add(
                itemSpawnPoolContainer.GetPools(
                    itemSpawnCollection.GetSpawnPrefabs()));
        }

        public Maybe<ItemSpawnScript> TryGetSpawn()
        {
            return _pools
                .Next()
                .Map(pool => pool.TryGet())
                .Flatten();
        }
    }
}