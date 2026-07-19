using System.Collections;
using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    [SerializeField] private CubePool _cubePool;
    [SerializeField, Min(0.01f)] private float _spawnInterval = 0.5f;
    [SerializeField] private float _spawnHeight = 10f;
    [SerializeField] private Vector2 _spawnRangeX = new Vector2(-4f, 4f);
    [SerializeField] private Vector2 _spawnRangeZ = new Vector2(-4f, 4f);

    private Coroutine _spawnCoroutine;
    private WaitForSeconds _spawnDelay;

    private void Awake()
    {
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

    private IEnumerator SpawnCubes()
    {
        while (enabled)
        {
            Spawn();

            yield return _spawnDelay;
        }
    }

    private void Spawn()
    {
        FallingCube cube = _cubePool.Get();

        if (cube == null)
        {
            return;
        }

        Vector3 spawnPosition = GetRandomSpawnPosition();

        cube.PrepareForSpawn();

        cube.transform.SetPositionAndRotation(
            spawnPosition,
            Quaternion.identity);

        cube.gameObject.SetActive(true);
    }

    private Vector3 GetRandomSpawnPosition()
    {
        float positionX = Random.Range(
            _spawnRangeX.x,
            _spawnRangeX.y);

        float positionZ = Random.Range(
            _spawnRangeZ.x,
            _spawnRangeZ.y);

        return new Vector3(
            positionX,
            _spawnHeight,
            positionZ);
    }
}