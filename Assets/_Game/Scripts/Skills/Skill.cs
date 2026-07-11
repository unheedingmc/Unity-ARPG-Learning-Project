using UnityEngine;
using UnityEngine.Serialization;

public enum SkillType
{
    Melee,
    Projectile,
    Dash
}

public abstract class Skill : ScriptableObject
{
    [FormerlySerializedAs("skillName")]
    [SerializeField] private string _skillName;
    [FormerlySerializedAs("cooldown")]
    [SerializeField, Min(0f)] private float _cooldown = 1f;
    [FormerlySerializedAs("damage")]
    [SerializeField, Min(0)] private int _damage = 10;

    public SkillType skillType;

    public string SkillName => _skillName;
    public float Cooldown => _cooldown;
    public int Damage => _damage;

    public abstract void Execute(PlayerController controller);
}
