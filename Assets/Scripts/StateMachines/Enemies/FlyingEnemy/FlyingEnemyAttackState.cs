using UnityEngine;

public class FlyingEnemyAttackState : FlyingEnemyState
{
    public FlyingEnemyAttackState(FlyingEnemyController enemyController, FlyingEnemyStateMachine stateMachine, string animationName) : base(enemyController, stateMachine, animationName)
    {
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    public override void OnEnter()
    {
        base.OnEnter();
    }

    public override void OnExit()
    {
        base.OnExit();
    }

    public override void Update()
    {
        base.Update();
    }
}
