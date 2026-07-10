using UnityEngine;

[CreateAssetMenu(
    fileName = "PlayerData",
    menuName = "Game Data/Character/Player Data")]
public class PlayerData : CharacterData
{
    [Header("玩家专属属性")]
    public float attackCooldown = 0.5f;

    public float rollSpeed = 8f;
}