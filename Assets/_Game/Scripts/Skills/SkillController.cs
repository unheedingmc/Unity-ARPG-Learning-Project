using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(PlayerController))]
public class SkillController : MonoBehaviour
{
    [Header("Skill Bindings")]
    [SerializeField] private Skill _attackSkill;
    [FormerlySerializedAs("skill1")]
    [SerializeField] private Skill _skill1;
    [FormerlySerializedAs("skill2")]
    [SerializeField] private Skill _skill2;
    [FormerlySerializedAs("skill3")]
    [SerializeField] private Skill _skill3;

    [Header("Melee Animation Fallback")]
    [SerializeField, Min(0f)] private float _impactFallbackTime = 0.3f;
    [SerializeField, Min(0.1f)] private float _finishFallbackTime = 0.8f;

    private readonly Dictionary<Skill, float> _nextUseTimes = new Dictionary<Skill, float>();
    private PlayerController _controller;
    private Skill _pendingSkill;
    private bool _pendingSkillExecuted;
    private float _pendingSkillStartTime;

    private void Awake()
    {
        _controller = GetComponent<PlayerController>();
        if (_controller == null)
        {
            Debug.LogError("SkillController requires a PlayerController.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        if (_controller == null || _controller.Input == null)
            return;

        UpdatePendingSkillFallback();

        if (_pendingSkill != null)
            return;

        if (_controller.Input.AttackPressed)
        {
            TryStartSkill(_attackSkill, "Attack");
            return;
        }

        if (_controller.Input.Skill1Pressed)
        {
            TryStartSkill(_skill1, "Skill 1");
            return;
        }

        if (_controller.Input.Skill2Pressed)
        {
            TryStartSkill(_skill2, "Skill 2");
            return;
        }

        if (_controller.Input.Skill3Pressed)
            TryStartSkill(_skill3, "Skill 3");
    }

    private void TryStartSkill(Skill skill, string bindingName)
    {
        if (skill == null)
        {
            Debug.LogError($"SkillController has no skill assigned to {bindingName}.", this);
            return;
        }

        if (_pendingSkill != null)
            return;

        if (_controller.StateMachine == null)
        {
            Debug.LogError("SkillController requires PlayerStateMachine.", this);
            return;
        }

        if (_controller.StateMachine.CurrentState == PlayerState.Dead ||
            _controller.StateMachine.CurrentState == PlayerState.Hit ||
            _controller.StateMachine.CurrentState == PlayerState.Attack)
            return;

        if (_nextUseTimes.TryGetValue(skill, out float nextUseTime) && Time.time < nextUseTime)
            return;

        if (skill.skillType != SkillType.Melee)
        {
            _nextUseTimes[skill] = Time.time + skill.Cooldown;
            skill.Execute(_controller);
            return;
        }

        if (_controller.Animation == null)
        {
            Debug.LogError("Melee skills require PlayerAnimation.", this);
            return;
        }

        _pendingSkill = skill;
        _pendingSkillExecuted = false;
        _pendingSkillStartTime = Time.time;
        _controller.StateMachine.ChangeState(PlayerState.Attack);

        if (!_controller.Animation.PlayAttack())
        {
            _pendingSkill = null;
            _controller.StateMachine.ChangeState(PlayerState.Idle);
            return;
        }

        _nextUseTimes[skill] = Time.time + skill.Cooldown;
    }

    private void UpdatePendingSkillFallback()
    {
        if (_pendingSkill == null)
            return;

        float elapsedTime = Time.time - _pendingSkillStartTime;

        if (!_pendingSkillExecuted && elapsedTime >= _impactFallbackTime)
            ExecutePendingSkill();

        float finishTime = Mathf.Max(_impactFallbackTime, _finishFallbackTime);
        if (elapsedTime >= finishTime)
            FinishCurrentSkill();
    }

    // Called by an Animation Event on the skill's impact/release frame.
    public void ExecutePendingSkill()
    {
        if (_pendingSkill == null || _pendingSkillExecuted)
            return;

        _pendingSkillExecuted = true;
        _pendingSkill.Execute(_controller);
    }

    // Called by an Animation Event at the end of the skill animation.
    public void FinishCurrentSkill()
    {
        if (_pendingSkill == null)
            return;

        _pendingSkill = null;
        _pendingSkillExecuted = false;

        if (_controller != null &&
            _controller.StateMachine != null &&
            _controller.StateMachine.CurrentState == PlayerState.Attack)
        {
            _controller.StateMachine.ChangeState(PlayerState.Idle);
        }
    }
}
