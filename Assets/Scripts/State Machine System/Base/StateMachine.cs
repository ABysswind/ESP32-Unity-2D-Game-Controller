using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.VirtualTexturing;

public class StateMachine : MonoBehaviour  //状态机类脚本拥有所有状态，并且负责更新状态
{
    IState currentState;

    protected Dictionary<System.Type, IState> stateTable;

    private void Update()
    {
        currentState.LogicUpdate();
    }

    private void FixedUpdate()
    {
        currentState.PhysicUpdate();
    }

    protected void SwitchOn(IState newState)  //启动时更新状态
    {
        currentState = newState;
        currentState.Enter();
    }
    protected void SwitchOn(System.Type newStateType)  //启动时更新状态
    {
        currentState = stateTable[newStateType];
        currentState.Enter();
    }

    public void SwitchState(IState newState)  //用于切换状态
    {
        currentState.Exit();
        SwitchOn(newState);
    }
    public void SwitchState(System.Type newStateType)  //用于切换状态
    {
        SwitchState(stateTable[newStateType]);
    }
}
