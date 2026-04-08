using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PlayerState : ScriptableObject,IState
{
    public Menu menu;


    protected Animator animator;

    protected PlayerStateMachine stateMachine;
    protected PlayerController playerController;

    protected float stateStartTime;
    protected float StateDuration => (Time.time - stateStartTime) * animator.speed;  //状态持续时间。表达式体，调用时每帧都会计算
    protected bool IsAnimationFinished => StateDuration >= animator.GetCurrentAnimatorStateInfo(0).length;
    protected float currentSpeed;

    public void Initialize(Animator animator,PlayerStateMachine playerStateMachine,PlayerController playerController)  //把动画组件和状态机传给每个状态，让状态能调控
    {
        this.animator = animator;
        this.stateMachine = playerStateMachine;
        this.playerController = playerController;
    }


    public virtual void Enter()
    {
        stateStartTime = Time.time;
    }

    public virtual void Exit()
    {
    }

    public virtual void LogicUpdate()
    {
    }

    public virtual void PhysicUpdate()
    {
    }
}
