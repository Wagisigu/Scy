using UnityEngine;

public class FlyingEnemyEngageState : FlyingEnemyState
{
    public FlyingEnemyEngageState(FlyingEnemyController enemyController, FlyingEnemyStateMachine stateMachine, string animationName)
        : base(enemyController, stateMachine, animationName)
    {
    }

    public override void Update()
    {
        PlayerController player = _enemyController.PlayerTarget;
        if (player == null || !_enemyController.IsPlayerInRange())
        {
            _enemyController.SetVelocity(Vector2.zero);
            _stateMachine.ChangeState(_enemyController.PatrolState);
            return;
        }

        Vector2 toPlayer = player.transform.position - _enemyController.transform.position;
        if (toPlayer.magnitude > _enemyController.AttackRange)
        {
            Vector2 velocity = toPlayer.normalized * _enemyController.ChaseSpeed;
            _enemyController.SetVelocity(velocity);
        }
        else
        {
            _enemyController.SetVelocity(Vector2.zero);
            _stateMachine.ChangeState(_enemyController.AttackState);
            return;
        }
    }

    #region Attack Callbacks
    public void AttackFinished()
    {
        TransitionToPassiveState();
    }
    #endregion
}
