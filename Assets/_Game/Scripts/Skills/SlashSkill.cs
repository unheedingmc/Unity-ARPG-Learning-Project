using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "Game/Skills/Slash")]
public class SlashSkill : Skill
{
    [FormerlySerializedAs("damage")]
    [SerializeField] private int _damage = 10;
    public float angle = 60f;

    public override void Execute(PlayerController controller)
    {
        Vector3 origin = controller.transform.position;

        Collider[] hits = Physics.OverlapSphere(
            origin,
            range,   // ✅ 来自 Skill
            controller.Combat.enemyLayer
        );

        foreach (var hit in hits)
        {
            Vector3 dir = (hit.transform.position - origin).normalized;

            float a = Vector3.Angle(controller.transform.forward, dir);

            if (a < angle)
            {
                Health h = hit.GetComponent<Health>();

                DamageSystem.DealDamage(
                    h,
                    _damage,
                    dir,
                    5f
                );
            }
        }
    }
}
