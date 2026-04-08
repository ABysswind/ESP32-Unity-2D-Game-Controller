using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/Fall", fileName = "PlayerState_Fall")]

public class PlayerState_Fall : PlayerState
{
    public override void Enter()
    {
        animator.Play("player_fall");
    }

    public override void LogicUpdate()
    {
        if(playerController.IsGrounded) stateMachine.SwitchState(typeof(PlayerState_Idle));
        if (PlayerInput.instance.IsJumpKeyDown)
        {
            playerController.SetJumpInputBufferTime();
        }
    }
    public override void PhysicUpdate()
    {
        playerController.Move();
    }
}
