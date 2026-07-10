using UnityEngine;

public class CharacterData : ScriptableObject
{
    [Header("基础属性")]
    public int maxHealth = 100;
    public float moveSpeed = 5f;
    public int attack = 10;

    [Header("战斗属性")]
    public float attackRange = 2f;
}