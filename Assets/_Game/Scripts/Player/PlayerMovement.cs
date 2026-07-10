using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    private PlayerController _controller;
    private Rigidbody _rb;

    private void Awake()
    {
        _controller = GetComponent<PlayerController>();
        _rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        Vector2 input = _controller.Input.MoveInput;

        Vector3 moveDir = new Vector3(input.x, 0, input.y);

        float speed = _controller.Data.moveSpeed;

        Vector3 velocity = moveDir.normalized * speed;

        _rb.velocity = new Vector3(
            velocity.x,
            _rb.velocity.y,
            velocity.z
        );
    }
}