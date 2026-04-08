using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/Idle",fileName = "PlayerState_Idle")]
public class PlayerState_Idle : PlayerState
{
    public override void Enter()
    {
        animator.Play("player_Idle");
        //currentSpeed = playerController.speed;
        playerController.HighFriction();
    }

    public override void LogicUpdate()
    {
        if (PlayerInput.instance.IsJumpKeyDown || PlayerInput.instance.HasJumpInputBuffer) stateMachine.SwitchState(typeof(PlayerState_Jump));
        if (playerController.IsMove) stateMachine.SwitchState(typeof(PlayerState_Walk));
        
    }

    public override void PhysicUpdate()
    {
        //base.PhysicUpdate();
    }

}
