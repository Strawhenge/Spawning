using Strawhenge.Spawning.Unity.Items.Spawns;

namespace Strawhenge.Spawning.Unity.Items.Pooling
{
    public interface IItemSpawnQuantity
    {
        ItemSpawnScript Prefab { get; }
        int Quantity { get; }
    }
}