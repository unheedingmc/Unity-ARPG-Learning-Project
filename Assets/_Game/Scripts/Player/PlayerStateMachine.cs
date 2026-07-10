using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    public PlayerState CurrentState { get; private set; }

    private float _stateTimer;

    public void ChangeState(PlayerState state)
    {
        CurrentState = state;

        if (state == PlayerState.Attack)
        {
            _stateTimer = 0.8f; // 攻击持续时间（临时）
        }
    }

    private void Update()
    {
        if (CurrentState == PlayerState.Attack)
        {
            _stateTimer -= Time.deltaTime;

            if (_stateTimer <= 0)
            {
                ChangeState(PlayerState.Idle);
            }
        }
    }
}