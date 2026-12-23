using FunctionalUtilities;
using Strawhenge.Common.Unity.Extensions;
using Strawhenge.Common.Unity.Helpers;
using Strawhenge.Common.Unity.Serialization.SerializedSource;
using Strawhenge.Spawning.Unity.Items.Spawns;
using Strawhenge.Spawning.Unity.Items.SpawnSources;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Strawhenge.Spawning.Unity.Items.SpawnPoints
{
    public class ItemSpawnPointScript : MonoBehaviour
    {
        [SerializeField] PlayerItemSpawnRadiusScript _player;
        [SerializeField] ItemSpawnSourceScript _source;

        [SerializeField, Tooltip(
             "Optional. Sets the position and orientation of the spawned items (otherwise uses 'this' transform).")]
        Transform _overridePoint;

        [SerializeField] bool _randomizeDirection;

        [SerializeField] SerializedSource<
            IItemSpawnPointLayers,
            SerializedItemSpawnPointLayers,
            ItemSpawnPointLayersScriptableObject> _layers;

        readonly List<Collider> _blockingColliders = new();
        Maybe<ItemSpawnScript> _currentSpawn = Maybe.None<ItemSpawnScript>();
        Transform _point;
        IItemSpawnSource _spawnSource = NullItemSpawnSource.Instance;
        LayerMask? _blockingLayer;

        internal bool IsInPlayerRadius { get; private set; }

        internal bool HasItem => _currentSpawn.HasSome();

        // The item's parts can have been moved away from the spawn point, so both are checked.
        internal bool CanTakeItem =>
            !IsInPlayerRadius &&
            _currentSpawn.HasSome(out var spawn) &&
            !spawn.IsInPlayerRadius();

        internal Maybe<ItemSpawnScript> TakeItem()
        {
            try
            {
                return _currentSpawn;
            }
            finally
            {
                OnCurrentDespawned();
            }
        }

        void Awake()
        {
            ComponentRefHelper.EnsureSceneComponent(ref _player, nameof(_player), this);

            _point = _overridePoint != null
                ? _overridePoint
                : transform;

            if (_layers.TryGetValue(out var layers))
                _blockingLayer = layers.BlockingLayerMask;

            if (_source == null)
            {
                Debug.LogWarning($"'{nameof(_source)}' is not set.", this);
                return;
            }

            _spawnSource = _source.SpawnSource;
            _source.AddSpawnPoint(this);
        }

        [ContextMenu(nameof(Spawn))]
        public void Spawn()
        {
            if (CannotSpawn())
                return;

            _currentSpawn = _spawnSource.TryGetSpawn();
            _currentSpawn
                .Do(spawn =>
                {
                    SetSpawnPosition(spawn);
                    spawn.PlayerItemSpawnRadius = _player;
                    spawn.Despawned += OnCurrentDespawned;
                });
        }

        void SetSpawnPosition(ItemSpawnScript spawn)
        {
            spawn.transform.SetParent(_point);

            var rotation = _randomizeDirection
                ? Quaternion.AngleAxis(Random.Range(0, 360), Vector3.up)
                : _point.rotation;

            spawn.transform.SetPositionAndRotation(_point.position, rotation);
        }

        void OnCurrentDespawned()
        {
            _currentSpawn.Do(spawn => spawn.Despawned -= OnCurrentDespawned);
            _currentSpawn = Maybe.None<ItemSpawnScript>();
        }

        bool CannotSpawn()
        {
            _blockingColliders.RemoveDestroyed();

            return _blockingColliders.Any() || _currentSpawn.HasSome();
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject == _player.gameObject)
            {
                IsInPlayerRadius = true;
                Spawn();
                return;
            }

            if (_blockingLayer.HasValue && _blockingLayer.Value.ContainsLayer(other.gameObject.layer))
            {
                if (!_blockingColliders.Contains(other))
                    _blockingColliders.Add(other);
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.gameObject == _player.gameObject)
            {
                IsInPlayerRadius = false;
                return;
            }

            if (_blockingColliders.Contains(other))
                _blockingColliders.Remove(other);
        }
    }
}