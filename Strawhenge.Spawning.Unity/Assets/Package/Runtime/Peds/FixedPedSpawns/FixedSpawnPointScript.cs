using Strawhenge.Common.Extensions;
using Strawhenge.Common.Unity.Events;
using Strawhenge.Spawning.Unity.Helpers;
using Strawhenge.Spawning.Unity.Peds.Ped;
using Strawhenge.Spawning.Unity.Peds.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Strawhenge.Spawning.Unity.Peds.FixedPedSpawns
{
    public class FixedSpawnPointScript : MonoBehaviour
    {
        [SerializeField] PedScript _prefab;
        [SerializeField] EventScriptableObject[] _onSpawnEvents;

        [SerializeField, Min(0.1f), Tooltip("In seconds.")]
        float _despawnCheckInterval = 5;

        PedScript _ped;
        bool _hasBeenSpawned;
        Coroutine _flagForDespawn;
        BasePlayerPedSpawningScript _player;

        public bool HasSpawned => _ped != null && _ped.gameObject.activeSelf;

        public float DespawnCheckInterval => _despawnCheckInterval;

        internal void SetPlayer(BasePlayerPedSpawningScript player) => _player = player;

        // In Start, so the ped is created while the scene loads, rather than when the player arrives.
        void Start()
        {
            if (_ped == null)
                CreatePed();
        }

        void OnDestroy()
        {
            if (_ped != null)
                Destroy(_ped.gameObject);
        }

        /// <returns>True if the ped was placed, false if it was already spawned.</returns>
        internal bool Spawn()
        {
            if (HasSpawned)
            {
                UnflagForDespawn();
                return false;
            }

            // Only if something destroyed the ped.
            if (_ped == null)
                CreatePed();

            // The ped is reused, so it's put back to how it started. A new one needs nothing.
            if (_hasBeenSpawned)
                _ped.ResetPed();

            _hasBeenSpawned = true;
            _ped.PlaceAt(transform.position, transform.rotation);

            _onSpawnEvents.ForEach(x => x.Invoke(_ped.gameObject));
            return true;
        }

        internal void Despawn()
        {
            if (!HasSpawned)
                return;

            if (!CanDespawn())
            {
                FlagForDespawn();
                return;
            }

            Deactivate();
        }

        void CreatePed()
        {
            _ped = Instantiate(_prefab, transform.position, transform.rotation);
            _ped.gameObject.SetActive(false);
            _hasBeenSpawned = false;

            // New objects go in the active scene, which may be a loading screen that is about to be unloaded.
            if (_ped.transform.parent == null)
                SceneManager.MoveGameObjectToScene(_ped.gameObject, gameObject.scene);
        }

        void Deactivate()
        {
            _flagForDespawn = null;

            if (_ped != null)
                _ped.gameObject.SetActive(false);
        }

        void FlagForDespawn()
        {
            if (_flagForDespawn != null)
                return;

            _flagForDespawn = StartCoroutine(
                CoroutineHelper.DoWhen(Deactivate, CanDespawn, _despawnCheckInterval));
        }

        void UnflagForDespawn()
        {
            if (_flagForDespawn == null)
                return;

            StopCoroutine(_flagForDespawn);
            _flagForDespawn = null;
        }

        bool CanDespawn()
        {
            if (_player == null || _ped == null)
                return true;

            return _player.CanDespawn(_ped.gameObject);
        }
    }
}
