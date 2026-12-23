using Strawhenge.Common.Unity.Serialization.SerializedSource;
using Strawhenge.Spawning.Unity.Items.Pooling;
using Strawhenge.Spawning.Unity.Items.SpawnPoints;
using Strawhenge.Spawning.Unity.Items.Spawns;
using UnityEngine;

namespace Strawhenge.Spawning.Unity.Items.SpawnSources
{
    public sealed class ItemSpawnSourceScript : MonoBehaviour
    {
        [SerializeField] SerializedSource<
            IItemSpawnCollection,
            SerializedItemSpawnCollection,
            ItemSpawnCollectionScriptableObject> _spawnCollection;

        [SerializeField] ItemSpawnPoolContainerScript _pool;

        readonly SpawnPointItemSpawnSource _spawnPoints = new();
        IItemSpawnSource _spawnSource;

        public IItemSpawnSource SpawnSource => _spawnSource ??= Create();

        internal void AddSpawnPoint(ItemSpawnPointScript spawnPoint) => _spawnPoints.AddSpawnPoint(spawnPoint);

        void Awake()
        {
            _spawnSource ??= Create();
        }

        IItemSpawnSource Create()
        {
            if (!_spawnCollection.TryGetValue(out var spawnCollection))
            {
                Debug.LogWarning($"'{nameof(_spawnCollection)}' not set.", this);
                spawnCollection = EmptyItemSpawnCollection.Instance;
            }

            if (_pool == null)
                return new InstantiateItemSpawnSource(spawnCollection);

            var pooledSource = new PooledItemSpawnSource(
                _pool.Container,
                spawnCollection);

            return new ItemSpawnSource(
                pooledSource,
                _spawnPoints);
        }
    }
}