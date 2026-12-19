using System;
using UnityEngine;

namespace Strawhenge.Spawning.Unity.Items.Spawns
{
    public sealed class ItemSpawnPartScript : MonoBehaviour
    {
        // Shared, so the scene is only searched by the first part, rather than by every part created.
        // Destroyed with its scene, after which the next part searches again.
        static PlayerItemSpawnRadiusScript _sharedPlayerItemSpawnRadius;

        PlayerItemSpawnRadiusScript _playerItemSpawnRadius;

        void Awake()
        {
            if (_sharedPlayerItemSpawnRadius == null)
                _sharedPlayerItemSpawnRadius = FindObjectOfType<PlayerItemSpawnRadiusScript>();

            _playerItemSpawnRadius = _sharedPlayerItemSpawnRadius;

            if (_playerItemSpawnRadius == null)
                Debug.LogWarning($"'{nameof(PlayerItemSpawnRadiusScript)}' not found in scene.", this);
        }

        public event Action<ItemSpawnPartScript> Despawned;

        [ContextMenu(nameof(Despawn))]
        public void Despawn()
        {
            DespawnStrategy(this);
            Despawned?.Invoke(this);
        }

        public bool IsInPlayerRadius() =>
            !ReferenceEquals(null, _playerItemSpawnRadius) &&
            _playerItemSpawnRadius.IsInRadius(transform);

        public Action<ItemSpawnPartScript> DespawnStrategy { private get; set; } =
            part => Debug.LogError($"{nameof(DespawnStrategy)} not set.", part);
    }
}