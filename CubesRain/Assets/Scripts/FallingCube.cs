using System;
using System.Collections;
using UnityEngine;

public class FallingCube : MonoBehaviour
{
    [SerializeField] private MeshRenderer _meshRenderer;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private Color _initialColor = Color.white;
    [SerializeField] private Color _collisionColor = Color.red;
    [SerializeField, Min(0f)] private float _minimumLifetime = 2f;
    [SerializeField, Min(0f)] private float _maximumLifetime = 5f;

    private Material _material;
    private bool _hasTouchedPlatform;
    private Coroutine _lifetimeCoroutine;

    public event Action<FallingCube> LifetimeEnded;

    private void Awake()
    {
        _material = _meshRenderer.material;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_hasTouchedPlatform)
        {
            return;
        }

        if (collision.gameObject.TryGetComponent<Platform>(out _) == false)
        {
            return;
        }

        _hasTouchedPlatform = true;

        ChangeColor();
        StartLifetimeCountdown();
    }

    public void PrepareForSpawn()
    {
        StopLifetimeCoroutine();

        _hasTouchedPlatform = false;
        _material.color = _initialColor;

        ResetPhysics();
    }

    private void ChangeColor()
    {
        _material.color = _collisionColor;
    }

    private void StartLifetimeCountdown()
    {
        float lifetime = UnityEngine.Random.Range(
            _minimumLifetime,
            _maximumLifetime);

        _lifetimeCoroutine = StartCoroutine(
            WaitForLifetimeEnding(lifetime));
    }

    private IEnumerator WaitForLifetimeEnding(float delay)
    {
        yield return new WaitForSeconds(delay);

        _lifetimeCoroutine = null;

        LifetimeEnded?.Invoke(this);
    }

    private void ResetPhysics()
    {
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
    }

    private void StopLifetimeCoroutine()
    {
        if (_lifetimeCoroutine == null)
        {
            return;
        }

        StopCoroutine(_lifetimeCoroutine);
        _lifetimeCoroutine = null;
    }
}