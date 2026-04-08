using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStateMachine : StateMachine
{
    Animator animator;


    private PlayerController playerController;
    [SerializeField] private PlayerState[] states;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        playerController = GetComponent<PlayerController>();
        stateTable = new Dictionary<System.Type, IState>(states.Length);
        //对玩家的每个状态进行初始化
        foreach (PlayerState state in states)
        {
            state.Initialize(animator, this,playerController);
            stateTable.Add(state.GetType(), state);
        }

    }

    private void Start()
    {
        SwitchOn(typeof(PlayerState_Idle));
    }
}
