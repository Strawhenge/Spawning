using NUnit.Framework;
using Strawhenge.Common.Extensions;
using Strawhenge.Spawning.Unity.Items.Pooling;
using Strawhenge.Spawning.Unity.Items.Spawns;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Strawhenge.Spawning.Unity.Tests.PlayModeTests.Items.ItemSpawnPoolTests
{
    public class ItemSpawnPoolTests : BaseTest<ItemSpawnPoolTestContextScript>
    {
        protected override string SceneName => SceneNames.ItemSpawnPoolTests;

        [TearDown]
        public void RemoveAllSpawnsFromScene()
        {
            foreach (var spawn in Object.FindObjectsOfType<ItemSpawnScript>())
            {
                spawn.Parts.ForEach(part => Object.Destroy(part.gameObject));
                Object.Destroy(spawn.gameObject);
            }
        }

        [Test]
        public void ShouldReturnInstancesWithinExpectedQuantity()
        {
            const int quantity = 2;
            var pool = new ItemSpawnPool(Context.Prefab, quantity);

            for (int i = 0; i < quantity; i++)
                Assert.IsTrue(pool.TryGet().HasSome());

            Assert.IsFalse(pool.TryGet().HasSome());
        }

        [UnityTest]
        public IEnumerator ShouldCreateExpectedSpawnsInScene()
        {
            const int quantity = 2;
            var pool = new ItemSpawnPool(Context.Prefab, quantity);

            for (int i = 0; i < quantity; i++)
                pool.TryGet();

            yield return new WaitForFixedUpdate();
            SpawnsHelper.VerifyNumberOfSpawns(quantity);

            pool.TryGet();

            yield return new WaitForFixedUpdate();
            SpawnsHelper.VerifyNumberOfSpawns(quantity);
        }

        [UnityTest]
        public IEnumerator SpawnShouldBeInactiveWhenAllPartsDespawned()
        {
            var pool = new ItemSpawnPool(Context.Prefab, 2);

            var spawn = (ItemSpawnScript)pool.TryGet();
            yield return new WaitForFixedUpdate();

            foreach (var part in spawn.Parts)
                part.Despawn();
            yield return new WaitForFixedUpdate();

            SpawnsHelper.VerifyNoSpawns();
            SpawnsHelper.VerifyNumberOfInactiveSpawns(1);
        }

        [UnityTest]
        public IEnumerator ShouldReturnInstanceAfterDespawn()
        {
            var pool = new ItemSpawnPool(Context.Prefab, 1);

            var spawn = (ItemSpawnScript)pool.TryGet();
            yield return new WaitForFixedUpdate();

            foreach (var part in spawn.Parts)
                part.Despawn();
            yield return new WaitForFixedUpdate();

            Assert.IsTrue(pool.TryGet().HasSome());
        }

        [UnityTest]
        public IEnumerator ShouldReactivateInSceneWhenSpawningAfterDespawn()
        {
            var pool = new ItemSpawnPool(Context.Prefab, 1);

            var spawn = (ItemSpawnScript)pool.TryGet();
            yield return new WaitForFixedUpdate();

            foreach (var part in spawn.Parts)
                part.Despawn();
            yield return new WaitForFixedUpdate();

            pool.TryGet();
            yield return new WaitForFixedUpdate();

            SpawnsHelper.VerifyNumberOfSpawns(1);
        }

        [UnityTest]
        public IEnumerator ShouldResetPartWhenSpawningAfterDespawn()
        {
            var pool = new ItemSpawnPool(Context.Prefab, 1);

            var spawn = (ItemSpawnScript)pool.TryGet();
            yield return new WaitForFixedUpdate();

            var partsOriginalPositions = PartsOriginalPositionsHelper.GetPartRelativePositions(spawn);

            spawn.DisplaceParts();
            yield return new WaitForFixedUpdate();

            foreach (var part in spawn.Parts)
                part.Despawn();
            yield return new WaitForFixedUpdate();
            
            spawn = (ItemSpawnScript)pool.TryGet();
            yield return new WaitForFixedUpdate();

            PartsOriginalPositionsHelper.VerifyPartInOriginalRelativePositions(spawn, partsOriginalPositions);
        }

        [UnityTest]
        public IEnumerator ReusedSpawnShouldStayUntilAllPartsDespawnedAgain()
        {
            var pool = new ItemSpawnPool(Context.Prefab, 1);

            var spawn = (ItemSpawnScript)pool.TryGet();
            Assert.Greater(spawn.Parts.Count, 1, "Setup failed: the prefab needs more than one part.");

            spawn.Parts.ForEach(part => part.Despawn());
            yield return new WaitForFixedUpdate();
            Assert.IsFalse(spawn.gameObject.activeSelf, "Setup failed: the spawn was not despawned.");

            pool.TryGet();
            VerifySpawnStaysUntilLastPartDespawned(spawn);
        }

        [Test]
        public void ResetSpawnShouldStayUntilAllPartsDespawnedAgain()
        {
            var pool = new ItemSpawnPool(Context.Prefab, 1);

            var spawn = (ItemSpawnScript)pool.TryGet();
            Assert.Greater(spawn.Parts.Count, 1, "Setup failed: the prefab needs more than one part.");

            spawn.Parts[0].Despawn();
            spawn.ResetParts();

            VerifySpawnStaysUntilLastPartDespawned(spawn);
        }

        [Test]
        public void PrefillShouldCreateAllSpawnsInactive()
        {
            const int quantity = 3;
            var pool = new ItemSpawnPool(Context.Prefab, quantity);
            SpawnsHelper.VerifyNumberOfInactiveSpawns(0);

            pool.Prefill(SceneManager.GetActiveScene());

            SpawnsHelper.VerifyNoSpawns();
            SpawnsHelper.VerifyNumberOfInactiveSpawns(quantity);
        }

        [Test]
        public void PrefilledSpawnsShouldBeUsed()
        {
            const int quantity = 3;
            var pool = new ItemSpawnPool(Context.Prefab, quantity);
            pool.Prefill(SceneManager.GetActiveScene());

            for (int i = 0; i < quantity; i++)
                Assert.IsTrue(pool.TryGet().HasSome());

            Assert.IsFalse(pool.TryGet().HasSome());
            SpawnsHelper.VerifyNumberOfSpawns(quantity);
            SpawnsHelper.VerifyNumberOfInactiveSpawns(0);
        }

        [Test]
        public void PrefillShouldOnlyCreateMissingSpawns()
        {
            const int quantity = 3;
            var pool = new ItemSpawnPool(Context.Prefab, quantity);
            pool.TryGet();

            pool.Prefill(SceneManager.GetActiveScene());

            SpawnsHelper.VerifyNumberOfSpawns(1);
            SpawnsHelper.VerifyNumberOfInactiveSpawns(quantity - 1);
        }

        [UnityTest]
        public IEnumerator PrefilledSpawnsShouldBeInGivenScene()
        {
            const int quantity = 2;
            var scene = SceneManager.CreateScene("Prefill Scene");
            Assert.AreNotEqual(scene, SceneManager.GetActiveScene(), "Setup failed: the scene is the active one.");

            var pool = new ItemSpawnPool(Context.Prefab, quantity);
            pool.Prefill(scene);

            Assert.AreEqual(quantity, scene.rootCount);
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        static void VerifySpawnStaysUntilLastPartDespawned(ItemSpawnScript spawn)
        {
            for (var i = 0; i < spawn.Parts.Count; i++)
            {
                Assert.IsTrue(spawn.gameObject.activeSelf, $"Despawned after {i} of {spawn.Parts.Count} parts.");
                spawn.Parts[i].Despawn();
            }

            Assert.IsFalse(spawn.gameObject.activeSelf);
        }
    }
}