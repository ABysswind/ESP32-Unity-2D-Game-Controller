using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/Walk", fileName = "PlayerState_Walk")]
public class PlayerState_Walk : PlayerState
{
    public override void Enter()
    {
        animator.Play("player_walk");
    }

    public override void LogicUpdate()
    {
        if (!playerController.IsMove) stateMachine.SwitchState(typeof(PlayerState_Idle));
        if (PlayerInput.instance.IsJumpKeyDown) stateMachine.SwitchState(typeof(PlayerState_Jump));
        if (!playerController.IsGrounded) stateMachine.SwitchState(typeof(PlayerState_CoyoteTime));

    }


    public override void PhysicUpdate()
    {
        playerController.Move();
    }
}
