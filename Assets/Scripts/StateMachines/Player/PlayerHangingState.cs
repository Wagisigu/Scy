using UnityEngine;

public class PlayerHangingState : PlayerState
{
    public PlayerHangingState(PlayerController playerController, PlayerInputHandler inputHandler, PlayerData playerData, PlayerStateMachine stateMachine, string animationName) : base(playerController, inputHandler, playerData, stateMachine, animationName)
    {
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    public override void OnEnter()
    {
        base.OnEnter();
        _playerController.SetVelocity(Vector2.zero);
        if (!_playerController.AttachToCliff())
        {
            _stateMachine.ChangeState(_playerController.AirState);
        }
    }

    public override void OnExit()
    {
        base.OnExit();
    }

    public override void Update()
    {
        base.Update();

        if (_inputHandler.AttackInput)
        {
            _inputHandler.UseAttackInput();
            _stateMachine.ChangeState(_playerController.ClimbingState);
        }
    }
}
