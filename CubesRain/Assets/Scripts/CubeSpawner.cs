using System;
using System.Collections;
using UnityEngine;

public class CubeSpawner : Spawner<FallingCube>
{
    [SerializeField, Min(0.01f)] private float _spawnInterval = 0.5f;
    [SerializeField] private float _spawnHeight = 10f;

    [SerializeField]
    private Vector2 _spawnRangeX =
        new Vector2(-4f, 4f);

    [SerializeField]
    private Vector2 _spawnRangeZ =
        new Vector2(-4f, 4f);

    private Coroutine _spawnCoroutine;
    private WaitForSeconds _spawnDelay;

    public event Action<Vector3> CubeReleased;

    protected override void Awake()
    {
        base.Awake();

        _spawnDelay = new WaitForSeconds(_spawnInterval);
    }

    private void OnEnable()
    {
        _spawnCoroutine = StartCoroutine(SpawnCubes());
    }

    private void OnDisable()
    {
        if (_spawnCoroutine == null)
        {
            return;
        }

        StopCoroutine(_spawnCoroutine);
        _spawnCoroutine = null;
    }

    protected override void PrepareObject(FallingCube cube)
    {
        cube.PrepareForSpawn();
    }

    protected override void Subscribe(FallingCube cube)
    {
        cube.LifetimeEnded += OnCubeLifetimeEnded;
    }

    protected override void Unsubscribe(FallingCube cube)
    {
        cube.LifetimeEnded -= OnCubeLifetimeEnded;
    }

    private IEnumerator SpawnCubes()
    {
        while (enabled)
        {
            Vector3 spawnPosition = GetRandomSpawnPosition();

            Spawn(spawnPosition);

            yield return _spawnDelay;
        }
    }

    private Vector3 GetRandomSpawnPosition()
    {
        float positionX = UnityEngine.Random.Range(
            _spawnRangeX.x,
            _spawnRangeX.y);

        float positionZ = UnityEngine.Random.Range(
            _spawnRangeZ.x,
            _spawnRangeZ.y);

        return new Vector3(
            positionX,
            _spawnHeight,
            positionZ);
    }

    private void OnCubeLifetimeEnded(FallingCube cube)
    {
        Vector3 position = cube.transform.position;

        Release(cube);

        CubeReleased?.Invoke(position);
    }
}