using UnityEngine;

namespace Strawhenge.Spawning.Unity.Peds
{
    public abstract class BasePedResetterScript : MonoBehaviour
    {
        public abstract IPedResetter Resetter { get; }
    }
}