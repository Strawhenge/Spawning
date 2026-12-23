using Strawhenge.Common.Extensions;
using Strawhenge.Common.Unity.Helpers;
using Strawhenge.Spawning.Unity.Peds.Player;
using System.Collections;
using UnityEngine;

namespace Strawhenge.Spawning.Unity.Peds.FixedPedSpawns
{
    public class FixedSpawnsScript : MonoBehaviour
    {
        [SerializeField] BasePlayerPedSpawningScript _player;

        FixedSpawnPointScript[] _fixedSpawnPoints;
        Coroutine _spawning;

        void Awake()
        {
            ComponentRefHelper.EnsureSceneComponent(ref _player, nameof(_player), this);

            _fixedSpawnPoints = GetComponentsInChildren<FixedSpawnPointScript>();
            _fixedSpawnPoints.ForEach(p => p.SetPlayer(_player));
        }

        [ContextMenu(nameof(Spawn))]
        void Spawn()
        {
            StopSpawning();
            _spawning = StartCoroutine(SpawnOnePerFrame());
        }

        [ContextMenu(nameof(Despawn))]
        void Despawn()
        {
            StopSpawning();

            _fixedSpawnPoints
                .ForEach(x => x.Despawn());
        }

        // One ped per frame, so activating several characters at once doesn't cause a hitch.
        IEnumerator SpawnOnePerFrame()
        {
            foreach (var spawnPoint in _fixedSpawnPoints)
            {
                if (spawnPoint.Spawn())
                    yield return null;
            }

            _spawning = null;
        }

        void StopSpawning()
        {
            if (_spawning == null)
                return;

            StopCoroutine(_spawning);
            _spawning = null;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject == _player.gameObject)
                Spawn();
        }

        void OnTriggerExit(Collider other)
        {
            if (other.gameObject == _player.gameObject)
                Despawn();
        }
    }
}
