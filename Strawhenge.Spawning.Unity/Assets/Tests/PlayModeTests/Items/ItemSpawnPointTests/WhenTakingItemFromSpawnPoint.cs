using NUnit.Framework;
using Strawhenge.Spawning.Unity.Items.SpawnPoints;
using Strawhenge.Spawning.Unity.Items.Spawns;
using Strawhenge.Spawning.Unity.Items.SpawnSources;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.TestTools;

namespace Strawhenge.Spawning.Unity.Tests.PlayModeTests.Items.ItemSpawnPointTests
{
    public class WhenTakingItemFromSpawnPoint : BaseTest<TestContextScript>
    {
        ItemSpawnPointScript _spawnPoint;
        ItemSpawnPointScript _otherSpawnPoint;
        ItemSpawnScript _spawn;
        SpawnPointItemSpawnSource _source;

        protected override string SceneName => SceneNames.ItemSpawnPointTests;

        [UnityTest]
        public IEnumerator ShouldNotTakeWhenSpawnPointInPlayerRadius()
        {
            MovePlayerToSpawnPoint();
            yield return new WaitForFixedUpdate();

            Assert.IsTrue(_spawnPoint.HasItem, "Setup failed: no item spawned.");
            Assert.IsFalse(_source.TryGetSpawn().HasSome());
            Assert.IsTrue(_spawnPoint.HasItem);
        }

        [UnityTest]
        public IEnumerator ShouldTakeWhenSpawnPointAndPartsNotInPlayerRadius()
        {
            MovePlayerToSpawnPoint();
            yield return new WaitForFixedUpdate();

            MovePlayerAway();
            yield return new WaitForFixedUpdate();

            Assert.IsTrue(_source.TryGetSpawn().HasSome());
            Assert.IsFalse(_spawnPoint.HasItem);
        }

        [UnityTest]
        public IEnumerator ShouldNotTakeWhenPartInPlayerRadius()
        {
            MovePlayerToSpawnPoint();
            yield return new WaitForFixedUpdate();

            MovePlayerAway();
            yield return new WaitForFixedUpdate();

            MovePartToPlayer();

            Assert.IsFalse(_source.TryGetSpawn().HasSome());
            Assert.IsTrue(_spawnPoint.HasItem);
        }

        [UnityTest]
        public IEnumerator ShouldTakeWhenOnlyInactivePartInPlayerRadius()
        {
            MovePlayerToSpawnPoint();
            yield return new WaitForFixedUpdate();

            MovePlayerAway();
            yield return new WaitForFixedUpdate();

            MovePartToPlayer();
            _spawn.Parts[0].gameObject.SetActive(false);

            Assert.IsTrue(_source.TryGetSpawn().HasSome());
            Assert.IsFalse(_spawnPoint.HasItem);
        }

        void MovePlayerToSpawnPoint()
        {
            _spawnPoint = Context.UnblockedSpawnPoints[0];
            _otherSpawnPoint = Context.UnblockedSpawnPoints[1];

            _source = new SpawnPointItemSpawnSource();
            _source.AddSpawnPoint(_spawnPoint);

            Context.MovePlayerTo(_spawnPoint);
        }

        void MovePlayerAway()
        {
            Assert.IsTrue(_spawnPoint.HasItem, "Setup failed: no item spawned.");
            _spawn = SpawnsHelper.GetSpawns().Single();

            Context.MovePlayerTo(_otherSpawnPoint);
        }

        void MovePartToPlayer()
        {
            Assert.IsFalse(_spawnPoint.IsInPlayerRadius, "Setup failed: the spawn point is in the player radius.");

            _spawn.Parts[0].transform.position = _otherSpawnPoint.transform.position;
        }
    }
}
