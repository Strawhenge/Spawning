using FunctionalUtilities;
using Strawhenge.Common.Extensions;
using Strawhenge.Spawning.Unity.Items.Spawns;
using System;
using System.Collections.Generic;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Strawhenge.Spawning.Unity.Items.Pooling
{
    public class ItemSpawnPool
    {
        readonly ObjectPool<ItemSpawnScript> _innerPool;
        readonly int _quantity;

        public ItemSpawnPool(ItemSpawnScript prefab, int quantity)
        {
            if (prefab == null)
                throw new ArgumentNullException(nameof(prefab));
            if (quantity < 1)
                throw new ArgumentException("Quantity cannot be less than 1.", nameof(quantity));

            _innerPool = new ObjectPool<ItemSpawnScript>(
                createFunc: () =>
                {
                    var instance = Object.Instantiate(prefab);

                    instance.DespawnStrategy = spawn => _innerPool!.Release(spawn);
                    instance.DespawnPartStrategy = spawnPart => spawnPart.gameObject.SetActive(false);

                    return instance;
                },
                actionOnGet: spawn =>
                {
                    spawn.gameObject.SetActive(true);
                    spawn.Parts.ForEach(part => part.gameObject.SetActive(true));
                    spawn.ResetParts();
                },
                actionOnRelease: spawn =>
                {
                    spawn.gameObject.SetActive(false);
                    spawn.Parts.ForEach(part => part.gameObject.SetActive(false));
                },
                collectionCheck: true,
                defaultCapacity: quantity,
                maxSize: quantity);

            _quantity = quantity;
        }

        public bool HasAvailableSpawn => _innerPool.CountActive < _quantity;

        public Maybe<ItemSpawnScript> TryGet()
        {
            if (!HasAvailableSpawn)
                return Maybe.None<ItemSpawnScript>();

            return _innerPool.Get();
        }

        /// <summary>
        /// Creates every spawn the pool can hold that doesn't exist yet, inactive and ready to be used.
        /// </summary>
        /// <param name="scene">
        /// The scene to put them in. New objects go in the active scene, which can be a loading screen that is
        /// about to be unloaded.
        /// </param>
        public void Prefill(Scene scene)
        {
            var spawns = new List<ItemSpawnScript>();

            while (_innerPool.CountAll < _quantity)
            {
                var spawn = _innerPool.Get();
                spawns.Add(spawn);

                if (spawn.transform.parent == null)
                    SceneManager.MoveGameObjectToScene(spawn.gameObject, scene);
            }

            spawns.ForEach(_innerPool.Release);
        }
    }
}