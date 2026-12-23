using Strawhenge.Common.Unity.Logging;
using System;
using UnityEngine;

namespace Strawhenge.Spawning.Unity.Items.Pooling
{
    public sealed class ItemSpawnPoolContainerScript : MonoBehaviour
    {
        [SerializeField] ItemSpawnPoolScriptableObject _pool;
        [SerializeField] LoggerScript _logger;

        ItemSpawnPoolContainer _container;

        public ItemSpawnPoolContainer Container => _container ??= Create();

        void Awake()
        {
            _container ??= Create();
        }

        // In Start, so everything in the scene is awake before the spawns are created.
        void Start()
        {
            Container.Prefill(gameObject.scene);
        }

        ItemSpawnPoolContainer Create()
        {
            var logger = _logger != null
                ? _logger.Logger
                : new UnityLogger(gameObject);

            if (_pool == null)
            {
                logger.LogError($"'{nameof(_pool)}' is not assigned.");
                return new ItemSpawnPoolContainer(Array.Empty<IItemSpawnQuantity>(), logger);
            }

            return new ItemSpawnPoolContainer(_pool.GetPool(), logger);
        }
    }
}