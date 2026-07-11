using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimation : MonoBehaviour
{
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        if (_animator == null)
        {
            Debug.LogError("PlayerAnimation requires an Animator.", this);
            enabled = false;
        }
    }

    public bool PlayAttack()
    {
        if (_animator == null)
        {
            Debug.LogError("Cannot play attack because Animator is missing.", this);
            return false;
        }

        _animator.SetTrigger(AttackHash);
        return true;
    }
}
