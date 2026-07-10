using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    private PlayerController _controller;
    private float _lastAttackTime;

    public LayerMask enemyLayer;

    private void Awake()
    {
        _controller = GetComponent<PlayerController>();
    }

    private void Update()
    {
        HandleAttack();
    }

    private void HandleAttack()
    {
        if (!_controller.Input.AttackPressed)
            return;

        if (_controller.StateMachine.CurrentState == PlayerState.Attack)
            return;

        float cd = _controller.Data.attackCooldown;

        if (Time.time < _lastAttackTime + cd)
            return;

        StartAttack();
    }

    private void StartAttack()
    {
        _lastAttackTime = Time.time;

        _controller.StateMachine.ChangeState(PlayerState.Attack);
        _controller.Animation.PlayAttack();

        DoDamage();
    }

    private void DoDamage()
    {
        float range = _controller.Data.attackRange;
        int damage = _controller.Data.attack;

        Collider[] hits = Physics.OverlapSphere(transform.position, range, enemyLayer);

        foreach (var hit in hits)
        {
            Vector3 dir = (hit.transform.position - transform.position).normalized;

            float angle = Vector3.Angle(transform.forward, dir);

            // 🎯 扇形范围（120度）
            if (angle < 60f)
            {
                Health h = hit.GetComponent<Health>();

                DamageSystem.DealDamage(
                    h,
                    damage,
                    dir,
                    5f
                );
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 2f);
    }
}