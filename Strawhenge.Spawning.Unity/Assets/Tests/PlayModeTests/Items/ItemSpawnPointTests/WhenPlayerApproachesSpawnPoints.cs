using NUnit.Framework;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.TestTools;

namespace Strawhenge.Spawning.Unity.Tests.PlayModeTests.Items.ItemSpawnPointTests
{
    public class WhenPlayerApproachesSpawnPoints : BaseTest<TestContextScript>
    {
        protected override string SceneName => SceneNames.ItemSpawnPointTests;

        [UnityTest]
        public IEnumerator SpawnPointsShouldSpawn()
        {
            var expectedNumberOfSpawns = 0;

            foreach (var spawnPoint in Context.UnblockedSpawnPoints)
            {
                Context.MovePlayerTo(spawnPoint);
                yield return new WaitForFixedUpdate();

                expectedNumberOfSpawns++;
                SpawnsHelper.VerifyNumberOfSpawns(expectedNumberOfSpawns);
            }
        }

        [UnityTest]
        public IEnumerator SpawnShouldBeInPlayerRadius()
        {
            var spawnPoint = Context.UnblockedSpawnPoints.First();
            Context.DisableSpawnPoints(except: spawnPoint);
            yield return new WaitForEndOfFrame();

            Context.MovePlayerTo(spawnPoint);
            yield return new WaitForFixedUpdate();

            SpawnsHelper.VerifyNumberOfSpawns(1);
            Assert.IsTrue(SpawnsHelper.GetSpawns().Single().IsInPlayerRadius());
        }
    }
}