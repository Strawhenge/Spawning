using UnityEngine;

namespace Strawhenge.Spawning.Unity.Peds.Ped
{
    public interface IPedPlacement
    {
        void PlaceAt(Vector3 position, Quaternion rotation);
    }
}