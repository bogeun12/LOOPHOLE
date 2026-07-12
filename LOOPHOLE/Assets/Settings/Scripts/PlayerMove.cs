using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public float moveSpeed = 5f;
    public float jumpForce = 7f; 
    public float climbSpeed = 3f;
    public float maxClimbTime = 1.5f;

    private float climbTimer;
    private float defaultGravity;

    private Rigidbody2D rb;
    private Animator anim;

    private bool isGrounded;
    private bool isTouchingWall;
    private bool isGrabbingWall;
    private bool facingRight = true;
    private bool isShiftPressed;

    private float moveX;
    private float moveY;

    [Header("바닥 감지 설정")]
    public Transform groundCheck;
    public float checkRadius = 0.2f;
    public LayerMask groundLayer;
    public LayerMask wallLayer;

    
    [Header("효과음 세팅")]
    public AudioSource audioSource;
    public AudioClip jumpSFX;
    public AudioClip wallSlideSFX;
    private float slideSoundTimer = 0f; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        defaultGravity = rb.gravityScale;
        climbTimer = maxClimbTime;
    }

    void Update()
    {
    
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer | wallLayer);
        anim.SetBool("isGrounded", isGrounded);

        isShiftPressed = Keyboard.current.shiftKey.isPressed;

        if (isGrounded == true || isTouchingWall == false) climbTimer = maxClimbTime;

    
        if (isTouchingWall == true && isGrounded == false && isShiftPressed == true)
        {
            isGrabbingWall = true;
            if (moveY > 0 && climbTimer > 0) climbTimer -= Time.deltaTime;
        }
        else
        {
            isGrabbingWall = false;
        }

    
        bool movingUp = moveY > 0 && climbTimer > 0;
        bool movingDown = moveY < 0;
        bool isMovingNow = isGrabbingWall && (movingUp || movingDown);

        anim.SetBool("isClimb", isGrabbingWall);
        anim.SetBool("isMoving", isMovingNow);
        anim.SetBool("isJump", !isGrounded && !isGrabbingWall);
        anim.SetBool("isRun", Mathf.Abs(moveX) > 0 && isGrounded);

        
        if (isGrabbingWall == false)
        {
            if (moveX > 0 && facingRight == false) Flip();
            if (moveX < 0 && facingRight == true) Flip();
        }
    }

    void FixedUpdate()
    {
        if (isGrabbingWall == true)
        {
            rb.gravityScale = 0f;
            if (moveY > 0 && climbTimer > 0) rb.linearVelocity = new Vector2(0, climbSpeed);
            else if (moveY < 0)
            {
                rb.linearVelocity = new Vector2(0, -climbSpeed);

                
                slideSoundTimer -= Time.deltaTime;
                if (slideSoundTimer <= 0f)
                {
                    audioSource.PlayOneShot(wallSlideSFX); 
                    slideSoundTimer = 0.3f; 
                }
            }
            else rb.linearVelocity = new Vector2(0, 0);
        }
        else
        {
            rb.gravityScale = defaultGravity;
            rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x = scale.x * -1;
        transform.localScale = scale;
    }

    void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        moveX = input.x;
        moveY = input.y;
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed == true)
        {
            if (isGrounded == true)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                audioSource.PlayOneShot(jumpSFX);
            }
            else if (isGrabbingWall == true)
            {
                float jumpDir = (facingRight == true) ? -1f : 1f;
                rb.linearVelocity = new Vector2(5f * jumpDir, 7f);
                Flip();
                audioSource.PlayOneShot(jumpSFX); 
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
      
        if (collision.gameObject.CompareTag("Wall"))
        {
            isTouchingWall = true;
        }

    
        if (collision.gameObject.CompareTag("DeadZone"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, 7f); 
                    audioSource.PlayOneShot(jumpSFX);
                    break;
                }
            }
        }
    }

  
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            isTouchingWall = false;
        }
    }
}