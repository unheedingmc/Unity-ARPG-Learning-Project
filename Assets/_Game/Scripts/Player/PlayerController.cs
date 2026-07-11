using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(PlayerInput), typeof(PlayerMovement), typeof(PlayerCombat))]
[RequireComponent(typeof(PlayerAnimation), typeof(PlayerStateMachine), typeof(SkillController))]
public class PlayerController : MonoBehaviour
{
    [FormerlySerializedAs("data")]
    [SerializeField] private PlayerData _data;
    [FormerlySerializedAs("firePoint")]
    [SerializeField] private Transform _firePoint;

    public PlayerData Data => _data;
    public Transform FirePoint => _firePoint;
    public PlayerInput Input { get; private set; }
    public PlayerMovement Movement { get; private set; }
    public PlayerCombat Combat { get; private set; }
    public PlayerAnimation Animation { get; private set; }
    public PlayerStateMachine StateMachine { get; private set; }

    private void Awake()
    {
        Input = GetComponent<PlayerInput>();
        Movement = GetComponent<PlayerMovement>();
        Combat = GetComponent<PlayerCombat>();
        Animation = GetComponent<PlayerAnimation>();
        StateMachine = GetComponent<PlayerStateMachine>();

        if (_data == null)
            Debug.LogError("PlayerController has no PlayerData assigned.", this);

        if (Input == null || Movement == null || Combat == null ||
            Animation == null || StateMachine == null)
        {
            Debug.LogError("PlayerController is missing one or more required player components.", this);
            enabled = false;
        }
    }
}
