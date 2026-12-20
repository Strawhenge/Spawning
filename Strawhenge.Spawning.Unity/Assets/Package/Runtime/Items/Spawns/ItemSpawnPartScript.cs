using System;
using UnityEngine;

namespace Strawhenge.Spawning.Unity.Items.Spawns
{
    public sealed class ItemSpawnPartScript : MonoBehaviour
    {
        public event Action<ItemSpawnPartScript> Despawned;

        [ContextMenu(nameof(Despawn))]
        public void Despawn()
        {
            DespawnStrategy(this);
            Despawned?.Invoke(this);
        }

        internal bool IsInPlayerRadius() =>
            gameObject.activeInHierarchy &&
            PlayerItemSpawnRadius != null &&
            PlayerItemSpawnRadius.IsInRadius(transform);

        internal PlayerItemSpawnRadiusScript PlayerItemSpawnRadius { private get; set; }

        public Action<ItemSpawnPartScript> DespawnStrategy { private get; set; } =
            part => Debug.LogError($"{nameof(DespawnStrategy)} not set.", part);
    }
}