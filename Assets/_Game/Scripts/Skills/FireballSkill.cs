using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "Game/Skills/Fireball")]
public class FireballSkill : Skill
{
    private const float LaunchAngle = 45f;

    [Header("Fireball")]
    [FormerlySerializedAs("damage")]
    [SerializeField] private int _damage = 30;
    [SerializeField, Min(0.1f)] private float _throwDistance = 10f;
    [SerializeField, Min(0f)] private float _explosionRadius = 1f;
    [SerializeField, Min(0.1f)] private float _lifetime = 3f;
    [SerializeField, Min(0f)] private float _launchHeight = 1f;
    [FormerlySerializedAs("projectilePrefab")]
    [SerializeField] private FireballProjectile _projectilePrefab;
    [SerializeField] private LayerMask _enemyLayer;

    public int Damage => _damage;
    public float ThrowDistance => _throwDistance;
    public float ExplosionRadius => _explosionRadius;
    public float Lifetime => _lifetime;
    public float LaunchHeight => _launchHeight;
    public FireballProjectile ProjectilePrefab => _projectilePrefab;
    public LayerMask EnemyLayer => _enemyLayer;

    public override void Execute(PlayerController controller)
    {
        if (controller == null)
        {
            Debug.LogError("FireballSkill requires a PlayerController.");
            return;
        }

        if (_projectilePrefab == null)
        {
            Debug.LogError("FireballSkill has no projectile prefab assigned.", controller);
            return;
        }

        Vector3 forward = controller.transform.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.001f)
        {
            Debug.LogError("FireballSkill could not determine a valid launch direction.", controller);
            return;
        }

        forward.Normalize();

        Vector3 spawnPosition = controller.transform.position + Vector3.up * _launchHeight;
        if (controller.firePoint != null)
        {
            spawnPosition = controller.firePoint.position;
            spawnPosition.y = Mathf.Max(spawnPosition.y, controller.transform.position.y + _launchHeight);
        }

        float gravity = Mathf.Abs(Physics.gravity.y);
        if (gravity < 0.001f)
        {
            Debug.LogError("FireballSkill requires non-zero vertical gravity.", controller);
            return;
        }

        float angleRadians = LaunchAngle * Mathf.Deg2Rad;
        float speed = Mathf.Sqrt(_throwDistance * gravity / Mathf.Sin(2f * angleRadians));
        Vector3 launchVelocity =
            forward * (speed * Mathf.Cos(angleRadians)) +
            Vector3.up * (speed * Mathf.Sin(angleRadians));

        FireballProjectile projectile = Instantiate(
            _projectilePrefab,
            spawnPosition,
            Quaternion.LookRotation(forward));

        projectile.Initialize(
            launchVelocity,
            _damage,
            _explosionRadius,
            _lifetime,
            _enemyLayer,
            controller.GetComponentsInChildren<Collider>());
    }
}
