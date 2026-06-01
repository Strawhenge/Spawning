using FunctionalUtilities;
using UnityEngine;
using UnityEngine.Pool;

namespace Strawhenge.Spawning.Unity.Peds.Ped
{
    public class PedScript : MonoBehaviour
    {
        [SerializeField, Tooltip("Optional.")] BasePedPlacementScript _placement;
        [SerializeField, Tooltip("Optional.")] BasePedResetterScript _resetter;

        Maybe<IObjectPool<PedScript>> _pool = Maybe.None<IObjectPool<PedScript>>();
        IPedPlacement _pedPlacement;
        Maybe<IPedResetter> _pedResetter;

        void Awake()
        {
            _pedPlacement = _placement != null
                ? _placement.Placer
                : new PedPlacement(transform.root.gameObject);

            _pedResetter = _resetter != null
                ? Maybe.Some(_resetter.Resetter)
                : Maybe.None<IPedResetter>();
        }

        public void SetPool(IObjectPool<PedScript> pool) => _pool = Maybe.Some(pool);

        public void ResetPed() => _pedResetter.Do(resetter => resetter.Reset());

        public void PlaceAt(Vector3 position, Quaternion rotation)
        {
            _pedPlacement.PlaceAt(position, rotation);
            gameObject.SetActive(true);
        }

        public void Despawn()
        {
            if (_pool.HasSome(out var pool))
                pool.Release(this);
            else
                Destroy(gameObject);
        }
    }
}