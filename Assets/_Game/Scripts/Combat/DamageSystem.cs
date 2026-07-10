using UnityEngine;

public static class DamageSystem
{
    public static void DealDamage(Health target, int damage, Vector3 hitDir, float knockback)
    {
        if (target == null)
            return;

        target.TakeDamage(damage);

        var rb = target.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(hitDir * knockback, ForceMode.Impulse);
        }
    }
}