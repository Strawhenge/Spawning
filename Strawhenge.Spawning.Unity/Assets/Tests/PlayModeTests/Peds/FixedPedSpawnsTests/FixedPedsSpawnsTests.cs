using NUnit.Framework;
using Strawhenge.Spawning.Unity.Peds.Ped;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.TestTools;

namespace Strawhenge.Spawning.Unity.Tests.PlayModeTests.Peds.FixedPedSpawnsTests
{
    public class FixedPedsSpawnsTests : BaseTest<FixedPedsSpawnsTestContextScript>
    {
        protected override string SceneName => SceneNames.FixedPedSpawnsTests;

        [Test]
        public void Peds_should_not_spawn_when_player_not_in_trigger()
        {
            Assert.IsEmpty(
                Context.SpawnPoints.Where(x => x.HasSpawned));
        }

        [UnityTest]
        public IEnumerator Peds_should_spawn_when_player_enters_trigger()
        {
            Context.MovePlayerToTrigger();

            yield return WaitUntilAllSpawned();
        }

        [UnityTest]
        public IEnumerator Peds_should_be_created_inactive_before_player_enters_trigger()
        {
            yield return null;

            var peds = Object.FindObjectsOfType<PedScript>(includeInactive: true);

            Assert.AreEqual(Context.SpawnPoints.Length, peds.Length);
            Assert.IsFalse(peds.Any(ped => ped.gameObject.activeSelf));
        }

        [UnityTest]
        public IEnumerator Peds_should_spawn_one_per_frame()
        {
            Assert.Greater(Context.SpawnPoints.Length, 1, "Setup failed: needs more than one spawn point.");

            Context.MovePlayerToTrigger();

            yield return new WaitForFixedUpdate();

            Assert.AreEqual(1, Context.SpawnPoints.Count(x => x.HasSpawned));

            yield return WaitUntilAllSpawned();
        }

        [UnityTest]
        public IEnumerator Peds_should_be_reused_when_player_returns()
        {
            Context.MovePlayerToTrigger();
            yield return WaitUntilAllSpawned();

            var peds = Object.FindObjectsOfType<PedScript>();

            yield return DespawnAll();

            Context.MovePlayerToTrigger();
            yield return WaitUntilAllSpawned();

            CollectionAssert.AreEquivalent(peds, Object.FindObjectsOfType<PedScript>(includeInactive: true));
        }

        [UnityTest]
        public IEnumerator Peds_should_despawn_when_player_exits_trigger_and_peds_are_despawnable()
        {
            Context.MovePlayerToTrigger();

            yield return WaitUntilAllSpawned();
            yield return DespawnAll();
        }

        IEnumerator WaitUntilAllSpawned()
        {
            // The trigger fires in the physics step. A frame doesn't always have one, so frames alone aren't enough.
            yield return new WaitForFixedUpdate();

            // Generous, as the test and the spawning run in different phases of a frame. That they spawn one per frame
            // is checked separately.
            const float timeout = 1;
            var endTime = Time.time + timeout;

            while (Time.time < endTime)
            {
                if (Context.SpawnPoints.All(x => x.HasSpawned))
                    yield break;

                yield return null;
            }

            Assert.Fail($"Only {Context.SpawnPoints.Count(x => x.HasSpawned)} of {Context.SpawnPoints.Length} peds spawned.");
        }

        IEnumerator DespawnAll()
        {
            Context.Player.ArrangeCanDespawn(true);
            Context.MovePlayerFromTrigger();

            yield return new WaitForFixedUpdate();

            var despawnTime = Mathf.Max(
                Context.SpawnPoints.Select(p => p.DespawnCheckInterval).ToArray());

            yield return new WaitForSeconds(despawnTime);
            yield return new WaitForFixedUpdate();

            Assert.IsEmpty(
                Context.SpawnPoints.Where(x => x.HasSpawned));
        }
    }
}