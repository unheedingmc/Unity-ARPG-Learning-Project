using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerCombat : MonoBehaviour
{
    [FormerlySerializedAs("enemyLayer")]
    [SerializeField] private LayerMask _enemyLayer;

    public LayerMask EnemyLayer => _enemyLayer;

    public void PerformMeleeHit(int damage, float range, float halfAngle, float knockback)
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            Mathf.Max(0f, range),
            _enemyLayer,
            QueryTriggerInteraction.Collide);

        var damagedTargets = new HashSet<Health>();

        foreach (Collider hit in hits)
        {
            Health target = hit.GetComponentInParent<Health>();
            if (target == null || !damagedTargets.Add(target))
                continue;

            Vector3 direction = target.transform.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f)
                direction = transform.forward;
            else
                direction.Normalize();

            if (Vector3.Angle(transform.forward, direction) > halfAngle)
                continue;

            DamageSystem.DealDamage(target, damage, direction, knockback);
        }
    }
}
