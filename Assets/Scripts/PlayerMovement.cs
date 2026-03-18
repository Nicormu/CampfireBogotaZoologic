using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Speed Settings
    public float minspeed = 5.0f;
    public float maxspeed = 10.0f;
    private float currentSpeed;

    // Jump Settings
    public float jumpForce = 10.0f;
    public Transform groundCheck;
    public float checkRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isGrounded;

    // These allow the Animation script to see what's happening
    public float MoveX { get; private set; }
    public bool IsSprinting { get; private set; }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        MoveX = Input.GetAxisRaw("Horizontal");
        IsSprinting = Input.GetKey(KeyCode.LeftShift) && MoveX != 0;

        currentSpeed = IsSprinting ? maxspeed : minspeed;
        rb.linearVelocity = new Vector2(MoveX * currentSpeed, rb.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
}