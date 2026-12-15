using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float jumpForce = 11f;

    [Header("Chão")]
    public Transform groundCheck;
    public float groundRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Game feel")]
    public float coyoteTime = 0.1f;
    public float jumpBuffer = 0.1f;

    Rigidbody2D rb;
    Animator anim;
    float moveX;
    bool isGrounded;
    float coyoteCounter, bufferCounter;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        moveX = Input.GetAxisRaw("Horizontal");
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

        coyoteCounter = isGrounded ? coyoteTime : coyoteCounter - Time.deltaTime;
        bufferCounter = Input.GetButtonDown("Jump") ? jumpBuffer : bufferCounter - Time.deltaTime;

        if (bufferCounter > 0 && coyoteCounter > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            bufferCounter = 0;
            coyoteCounter = 0;
            // AudioManager.Instance?.Play("jump");  // ativar depois de criar o AudioManager
            if (anim) anim.SetTrigger("Jump");
        }

        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);

        if (moveX != 0) transform.localScale = new Vector3(Mathf.Sign(moveX), 1, 1);

        if (anim)
        {
            anim.SetFloat("Speed", Mathf.Abs(moveX));
            anim.SetBool("Grounded", isGrounded);
        }
    }

    void FixedUpdate()
    {
        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
        rb.linearVelocity = new Vector2(moveX * speed, rb.linearVelocity.y);
    }
}