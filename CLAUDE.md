# CLAUDE.md

Guidance for Claude when working in this repository.

## What this is

**Strawhenge Spawning** (`com.strawhenge.spawning`) is a Unity package that spawns things around the player. It has two independent halves:

- **Items**: spawn points that place an item (made of one or more parts) when the player comes near, from pools or by instantiating.
- **Peds**: ambient peds spawned at random points around the player from a pool, and fixed peds spawned by a trigger.

It's one of the Strawhenge packages, alongside Common and FunctionalUtilities, and is used by the Strawhenge game. GitHub: `Strawhenge/Spawning`.

Consumers install it through UPM from the `release` branch:
`https://github.com/Strawhenge/Spawning.git?path=/Strawhenge.Spawning.Unity/Assets/Package#release`

## Repository layout

```
Spawning/                               <- git root
├── README.md                           <- for the package's consumers
├── .github/workflows/release.yml       <- manual release
└── Strawhenge.Spawning.Unity/          <- Unity project (2021.3.17f1)
    ├── Assets/Package/                 <- THE PACKAGE (what ships)
    │   ├── Runtime/                    <- asmdef: Strawhenge.Spawning.Unity (autoReferenced: false)
    │   │   ├── Assembly.cs             <- InternalsVisibleTo the Editor and test assemblies
    │   │   ├── Helpers/                <- CoroutineHelper
    │   │   ├── Items/                  <- PlayerItemSpawnRadiusScript
    │   │   │   ├── Pooling/            <- ItemSpawnPool, its container, container script and asset
    │   │   │   ├── SpawnPoints/        <- ItemSpawnPointScript and its blocking layers
    │   │   │   ├── SpawnSources/       <- IItemSpawnSource: where a point gets its item from
    │   │   │   └── Spawns/             <- ItemSpawnScript, ItemSpawnPartScript, collections of prefabs
    │   │   └── Peds/
    │   │       ├── FixedPedSpawns/     <- FixedSpawnsScript (trigger) and FixedSpawnPointScript
    │   │       ├── Ped/                <- PedScript, PedPool, placement and resetter extension points
    │   │       ├── PedSpawner/         <- PedSpawnerScript and PedSpawnPointScript
    │   │       └── Player/             <- BasePlayerPedSpawningScript, its implementation, SpawnChecker, Settings/
    │   └── Editor/                     <- asmdef: Strawhenge.Spawning.Unity.Editor; ItemSpawnMakerWizard
    └── Assets/Tests/                   <- asmdef: Strawhenge.Spawning.Unity.Tests. NOT part of the package
        ├── PlayModeTests/              <- the tests, each group beside its scene and context script
        └── Resources/                  <- prefabs, materials and assets for the tests, and the manual scene
                                           Scenes/Item Spawn Points.unity
```

## Dependencies

- `com.strawhenge.common`: `ComponentRefHelper`, `SerializedSource<,,>`, `LoggerScript` / `UnityLogger`, `EventScriptableObject`, `CycleList` / `Cycle`, and extensions such as `ExcludeNull`, `ForEach` and `GetOrAddComponent`.
- `com.strawhenge.functionalutilities`: `Maybe<T>`.

Both come from their repos' `release` branches, through `Packages/manifest.json`. Unity doesn't install a package's git dependencies, so a project using this package must list both in its own manifest. Changes to them belong in their own repos.

## Architecture notes

### Items

- **`ItemSpawnScript`** is an item: a root with one or more **`ItemSpawnPartScript`** children (a stack of blocks, or a bin and its lid). `Strawhenge → Spawning → Item Spawn Maker` builds one from part prefabs. It records its parts' local positions in `Awake`, so it must have been active once before `Parts` is read or it's reset.
- **Despawning** goes part by part: whatever takes a part calls `ItemSpawnPartScript.Despawn()`. Once as many parts as the item has have despawned, the item itself does, and raises `Despawned`. What despawning does is set by whoever created the item (`DespawnStrategy`, `DespawnPartStrategy`): the pool deactivates and releases, `InstantiateItemSpawnSource` destroys. Anything that creates items must set both, or despawning logs an error.
- **`ResetParts()`** puts an item back as new: every part active, in its original place, with none counted as despawned. Any state added to an item or part that changes while it's in use must be reset there, as it's what both kinds of reuse go through (below).
- **`ItemSpawnPointScript`** spawns when the `PlayerItemSpawnRadiusScript` (a kinematic trigger sphere on the player) enters its trigger, unless it still has an item or something on its blocking layers is inside it. The item is parented to the point.
- **Sources:** each point has an `ItemSpawnSourceScript`, shared between points, which picks from a collection of prefabs.
  - With a pool container, it takes the next item available from the collection's pools (`PooledItemSpawnSource`). When they're all in use, it takes one from another of its points (`SpawnPointItemSpawnSource`, through `TakeItem()`), even if some of its parts are gone, and resets it. Neither the point nor any part still in use may be in the player's radius (`CanTakeItem`), as parts can be moved away from their point and mustn't vanish near the player. If there's none to take, the point stays empty.
  - Without one, it instantiates a random prefab each time (`InstantiateItemSpawnSource`).
- **Pools:** `ItemSpawnPoolContainerScript` holds an `ItemSpawnPool` per prefab, from an `ItemSpawnPoolScriptableObject` (prefab + quantity). A pool never has more than its quantity. The container is built lazily, as sources ask for it in their own `Awake`.
- **Prefilling:** the container script creates every item its pools can hold in `Start`, so nothing is instantiated during play. The items are put in the container's own scene (`Prefill(Scene)`): new objects go in the active scene, which may be a loading screen, and would be unloaded with it. Each is active for a moment as it's created, at its prefab's position, so `Awake` and `OnEnable` run then, but no physics step does. A pooled item that has been released stays parented to the point that last used it.
- **Player radius:** the spawn point gives each item it spawns the `PlayerItemSpawnRadiusScript` it uses itself, for `IsInPlayerRadius()`, which is false for an item that hasn't been given one. Parts that are inactive (already taken) don't count. Items and parts never search the scene for it: they're created in bulk.

