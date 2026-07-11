using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(PlayerController))]
public class PlayerMovement : MonoBehaviour
{
    private PlayerController _controller;
    private Rigidbody _rigidbody;

    private void Awake()
    {
        _controller = GetComponent<PlayerController>();
        _rigidbody = GetComponent<Rigidbody>();

        if (_controller == null || _rigidbody == null)
        {
            Debug.LogError("PlayerMovement requires PlayerController and Rigidbody.", this);
            enabled = false;
        }
    }

    private void FixedUpdate()
    {
        if (_controller == null || _controller.Input == null || _controller.Data == null)
            return;

        PlayerState state = _controller.StateMachine != null
            ? _controller.StateMachine.CurrentState
            : PlayerState.Idle;

        if (state == PlayerState.Attack || state == PlayerState.Hit || state == PlayerState.Dead)
        {
            StopHorizontalMovement();
            return;
        }

        Vector2 input = _controller.Input.MoveInput;
        Vector3 moveDirection = new Vector3(input.x, 0f, input.y);
        Vector3 horizontalVelocity = moveDirection * _controller.Data.moveSpeed;

        _rigidbody.velocity = new Vector3(
            horizontalVelocity.x,
            _rigidbody.velocity.y,
            horizontalVelocity.z);
    }

    private void StopHorizontalMovement()
    {
        _rigidbody.velocity = new Vector3(0f, _rigidbody.velocity.y, 0f);
    }
}
