using TMPro;
using UnityEngine;

public class SpawnerView : MonoBehaviour
{
    [SerializeField] private MonoBehaviour _spawner;
    [SerializeField] private TMP_Text _statisticsText;
    [SerializeField] private string _title;

    private ISpawnerStatistics _statistics;

    private void Awake()
    {
        _statistics = _spawner as ISpawnerStatistics;

        if (_statistics == null)
        {
            Debug.LogError(
                "Spawner must implement ISpawnerStatistics",
                this);

            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (_statistics == null)
        {
            return;
        }

        _statistics.StatisticsChanged += Refresh;

        Refresh();
    }

    private void OnDisable()
    {
        if (_statistics == null)
        {
            return;
        }

        _statistics.StatisticsChanged -= Refresh;
    }

    private void Refresh()
    {
        _statisticsText.text =
            $"{_title}\n" +
            $"Spawned: {_statistics.SpawnedCount}\n" +
            $"Created: {_statistics.CreatedCount}\n" +
            $"Active: {_statistics.ActiveCount}";
    }
}