using UnityEngine;

public class FireballProjectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f;
    public float damage = 30f;

    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();

        Destroy(gameObject, lifeTime); // ✔ 正常寿命
    }

    public void Init(Vector3 direction)
    {
        transform.forward = direction;
        _rb.velocity = direction * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        // ❌ 防止打到自己层
        if (other.CompareTag("Player"))
            return;

        Health h = other.GetComponent<Health>();

        if (h != null)
        {
            Vector3 dir = (other.transform.position - transform.position).normalized;

            DamageSystem.DealDamage(h, (int)damage, dir, 3f);
        }

        Destroy(gameObject);
    }
}