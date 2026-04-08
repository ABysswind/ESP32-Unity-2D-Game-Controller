using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/Jump", fileName = "PlayerState_Jump")]
public class PlayerState_Jump : PlayerState
{
    public override void Enter()
    {
        animator.Play("player_jump");
        playerController.ExcuteJump();
        PlayerInput.instance.HasJumpInputBuffer = false;
    }

    public override void LogicUpdate()
    {
        if (!PlayerInput.instance.IsJumpKeyDown && playerController.velocityY >= 0) playerController.SetGravity(playerController.tempGravity);

        if (playerController.velocityY <= 0)
        {
            playerController.SetGravity(playerController.normalGravity);
            stateMachine.SwitchState(typeof(PlayerState_Fall));
        }
    }
    public override void PhysicUpdate()
    {
        playerController.Move();
    }
}
