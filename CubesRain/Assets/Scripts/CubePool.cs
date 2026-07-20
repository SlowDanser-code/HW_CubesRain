using System.Collections.Generic;
using UnityEngine;

public class CubePool : MonoBehaviour
{
    [SerializeField] private FallingCube _cubePrefab;
    [SerializeField, Min(1)] private int _initialSize = 20;

    private readonly List<FallingCube> _cubes = new();

    private void Awake()
    {
        CreateInitialCubes();
    }

    public FallingCube Get()
    {
        foreach (FallingCube cube in _cubes)
        {
            if (cube.gameObject.activeSelf == false)
            {
                return cube;
            }
        }

        return CreateCube();
    }

    private void OnDestroy()
    {
        foreach (FallingCube cube in _cubes)
        {
            if (cube != null)
            {
                cube.LifetimeEnded -= OnCubeLifetimeEnded;
            }
        }
    }

    private void CreateInitialCubes()
    {
        for (int i = 0; i < _initialSize; i++)
        {
            CreateCube();
        }
    }

    private FallingCube CreateCube()
    {
        FallingCube cube = Instantiate(_cubePrefab, transform);

        cube.LifetimeEnded += OnCubeLifetimeEnded;

        cube.gameObject.SetActive(false);
        _cubes.Add(cube);

        return cube;
    }

    private void OnCubeLifetimeEnded(FallingCube cube)
    {
        Release(cube);
    }

    private void Release(FallingCube cube)
    {
        cube.gameObject.SetActive(false);
    }
}
