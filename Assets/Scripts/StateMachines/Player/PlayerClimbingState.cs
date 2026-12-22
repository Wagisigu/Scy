using UnityEngine;

public class PlayerClimbingState : PlayerState
{
    public PlayerClimbingState(PlayerController playerController, PlayerInputHandler inputHandler, PlayerData playerData, PlayerStateMachine stateMachine, string animationName) : base(playerController, inputHandler, playerData, stateMachine, animationName)
    {
    }
}
