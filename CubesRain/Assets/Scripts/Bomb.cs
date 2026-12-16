using System;
using System.Collections;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    private const float InitialAlpha = 1f;
    private const float FinalAlpha = 0f;

    [SerializeField] private MeshRenderer _meshRenderer;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private BombExplosion _explosion;

    [SerializeField, Min(0.01f)] private float _minimumLifetime = 2f;
    [SerializeField, Min(0.01f)] private float _maximumLifetime = 5f;

    private Material _material;
    private Coroutine _fadeCoroutine;

    public event Action<Bomb> LifetimeEnded;

    private void Awake()
    {
        _material = _meshRenderer.material;
    }

    private void OnDisable()
    {
        StopFadeCoroutine();
    }

    private void OnDestroy()
    {
        if (_material != null)
        {
            Destroy(_material);
        }
    }

    public void PrepareForSpawn()
    {
        StopFadeCoroutine();

        ResetPhysics();

        SetAlpha(InitialAlpha);

        float lifetime = UnityEngine.Random.Range(
            _minimumLifetime,
            _maximumLifetime);

        _fadeCoroutine = StartCoroutine(Fade(lifetime));
    }

    private IEnumerator Fade(float duration)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            yield return null;

            elapsedTime += Time.deltaTime;

            float progress = elapsedTime / duration;

            float alpha = Mathf.Lerp(
                InitialAlpha,
                FinalAlpha,
                progress);

            SetAlpha(alpha);
        }

        SetAlpha(FinalAlpha);

        _fadeCoroutine = null;

        _explosion.Explode();

        LifetimeEnded?.Invoke(this);
    }

    private void SetAlpha(float alpha)
    {
        Color color = _material.color;

        color.a = alpha;

        _material.color = color;
    }

    private void ResetPhysics()
    {
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
    }

    private void StopFadeCoroutine()
    {
        if (_fadeCoroutine == null)
        {
            return;
        }

        StopCoroutine(_fadeCoroutine);
        _fadeCoroutine = null;
    }
}