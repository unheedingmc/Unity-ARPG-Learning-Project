using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "Game/Skills/Slash")]
public class SlashSkill : Skill
{
    [FormerlySerializedAs("range")]
    [SerializeField, Min(0f)] private float _range = 2f;
    [FormerlySerializedAs("angle")]
    [SerializeField, Range(0f, 180f)] private float _halfAngle = 60f;
    [SerializeField, Min(0f)] private float _knockback = 5f;

    public override void Execute(PlayerController controller)
    {
        if (controller == null || controller.Combat == null)
        {
            Debug.LogError("SlashSkill requires a PlayerController with PlayerCombat.");
            return;
        }

        controller.Combat.PerformMeleeHit(Damage, _range, _halfAngle, _knockback);
    }
}
