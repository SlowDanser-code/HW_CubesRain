using System.Collections.Generic;
using UnityEngine;

public class BombExplosion : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private LayerMask _affectedLayers = Physics.AllLayers;

    [SerializeField, Min(0.01f)] private float _explosionRadius = 5f;
    [SerializeField, Min(0f)] private float _explosionForce = 10f;
    [SerializeField, Min(0f)] private float _upwardsModifier = 1f;

    private readonly HashSet<Rigidbody> _affectedBodies =
        new HashSet<Rigidbody>();

    public void Explode()
    {
        Vector3 explosionPosition = transform.position;

        Collider[] colliders = Physics.OverlapSphere(
            explosionPosition,
            _explosionRadius,
            _affectedLayers,
            QueryTriggerInteraction.Ignore);

        _affectedBodies.Clear();

        foreach (Collider collider in colliders)
        {
            Rigidbody body = collider.attachedRigidbody;

            if (body == null || body == _rigidbody || body.isKinematic)
            {
                continue;
            }

            if (_affectedBodies.Add(body) == false)
            {
                continue;
            }

            body.AddExplosionForce(
                _explosionForce,
                explosionPosition,
                _explosionRadius,
                _upwardsModifier,
                ForceMode.Impulse);
        }

        _affectedBodies.Clear();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            _explosionRadius);
    }
}