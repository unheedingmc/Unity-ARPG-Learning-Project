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
        if (_inputActions == null)
        {
            Debug.LogError("PlayerInputActions was not initialized.", this);
            return;
        }

        _inputActions.Player.Move.performed += OnMovePerformed;
        _inputActions.Player.Move.canceled += OnMoveCanceled;
        _inputActions.Player.Attack.performed += OnAttackPerformed;
        _inputActions.Player.Skill1.performed += OnSkill1Performed;
        _inputActions.Player.Skill2.performed += OnSkill2Performed;
        _inputActions.Player.Skill3.performed += OnSkill3Performed;
        _inputActions.Enable();
    }

    private void OnDisable()
    {
        if (_inputActions == null)
            return;

        _inputActions.Disable();
        _inputActions.Player.Move.performed -= OnMovePerformed;
        _inputActions.Player.Move.canceled -= OnMoveCanceled;
        _inputActions.Player.Attack.performed -= OnAttackPerformed;
        _inputActions.Player.Skill1.performed -= OnSkill1Performed;
        _inputActions.Player.Skill2.performed -= OnSkill2Performed;
        _inputActions.Player.Skill3.performed -= OnSkill3Performed;
        ResetInput();
    }

    private void OnDestroy()
    {
        _inputActions?.Dispose();
    }

    private void LateUpdate()
    {
        AttackPressed = false;
        Skill1Pressed = false;
        Skill2Pressed = false;
        Skill3Pressed = false;
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        MoveInput = Vector2.zero;
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        AttackPressed = true;
    }

    private void OnSkill1Performed(InputAction.CallbackContext context)
    {
        Skill1Pressed = true;
    }

    private void OnSkill2Performed(InputAction.CallbackContext context)
    {
        Skill2Pressed = true;
    }

    private void OnSkill3Performed(InputAction.CallbackContext context)
    {
        Skill3Pressed = true;
    }

    private void ResetInput()
    {
        MoveInput = Vector2.zero;
        AttackPressed = false;
        Skill1Pressed = false;
        Skill2Pressed = false;
        Skill3Pressed = false;
    }
}
