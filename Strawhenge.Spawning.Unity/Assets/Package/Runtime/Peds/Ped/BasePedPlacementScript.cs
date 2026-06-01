using UnityEngine;

namespace Strawhenge.Spawning.Unity.Peds.Ped
{
    public abstract class BasePedPlacementScript : MonoBehaviour
    {
        public abstract IPedPlacement Placer { get; }
    }
}