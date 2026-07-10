using UnityEngine;

public class SkillController : MonoBehaviour
{
    private PlayerController _controller;

    public Skill skill1;
    public Skill skill2;
    public Skill skill3;

    private float _lastUseTime;

    private void Awake()
    {
        _controller = GetComponent<PlayerController>();
    }

    private void Update()
    {
        HandleSkills();
    }

    private void HandleSkills()
    {
        if (_controller.Input.Skill1Pressed)
            TryUse(skill1);

        if (_controller.Input.Skill2Pressed)
            TryUse(skill2);

        if (_controller.Input.Skill3Pressed)
            TryUse(skill3);
    }

    private void TryUse(Skill skill)
    {
        if (skill == null)
            return;

        if (Time.time < _lastUseTime + skill.cooldown)
            return;

        _lastUseTime = Time.time;

        ExecuteSkill(skill);
    }

    private void ExecuteSkill(Skill skill)
    {
        _controller.StateMachine.ChangeState(PlayerState.Attack);
        _controller.Animation.PlayAttack();

        switch (skill.skillType)
        {
            case SkillType.Melee:
                skill.Execute(_controller);
                break;

            case SkillType.Projectile:
                skill.Execute(_controller);
                break;

            case SkillType.Dash:
                skill.Execute(_controller);
                break;
        }
    }
}