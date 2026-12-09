using UnityEngine;

public abstract class FlyingEnemyState
{
    #region Protected References
    protected FlyingEnemyController _enemyController;
    protected FlyingEnemyStateMachine _stateMachine;
    protected string _animationName;
    #endregion

    public FlyingEnemyState(FlyingEnemyController enemyController, FlyingEnemyStateMachine stateMachine, string animationName)
    {
        _enemyController = enemyController;
        _stateMachine = stateMachine;
        _animationName = animationName;
    }

    #region State Lifecycle
    public virtual void OnEnter()
    {
        if (!string.IsNullOrEmpty(_animationName))
        {
            _enemyController.PlayAnimation(_animationName);
        }
    }

    public virtual void OnExit()
    {
    }
    #endregion

    #region State Updates
    public virtual void Update()
    {
    }

    public virtual void FixedUpdate()
    {
    }
    #endregion

    protected void TransitionToPassiveState()
    {
        _stateMachine.ChangeState(_enemyController.IdleState);
    }
}
