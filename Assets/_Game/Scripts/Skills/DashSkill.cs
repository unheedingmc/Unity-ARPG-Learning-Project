using UnityEngine;

[CreateAssetMenu(menuName = "Game/Skills/Dash")]
public class DashSkill : Skill
{
    public float dashDistance = 5f;

    public override void Execute(PlayerController controller)
    {
        Rigidbody rb = controller.GetComponent<Rigidbody>();

        // 🎯 优先使用输入方向
        Vector2 input = controller.Input.MoveInput;

        Vector3 dashDir;

        if (input.sqrMagnitude > 0.01f)
        {
            dashDir = new Vector3(input.x, 0, input.y).normalized;
        }
        else
        {
            dashDir = controller.transform.forward;
        }

        Vector3 targetPos = controller.transform.position + dashDir * dashDistance;

        rb.MovePosition(targetPos);
    }
}