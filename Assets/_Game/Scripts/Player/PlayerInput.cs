using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    private PlayerInputActions _inputActions;

    public Vector2 MoveInput { get; private set; }

    public bool AttackPressed { get; private set; }

    public bool Skill1Pressed { get; private set; }
    public bool Skill2Pressed { get; private set; }
    public bool Skill3Pressed { get; private set; }

    private void Awake()
    {
        _inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        _inputActions.Enable();

        _inputActions.Player.Move.performed += ctx => MoveInput = ctx.ReadValue<Vector2>();
        _inputActions.Player.Move.canceled += ctx => MoveInput = Vector2.zero;

        _inputActions.Player.Attack.performed += _ => AttackPressed = true;

        _inputActions.Player.Skill1.performed += _ => Skill1Pressed = true;
        _inputActions.Player.Skill2.performed += _ => Skill2Pressed = true;
        _inputActions.Player.Skill3.performed += _ => Skill3Pressed = true;
    }

    private void LateUpdate()
    {
        AttackPressed = false;
        Skill1Pressed = false;
        Skill2Pressed = false;
        Skill3Pressed = false;
    }

    private void OnDisable()
    {
        _inputActions.Disable();
    }
}