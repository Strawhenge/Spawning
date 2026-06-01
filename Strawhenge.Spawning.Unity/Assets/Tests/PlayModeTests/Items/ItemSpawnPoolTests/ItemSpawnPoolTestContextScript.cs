using Strawhenge.Spawning.Unity.Items.Spawns;
using UnityEngine;

namespace Strawhenge.Spawning.Unity.Tests.PlayModeTests.Items.ItemSpawnPoolTests
{
    public class ItemSpawnPoolTestContextScript : BaseTestContextScript
    {
        [SerializeField] ItemSpawnScript _prefab;

        public ItemSpawnScript Prefab => _prefab;

        public override bool IsInvalid()
        {
            return _prefab == null;
        }
    }
}