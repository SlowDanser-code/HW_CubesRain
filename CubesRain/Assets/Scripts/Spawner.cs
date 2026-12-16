using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public abstract class Spawner<T> : MonoBehaviour, ISpawnerStatistics
    where T : MonoBehaviour
{
    [SerializeField] private T _prefab;

    private ObjectPool<T> _pool;

    private readonly HashSet<T> _activeObjects =
        new HashSet<T>();

    public int SpawnedCount { get; private set; }
    public int CreatedCount { get; private set; }

    public int ActiveCount
    {
        get
        {
            if (_pool == null)
            {
                return 0;
            }

            return _pool.CountActive;
        }
    }

    public event Action StatisticsChanged;

    protected virtual void Awake()
    {
        _pool = new ObjectPool<T>(
            CreateObject,
            null,
            OnObjectReleased,
            OnObjectDestroyed);
    }

    protected virtual void OnDestroy()
    {
        foreach (T spawnedObject in _activeObjects)
        {
            if (spawnedObject != null)
            {
                Unsubscribe(spawnedObject);

                Destroy(spawnedObject.gameObject);
            }
        }

        _activeObjects.Clear();

        _pool?.Clear();
    }

    protected T Spawn(Vector3 position)
    {
        T spawnedObject = _pool.Get();

        _activeObjects.Add(spawnedObject);

        Subscribe(spawnedObject);

        spawnedObject.transform.SetPositionAndRotation(
            position,
            Quaternion.identity);

        spawnedObject.gameObject.SetActive(true);

        PrepareObject(spawnedObject);

        SpawnedCount++;

        StatisticsChanged?.Invoke();

        return spawnedObject;
    }

    protected void Release(T spawnedObject)
    {
        if (_activeObjects.Remove(spawnedObject) == false)
        {
            return;
        }

        Unsubscribe(spawnedObject);

        _pool.Release(spawnedObject);

        StatisticsChanged?.Invoke();
    }

    protected abstract void PrepareObject(T spawnedObject);

    protected abstract void Subscribe(T spawnedObject);

    protected abstract void Unsubscribe(T spawnedObject);

    private T CreateObject()
    {
        T spawnedObject = Instantiate(_prefab, transform);

        spawnedObject.gameObject.SetActive(false);

        CreatedCount++;

        return spawnedObject;
    }

    private void OnObjectReleased(T spawnedObject)
    {
        spawnedObject.gameObject.SetActive(false);
    }

    private void OnObjectDestroyed(T spawnedObject)
    {
        Destroy(spawnedObject.gameObject);
    }
}