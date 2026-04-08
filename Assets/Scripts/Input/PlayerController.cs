using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.Windows;

public class PlayerController : MonoBehaviour
{

    //public PlayerInputControl inputController;
    private Rigidbody2D rb;
    [SerializeField]private SpriteRenderer spriteRenderer;
    private PlayerInput input;

    [Header("移动速度设置")]
    [SerializeField] private float speed = 5;

    [Header("跳跃高度设置")]
    [SerializeField] private float jumpForce = 8f;
    public float normalGravity => 3f;
    public float tempGravity => 5f;

    //[Header("手感优化：土狼时间/跳跃缓冲")]
    public float coyoteTime => 0.15f;
    public float coyoteTimeCounter;
    [SerializeField] private float jumpBufferTime = 0.15f;
    public float jumpBufferTimeCounter;
    public float velocityY => rb.velocity.y;
    WaitForSeconds waitJumpInputBufferTime;


    [Header("地面检测设置")]
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.5f, 0.1f);
    [SerializeField] private LayerMask groundMask;
    public bool IsGrounded { get; private set; }

    private Collider2D[] groundResults = new Collider2D[1];  //OverlapBoxNonAlloc实现0GC，所以需要用数组
    private int groundResultsCount;


    [Header("方向显示")]
    [SerializeField] private bool IsLeftPressed;
    [SerializeField] private bool IsRightPressed;
    private int moveDir;
    public bool IsMove { get; private set; }
    public bool IsFalling => rb.velocity.y < 0f && !IsGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInput>();

        waitJumpInputBufferTime = new WaitForSeconds(jumpBufferTime);
    }

    private void OnWalkTrigger(object sender, PlayerInput.WalkTrigger e)
    {
        moveDirection(e.direction, e.IsMove);
    }

    private void Start()
    {
        PlayerInput.instance.OnWalkTrigger += OnWalkTrigger;
    }
    private void OnEnable()
    {
    }

    private void OnDisable()
    {
        PlayerInput.instance.DisableGamePlayInputs();
    }

    private void Update()
    {

    }

    private void FixedUpdate()
    {
        groundResultsCount = Physics2D.OverlapBoxNonAlloc(groundCheckPoint.position, groundCheckSize, 0f, groundResults, groundMask);  //NonAlloc本质上就是把得到的数据存在数组中而不去new，来实现0GC
        IsGrounded = groundResultsCount > 0;
    }

    private void OnDrawGizmos()
    {
        if(groundCheckPoint != null)
        {
            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Gizmos.DrawWireCube(groundCheckPoint.position,groundCheckSize);
        }
    }

    public void moveDirection(int direction, bool isPressed)
    {
        if(direction == -1) IsLeftPressed = isPressed;
        if(direction == 1) IsRightPressed = isPressed;

        if (isPressed) //按下
        {
            moveDir = direction;
            if (direction == -1) spriteRenderer.flipX = true;
            else spriteRenderer.flipX = false;
        }
        else //松开
        {
            if(direction == -1)
            {
                moveDir = IsRightPressed ? 1 : 0;
                
                spriteRenderer.flipX = !IsRightPressed; 
            }
            else if (direction == 1)
            {
                moveDir = IsLeftPressed ? -1 : 0;
                spriteRenderer.flipX = IsLeftPressed;
            }
        }
        IsMove = IsLeftPressed || IsRightPressed;
    }

    public void Move()
    {
        rb.velocity = new Vector2(moveDir * speed, rb.velocity.y);
    }

    public void ExcuteJump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        jumpBufferTimeCounter = 0;
        coyoteTimeCounter = 0;

    }
    public void SetGravity(float value) => rb.gravityScale = value;

    public void SetJumpInputBufferTime()
    {
        StopCoroutine(nameof(JumpInputBufferCoroutine));
        StartCoroutine(nameof(JumpInputBufferCoroutine));
    }

    IEnumerator JumpInputBufferCoroutine()
    {
        PlayerInput.instance.HasJumpInputBuffer = true;
        yield return waitJumpInputBufferTime;
        PlayerInput.instance.HasJumpInputBuffer = false;
    }

    public void HighFriction()
    {
        rb.velocity = new Vector2(0, rb.velocity.y);
    }
}
