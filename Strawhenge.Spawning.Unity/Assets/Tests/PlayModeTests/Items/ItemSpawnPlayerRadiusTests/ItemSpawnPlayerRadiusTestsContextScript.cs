using Strawhenge.Common.Extensions;
using Strawhenge.Spawning.Unity.Items;
using Strawhenge.Spawning.Unity.Items.Spawns;
using UnityEngine;

namespace Strawhenge.Spawning.Unity.Tests.PlayModeTests.Items.ItemSpawnPlayerRadiusTests
{
    public class ItemSpawnPlayerRadiusTestsContextScript : BaseTestContextScript
    {
        [SerializeField] ItemSpawnScript[] _spawnsInRadius;
        [SerializeField] ItemSpawnScript[] _spawnsNotInRadius;

        PlayerItemSpawnRadiusScript _player;

        void Awake()
        {
            _player = FindObjectOfType<PlayerItemSpawnRadiusScript>();

            _spawnsInRadius.ForEach(spawn => spawn.PlayerItemSpawnRadius = _player);
            _spawnsNotInRadius.ForEach(spawn => spawn.PlayerItemSpawnRadius = _player);
        }

        public override bool IsInvalid() =>
            _player == null ||
            _spawnsInRadius.Length == 0 ||
            _spawnsNotInRadius.Length == 0;

        public ItemSpawnScript[] SpawnsInRadius => _spawnsInRadius;

        public ItemSpawnScript[] SpawnsNotInRadius => _spawnsNotInRadius;
    }
}