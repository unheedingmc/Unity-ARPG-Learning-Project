using UnityEngine;

[CreateAssetMenu(
    fileName = "EnemyData",
    menuName = "Game Data/Character/Enemy Data")]
public class EnemyData : CharacterData
{
    [Header("AI属性")]
    public float detectRange = 5f;
    public float attackCooldown = 1.5f;
}