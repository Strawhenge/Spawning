using Strawhenge.Common.Extensions;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Strawhenge.Spawning.Unity.Items.Spawns
{
    [CreateAssetMenu(menuName = "Strawhenge/Spawning/Item Spawn Collection")]
    public class ItemSpawnCollectionScriptableObject : ScriptableObject, IItemSpawnCollection
    {
        [SerializeField] ItemSpawnScript[] _spawns;

        public IReadOnlyList<ItemSpawnScript> GetSpawnPrefabs() =>
            _spawns
                .ExcludeNull()
                .Distinct()
                .ToArray();
    }
}