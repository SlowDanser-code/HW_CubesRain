using UnityEngine;

public class BombSpawner : Spawner<Bomb>
{
    [SerializeField] private CubeSpawner _cubeSpawner;

    private void OnEnable()
    {
        _cubeSpawner.CubeReleased += SpawnAt;
    }

    private void OnDisable()
    {
        _cubeSpawner.CubeReleased -= SpawnAt;
    }

    public void SpawnAt(Vector3 position)
    {
        Spawn(position);
    }

    protected override void PrepareObject(Bomb bomb)
    {
        bomb.PrepareForSpawn();
    }

    protected override void Subscribe(Bomb bomb)
    {
        bomb.LifetimeEnded += OnBombLifetimeEnded;
    }

    protected override void Unsubscribe(Bomb bomb)
    {
        bomb.LifetimeEnded -= OnBombLifetimeEnded;
    }

    private void OnBombLifetimeEnded(Bomb bomb)
    {
        Release(bomb);
    }
}