using UnityEngine;

[CreateAssetMenu(menuName = "Game/Skills/Fireball")]
public class FireballSkill : Skill
{
    public GameObject projectilePrefab;
    public float speed = 10f;

    public override void Execute(PlayerController controller)
    {
        if (projectilePrefab == null)
        {
            Debug.LogError("ProjectilePrefab没绑定！");
            return;
        }

        Transform firePoint = controller.firePoint;

        Debug.Log("🔥 Spawn Fireball at: " + firePoint.position);

        if (firePoint == null)
        {
            Debug.LogError("FirePoint没绑定！");
            return;
        }

        GameObject obj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        FireballProjectile proj = obj.GetComponent<FireballProjectile>();

        Vector2 input = controller.Input.MoveInput;

        Vector3 dir;

        if (input.sqrMagnitude > 0.01f)
            dir = new Vector3(input.x, 0, input.y).normalized;
        else
            dir = controller.transform.forward;

        Debug.Log("Fireball Dir = " + dir);

        proj.Init(dir);
    }
}