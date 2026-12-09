using UnityEngine;

public class FlyingEnemyStateMachine
{
    private FlyingEnemyState _currentState;

    public FlyingEnemyState CurrentState => _currentState;

    public void Initialize(FlyingEnemyState startingState)
    {
        _currentState = startingState;
        _currentState.OnEnter();
    }

    public void ChangeState(FlyingEnemyState newState)
    {
        if (_currentState == newState) return;

        if (_currentState != null)
        {
            _currentState.OnExit();
        }

        _currentState = newState;
        _currentState.OnEnter();
    }

    public void Update()
    {
        _currentState?.Update();
    }

    public void FixedUpdate()
    {
        _currentState?.FixedUpdate();
    }
}
