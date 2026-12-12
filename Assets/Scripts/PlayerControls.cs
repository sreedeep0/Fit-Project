using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
{
    public float speed = 5f;

    [Header("Facing Direction")]
    public bool defaultFacingLeft = false;

    [Header("Jump")]
    public float jumpForce = 10f;

    [Header("Punch")]
    public float punchTime = 0.2f;

    [Header("Kick")]
    public float kickTime = 0.2f;

    [Header("Block")]
    public bool isBlockPressed = false;

    private PlayerTransition playerTransition;
    public float horizontal;

    private Rigidbody2D rb;

    [Header("Debug Info")]
    [SerializeField] private bool isGrounded;
    [SerializeField] private bool jumpPressed;

    // Find the components on this player.
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerTransition = GetComponent<PlayerTransition>();
    }

    // Run movement and jumping during the physics update.
    void FixedUpdate()
    {
        Movement();

        if (jumpPressed)
        {
            Jump();

            jumpPressed = false;
        }
    }

    // Read left and right input and face the direction of movement.
    public void Move(InputAction.CallbackContext context)
    {
        horizontal = context.ReadValue<Vector2>().x;

        if (horizontal == 0)
            return;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x);

        if (horizontal < 0)
            scale.x = -scale.x;

        if (defaultFacingLeft)
            scale.x = -scale.x;

        transform.localScale = scale;
    }

    private bool IsBlocking()
    {
        return isBlockPressed || playerTransition.IsBlocking;
    }

    public void Movement()
    {
        // When block is on, the player cannot move
        if (IsBlocking())
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);
    }

    public void Punch(InputAction.CallbackContext context)
    {
        if (context.started && !IsBlocking())
            playerTransition.OnPunchPressed();

        if (context.canceled)
            playerTransition.OnPunchReleased();
    }

    public void Kick(InputAction.CallbackContext context)
    {
        if (context.started && !IsBlocking())
            playerTransition.OnKickPressed();

        if (context.canceled)
            playerTransition.OnKickReleased();
    }

    public void Block(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isBlockPressed = true;
            playerTransition.OnBlockPressed();
        }
        else if (context.canceled)
        {
            isBlockPressed = false;
            playerTransition.OnBlockReleased();
        }
    }

    // Remember the jump input so it can be used in FixedUpdate.
    public void Jump(InputAction.CallbackContext context)
    {
        if (context.started && isGrounded && !IsBlocking())
            jumpPressed = true;
    }

    public void Jump()
    {
        rb.linearVelocity = new Vector2(horizontal * speed, jumpForce);

        isGrounded = false;
        groundTriggerCount = 0;
    }

    // Count ground objects touching the player.
    private int groundTriggerCount = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            groundTriggerCount++;

            isGrounded = true;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Ground") &&
            rb.linearVelocity.y <= 0.1f)
        {
            isGrounded = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            groundTriggerCount = Mathf.Max(0, groundTriggerCount - 1);

            if (groundTriggerCount == 0)
            {
                isGrounded = false;
            }
        }
    }
}