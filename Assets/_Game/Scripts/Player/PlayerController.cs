using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerData data;

    public PlayerData Data => data;

    public PlayerInput Input { get; private set; }
    public PlayerMovement Movement { get; private set; }
    public PlayerCombat Combat { get; private set; }
    public PlayerAnimation Animation { get; private set; }
    public PlayerStateMachine StateMachine { get; private set; }
    public Transform firePoint;

    private void Awake()
    {
        Input = GetComponent<PlayerInput>();
        Movement = GetComponent<PlayerMovement>();
        Combat = GetComponent<PlayerCombat>();
        Animation = GetComponent<PlayerAnimation>();
        StateMachine = GetComponent<PlayerStateMachine>();
    }
}