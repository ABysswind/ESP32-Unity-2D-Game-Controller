using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/StateMachine/PlayerState/CoyoteTime", fileName = "PlayerState_CoyoteTime")]

public class PlayerState_CoyoteTime : PlayerState
{
    public override void LogicUpdate()
    {
        if (PlayerInput.instance.IsJumpKeyDown)
        {
            stateMachine.SwitchState(typeof(PlayerState_Jump));
        }

        if (StateDuration > playerController.coyoteTime || !playerController.IsMove)
        {
            stateMachine.SwitchState(typeof(PlayerState_Fall));
        }
    }
}
