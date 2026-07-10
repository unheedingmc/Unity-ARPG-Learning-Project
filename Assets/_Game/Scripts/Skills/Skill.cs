using UnityEngine;

public enum SkillType
{
    Melee,
    Projectile,
    Dash
}

public abstract class Skill : ScriptableObject
{
    public string skillName;
    public SkillType skillType;

    public float cooldown = 1f;
    public int damage = 10;
    public float range = 2f;
    public abstract void Execute(PlayerController controller);
}