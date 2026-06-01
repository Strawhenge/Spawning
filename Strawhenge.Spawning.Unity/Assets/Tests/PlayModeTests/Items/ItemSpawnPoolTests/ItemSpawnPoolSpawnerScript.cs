using Strawhenge.Spawning.Unity.Items.Pooling;
using Strawhenge.Spawning.Unity.Items.Spawns;
using UnityEngine;

namespace Strawhenge.Spawning.Unity.Tests.PlayModeTests.Items.ItemSpawnPoolTests
{
    public class ItemSpawnPoolSpawnerScript : MonoBehaviour
    {
        [SerializeField] ItemSpawnScript _prefab;
        [SerializeField, Min(1)] int _quantity = 3;

        ItemSpawnPool _pool;

        [ContextMenu(nameof(Spawn))]
        public void Spawn()
        {
            _pool?
                .TryGet()
                .Do(spawn => spawn.transform.SetPositionAndRotation(transform.position, transform.rotation));
        }

        void Awake()
        {
            _pool = new ItemSpawnPool(_prefab, _quantity);
        }
    }
}