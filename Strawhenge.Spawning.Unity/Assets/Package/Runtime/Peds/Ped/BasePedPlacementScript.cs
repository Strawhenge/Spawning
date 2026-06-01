using UnityEngine;

namespace Strawhenge.Spawning.Unity.Peds
{
    public abstract class BasePedPlacementScript : MonoBehaviour
    {
        public abstract IPedPlacement Placer { get; }
    }
}