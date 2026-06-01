namespace Strawhenge.Spawning.Unity.Peds.Player.Settings
{
    public interface IPedSpawnSettings
    {
        float MinDespawnDistance { get; }

        float MinSpawnDistance { get; }

        float MinSpawnDistanceWhenVisible { get; }

        float MinSpawnDistanceFromEntrance { get; }

        float MaxSpawnDistance { get; }
    }
}