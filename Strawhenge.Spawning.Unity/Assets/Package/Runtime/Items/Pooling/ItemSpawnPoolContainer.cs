using Strawhenge.Common.Extensions;
using Strawhenge.Common.Logging;
using Strawhenge.Spawning.Unity.Items.Spawns;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;

namespace Strawhenge.Spawning.Unity.Items.Pooling
{
    public class ItemSpawnPoolContainer
    {
        readonly Dictionary<ItemSpawnScript, ItemSpawnPool> _poolsByPrefab = new();

        public ItemSpawnPoolContainer(IReadOnlyList<IItemSpawnQuantity> pool, ILogger logger)
        {
            foreach (var itemQuantity in pool)
            {
                if (_poolsByPrefab.ContainsKey(itemQuantity.Prefab))
                {
                    logger.LogWarning($"Duplicate prefab '{itemQuantity.Prefab}' in spawn pool.");
                    continue;
                }

                _poolsByPrefab.Add(
                    itemQuantity.Prefab,
                    new ItemSpawnPool(itemQuantity.Prefab, itemQuantity.Quantity));
            }
        }

        /// <summary>
        /// Creates every spawn the pools can hold, inactive, in the given scene.
        /// </summary>
        public void Prefill(Scene scene)
        {
            foreach (var pool in _poolsByPrefab.Values)
                pool.Prefill(scene);
        }

        public IReadOnlyList<ItemSpawnPool> GetPools(IReadOnlyList<ItemSpawnScript> prefabs)
        {
            return prefabs
                .Select(prefab => _poolsByPrefab.GetValueOrDefault(prefab))
                .ExcludeNull()
                .ToArray();
        }
    }
}