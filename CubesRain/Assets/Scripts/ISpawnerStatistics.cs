using System;

public interface ISpawnerStatistics
{
    int SpawnedCount { get; }
    int CreatedCount { get; }
    int ActiveCount { get; }

    event Action StatisticsChanged;
}