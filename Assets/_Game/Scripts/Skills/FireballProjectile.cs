using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class FireballProjectile : MonoBehaviour
{
    private Rigidbody _rigidbody;
    private Collider _projectileCollider;
    private int _damage;
    private float _explosionRadius;
    private LayerMask _enemyLayer;
    private bool _isInitialized;
    private bool _hasExploded;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _projectileCollider = GetComponent<Collider>();
    }

    public void Initialize(
        Vector3 launchVelocity,
        int damage,
        float explosionRadius,
        float lifetime,
        LayerMask enemyLayer,
        Collider[] ownerColliders)
    {
        if (_rigidbody == null || _projectileCollider == null)
        {
            Debug.LogError("FireballProjectile requires a Rigidbody and Collider.", this);
            Destroy(gameObject);
            return;
        }

        _damage = Mathf.Max(0, damage);
        _explosionRadius = Mathf.Max(0f, explosionRadius);
        _enemyLayer = enemyLayer;

        if (ownerColliders != null)
        {
            foreach (Collider ownerCollider in ownerColliders)
            {
                if (ownerCollider != null && ownerCollider != _projectileCollider)
                    Physics.IgnoreCollision(_projectileCollider, ownerCollider, true);
            }
        }

        _isInitialized = true;
        _rigidbody.velocity = launchVelocity;
        Destroy(gameObject, Mathf.Max(0.1f, lifetime));
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!_isInitialized || _hasExploded)
            return;

        Vector3 explosionPoint = collision.contactCount > 0
            ? collision.GetContact(0).point
            : transform.position;

        Explode(explosionPoint);
    }

    private void Explode(Vector3 explosionPoint)
    {
        _hasExploded = true;
        _projectileCollider.enabled = false;
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.isKinematic = true;

        Collider[] hits = Physics.OverlapSphere(
            explosionPoint,
            _explosionRadius,
            _enemyLayer,
            QueryTriggerInteraction.Collide);

        var damagedTargets = new HashSet<Health>();

        foreach (Collider hit in hits)
        {
            Health target = hit.GetComponentInParent<Health>();
            if (target == null || !damagedTargets.Add(target))
                continue;

            Vector3 hitDirection = target.transform.position - explosionPoint;
            hitDirection.y = 0f;

            if (hitDirection.sqrMagnitude > 0.001f)
                hitDirection.Normalize();

            DamageSystem.DealDamage(target, _damage, hitDirection, 0f);
        }

        Destroy(gameObject);
    }
}
