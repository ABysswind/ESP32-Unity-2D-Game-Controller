using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XInput;

public class PlayerInput : MonoBehaviour
{
    PlayerInputControl inputActions;
    public static PlayerInput instance { get; private set; }

    public event EventHandler<WalkTrigger> OnWalkTrigger;

    public class WalkTrigger : EventArgs
    {
        public int direction;
        public bool IsMove;
    }
    
    //public bool isJump { get; private set; }
    public bool IsJumpKeyDown { get; private set; }
    public bool HasJumpInputBuffer { get; set; }

    private void Awake()
    {
        instance = this;
        inputActions = new PlayerInputControl();
    }

    private void OnEnable()
    {
        inputActions.GameInput.OnLeft.started += OnLeft_started;
        inputActions.GameInput.OnRight.started += OnRight_started;
        inputActions.GameInput.OnJump.started += OnJump_started;

        inputActions.GameInput.OnLeft.canceled += OnLeft_canceled;
        inputActions.GameInput.OnRight.canceled += OnRight_canceled;
        inputActions.GameInput.OnJump.canceled += OnJump_canceled;

        inputActions.GameInput.Enable();
    }

    private void OnDisable()
    {
        inputActions.GameInput.Disable();
    }

    public void EnableGamePlayInputs()
    {
        inputActions.GameInput.Enable();
    }
    public void DisableGamePlayInputs()
    {
        inputActions.GameInput.Disable();
    }



    private void OnJump_canceled(InputAction.CallbackContext obj)
    {
        IsJumpKeyDown = false;
        HasJumpInputBuffer = false;
    }

    private void OnJump_started(InputAction.CallbackContext obj)
    {
        IsJumpKeyDown = true;

    }

    private void OnRight_canceled(InputAction.CallbackContext obj)
    {
        OnWalkTrigger?.Invoke(this,new WalkTrigger { direction = 1, IsMove = false });
    }

    private void OnLeft_canceled(InputAction.CallbackContext obj)
    {
        OnWalkTrigger?.Invoke(this,new WalkTrigger { direction = -1, IsMove  = false});

    }

    private void OnRight_started(InputAction.CallbackContext obj)
    {
        OnWalkTrigger?.Invoke(this, new WalkTrigger { direction = 1, IsMove = true });

    }

    private void OnLeft_started(InputAction.CallbackContext obj)
    {
        OnWalkTrigger?.Invoke(this, new WalkTrigger { direction = -1, IsMove = true });

    }
}
