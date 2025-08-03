using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement2D : MonoBehaviour
{

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float dashPower = 10f;
    public float attackSpeed = 1.0f;
    private float attackCooldown = 0f;
    private float dashCD = 1f;
 
    private bool canDash = false;
    private bool canAttack = true;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayerMask;

    [Header("Input System")]
    public InputActionAsset inputActionsAsset;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction dashAction;
    private InputAction attackAction;
    private Rigidbody2D rb;

    public GameObject hitBox;

    private Vector2 moveInput;
    private bool jumpInput;
    private SpriteRenderer characterSprite;
    [SerializeField]private bool isGrounded;
    [SerializeField]private bool facingRight = true;

    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        characterSprite = GetComponent<SpriteRenderer>();
        var playerMap = inputActionsAsset.FindActionMap("Player");
        moveAction = playerMap.FindAction("Move");
        jumpAction = playerMap.FindAction("Jump");
        dashAction = playerMap.FindAction("Sprint");
        attackAction = playerMap.FindAction("Attack");
    }

    void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        dashAction.Enable();
        attackAction.Enable();

        moveAction.performed += OnMove;
        moveAction.canceled += OnMove;

        attackAction.performed += OnAttack;
        jumpAction.performed += OnJump;
        dashAction.performed += OnDash;
    }

    void OnDisable()
    {
        moveAction.performed -= OnMove;
        moveAction.canceled -= OnMove;

        jumpAction.performed -= OnJump;
        dashAction.performed -= OnDash;
        attackAction.performed -= OnAttack;
        dashAction.Disable();
        moveAction.Disable();
        jumpAction.Disable();
        attackAction.Disable();
    }

    void Update()
    {
        CheckGrounded();
        HandleMovement();
        HandleJump();
        HandleFlip();
        HandleDash();
        HandleAttackRotation();
        attackCoolDown();
    }

    void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Attack");
            HandleAttack();
        }
    }

    void OnDash(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Dash!");
             canDash = true;
        }
    }

    void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Jump");
            jumpInput = true;
        }
    }

    void HandleAttackRotation()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mousePosition.z = 0f;

        Vector2 direction = mousePosition - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        hitBox.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    void HandleAttack()
    {     
        if (canAttack)
        {
            Debug.Log("Attacking");
            hitBox.SetActive(true);
            canAttack = false;
            Invoke(nameof(DisableHitBox), 0.5f);
            attackCooldown = attackSpeed;
        }       
    }
    void DisableHitBox()
    {
        hitBox.SetActive(false);
    }
    private void attackCoolDown()
    {
        if (!canAttack)
        {
            attackCooldown -= Time.deltaTime;
            if (attackCooldown <= 0f)
            {
                AttackReset();
            }
        }
    }

    private void AttackReset()
    {
        Debug.Log("Can Attack Now!");
        canAttack = true;
    }

    void HandleDash()
    {
        if (canDash)
        {
            rb.AddForce(new Vector2(moveInput.x * dashPower, 0f), ForceMode2D.Impulse);
        }
        canDash = false;
    }

    void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayerMask);   
    }

    void HandleMovement()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }

    void HandleJump()
    {
        if (jumpInput && isGrounded)
        {
            Debug.Log("Jump!!");
            rb.AddForceY(jumpForce, ForceMode2D.Impulse);
        }
        jumpInput = false;
    }

    void HandleFlip()
    {
        if (moveInput.x > 0 && !facingRight)
        {
            Flip();
        }
        else if (moveInput.x < 0 && facingRight)
        {
            Flip();
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        characterSprite.flipX = facingRight;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
