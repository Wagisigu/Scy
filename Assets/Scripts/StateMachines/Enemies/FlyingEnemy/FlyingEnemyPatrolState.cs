using UnityEngine;

public class FlyingEnemyPatrolState : FlyingEnemyState
{
    public FlyingEnemyPatrolState(FlyingEnemyController enemyController, FlyingEnemyStateMachine stateMachine, string animationName)
        : base(enemyController, stateMachine, animationName)
    {
    }

    public override void Update()
    {
        if (_enemyController.IsPlayerInRange())
        {
            _stateMachine.ChangeState(_enemyController.EngageState);
            return;
        }

        float leftLimit = _enemyController.PatrolOrigin.x - _enemyController.PatrolRadius;
        float rightLimit = _enemyController.PatrolOrigin.x + _enemyController.PatrolRadius;

        if (_enemyController.transform.position.x <= leftLimit)
        {
            _enemyController.PatrolDirection = 1;
        }
        else if (_enemyController.transform.position.x >= rightLimit)
        {
            _enemyController.PatrolDirection = -1;
        }

        _enemyController.SetVelocityX(_enemyController.PatrolDirection * _enemyController.PatrolSpeed);
    }

    public override void FixedUpdate()
    {
        float targetY = _enemyController.PatrolOrigin.y;
        float yVelocity = Mathf.MoveTowards(_enemyController.CurrentVelocityY, targetY - _enemyController.transform.position.y, 0.2f);
        _enemyController.SetVelocityY(yVelocity);
    }
}