### Peds

- **`PedScript`** is on every ped. `PlaceAt` goes through an optional `BasePedPlacementScript` (else the root transform is moved) and activates the ped; `ResetPed` goes through an optional `BasePedResetterScript`. Consumers derive from these for characters that can't just be moved or reused (a character controller, AI state, health). `Despawn` releases the ped to its pool, or destroys it without one.
- **`PedSpawnerScript`** keeps up to `_maxSpawns` ambient peds around the player. Three repeating timers update which spawn points are in range, spawn at a random one that's allowed, and despawn peds. `PedPool` has an `ObjectPool` per prefab and goes round them in turn. `_preloadEachPedCount` of each are created in `Start`.
- **`PedSpawnPointScript`** has a cooldown, and can be an entrance (a doorway), where peds may appear in view. It invokes its `_onSpawnEvents` with the ped at the end of the frame.
- **`BasePlayerPedSpawningScript`** answers where peds may spawn and despawn. `PlayerPedSpawningScript` does so from distance and whether the camera can see the position (`SpawnChecker`, `IPedSpawnSettings`). Tests use `FakePlayerPedSpawningScript`.
- **Fixed peds:** each `FixedSpawnPointScript` creates its ped in `Start`, inactive, in its own scene, and reuses it: no peds are created during play. `FixedSpawnsScript` is a trigger that spawns its points one per frame when the player enters (`Spawn()` returns whether it placed a ped), and despawns them when the player leaves. Despawning deactivates the ped; spawning it again resets it (`PedScript.ResetPed`) before placing it, so a consumer's resetter must put back everything that changes during play. A ped that can't despawn yet is checked again every `_despawnCheckInterval`, until it can or the player comes back. If something destroys the ped, the point creates a new one when it next spawns.

## Code conventions

- Leave out `private` and `internal` where they're the default. Fields are `_camelCase`, and `readonly` where possible.
- Serialized fields are private with `[SerializeField]`. Renaming one needs `[FormerlySerializedAs]`, or the data saved in consumers' prefabs and scenes is lost.
- Suffixes: `...Script` for MonoBehaviours (`Base...Script` for abstract ones), `...ScriptableObject` for ScriptableObjects, `Serialized...` for `[Serializable]` inline equivalents. One type per file.
- Keep logic in plain C# classes and MonoBehaviours thin. Build what a script exposes lazily (`Container => _container ??= Create()`) and in `Awake`, so the order scripts wake in doesn't matter.
- Use `Maybe<T>` for a value that may be missing, and null objects (`NullItemSpawnSource`, `EmptyItemSpawnCollection`) rather than null checks.
- Find references that aren't set with Common's `ComponentRefHelper`, which warns. A setup problem is logged and falls back to something harmless, never throws.
- Don't look up serialized fields in Editor code with string literals: expose the name from the class, as `ItemSpawnScript.PartsFieldName` does.
- Namespaces follow the folders. C# 9, as Unity 2021.3 supports (no file-scoped namespaces or global usings).
- Create and search for objects while loading, not during play, and avoid allocating every frame.
- Removing or renaming anything public, or changing what a serialized field means, breaks consumers. Ask first.

## Working safely in a Unity project

- Every file and folder under `Assets/` has a `.meta` file holding its GUID. Move or rename it along with its file, and never change an existing GUID. Unity ignores files without one in an installed package, so for a new file let Unity generate it, then commit it.
- Don't edit `Library/`, `Temp/`, `Logs/`, `obj/`, `UserSettings/` or generated `.csproj` / `.sln` files.
- Avoid hand-editing `.unity`, `.prefab` and `.asset` files. Describe the change for the user to make in the Editor.
- Package code must not reference anything in `Assets/Tests`.
- The repo stores LF line endings. Some files start with a UTF-8 BOM; keep it when editing.
- Nothing here compiles outside Unity, and there's no CI for it. Without Unity, say that changes are uncompiled and give the user a checklist.

## Testing

PlayMode tests are in `Assets/Tests/PlayModeTests`. Run them from **Window → General → Test Runner → PlayMode → Run All**.

- Each group has a scene, a `...ContextScript` deriving from `BaseTestContextScript` that holds the scene's references, and test classes deriving from `BaseTest<TContext>`, which loads the scene before every test and fails if the context isn't valid.
- A new test scene needs a constant in `SceneNames` and an entry in Build Settings, or it won't load.
- `SpawnsHelper` counts active and inactive items. Wait for `WaitForFixedUpdate` after moving the player, as spawning is driven by triggers.
- The spawn point test scene has no pool container, so its points instantiate. Pools are tested directly in `ItemSpawnPoolTests`; the manual scene, `Resources/Scenes/Item Spawn Points.unity`, uses a container.
- For a bug fix, add a test that fails without it.

## Git workflow

- `master` is the main branch. Work on a branch and open a pull request for the user to review; don't merge it yourself. When work is split into branches, each gets its own pull request.
- **Releasing:** the user runs the **Release** workflow by hand (GitHub → Actions → Release). It stamps `package.json` with version `2.0.<run number>` and recreates the `release` branch. It doesn't build or run the tests, so run them in Unity first. Never start a release, commit to `release`, or change the version in `package.json` unless asked.
