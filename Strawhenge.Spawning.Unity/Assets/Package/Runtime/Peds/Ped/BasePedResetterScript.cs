using UnityEngine;

namespace Strawhenge.Spawning.Unity.Peds.Ped
{
    public abstract class BasePedResetterScript : MonoBehaviour
    {
        public abstract IPedResetter Resetter { get; }
    }
}