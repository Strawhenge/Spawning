using System;
using System.Collections.Generic;

namespace Strawhenge.Spawning.Unity.Items.Spawns
{
    public class EmptyItemSpawnCollection : IItemSpawnCollection
    {
        public static IItemSpawnCollection Instance { get; } = new EmptyItemSpawnCollection();

        EmptyItemSpawnCollection()
        {
        }

        public IReadOnlyList<ItemSpawnScript> GetSpawnPrefabs() => Array.Empty<ItemSpawnScript>();
    }
}