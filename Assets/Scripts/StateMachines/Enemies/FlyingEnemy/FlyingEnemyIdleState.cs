using UnityEngine;

public class FlyingEnemyIdleState : FlyingEnemyState
{
    private readonly float _idleDuration = 0.5f;
    private float _idleStartTime;

    public FlyingEnemyIdleState(FlyingEnemyController enemyController, FlyingEnemyStateMachine stateMachine, string animationName)
        : base(enemyController, stateMachine, animationName)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
        _idleStartTime = Time.time;
        _enemyController.SetVelocity(Vector2.zero);
    }

    public override void Update()
    {
        if (_enemyController.IsPlayerInRange())
        {
            _stateMachine.ChangeState(_enemyController.EngageState);
        }
        else if (Time.time - _idleStartTime >= _idleDuration)
        {
            _stateMachine.ChangeState(_enemyController.PatrolState);
        }
    }
}
