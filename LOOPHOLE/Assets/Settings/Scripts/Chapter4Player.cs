using UnityEngine;
using UnityEngine.InputSystem;

public class Chapter4Player : MonoBehaviour
{
    [Header("캣점프 설정")]
    public float horizontalSpeed = 8f;
    public float jumpForce = 15f;
    public float doubleJumpForce = 22f;
    public float wallStayTime = 2f;

    [Header("아이템 설정")]
    public float speedMultiplier = 2f;

    [Header("벽 미끄러짐(가속) 설정")]
    public float initialSlideSpeed = 1f;
    public float maxSlideSpeed = 12f;
    public float slideAcceleration = 6f;

    [Header("시각 효과 (Visual Effects)")]
    public Color shieldColor = new Color(0f, 1f, 1f, 1f);
   

    
    [Header("효과음 세팅")]
    public AudioSource audioSource;
    public AudioClip jumpSFX;
    public AudioClip itemPickupSFX;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Color originalColor = Color.white; 

    private bool isTouchingWall = false;
    private bool isGrounded = false;
    private float currentWallTimer;
    private float currentSlideSpeed;

    private int direction = 1;
    private bool facingRight = true;
    private bool hasStarted = false;
    private Vector2 lastPos;

    private bool canDoubleJump = false;
    private float originalSpeed;
    private float shieldTimer = 0f;
    private float speedTimer = 0f;

    private int playerLayer;
    private int trapLayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        lastPos = transform.position;
        originalSpeed = horizontalSpeed;

        playerLayer = LayerMask.NameToLayer("Player");
        trapLayer = LayerMask.NameToLayer("Trap");
    }

    void Update()
    {
        
        if (Vector2.Distance(transform.position, lastPos) > 2f)
        {
            rb.linearVelocity = Vector2.zero;
            isTouchingWall = false;
            hasStarted = false;
            direction = 1;
            if (!facingRight) Flip();

            ResetItemEffects();

            anim.SetBool("isClimb", false);
            anim.SetBool("isJump", false);
            anim.SetBool("isRun", false);
            anim.SetBool("isMoving", false);
        }

        lastPos = transform.position;
        HandleItemTimers();

        if (isGrounded || !hasStarted)
        {
            anim.SetBool("isClimb", false);
            anim.SetBool("isJump", false);
            anim.SetBool("isRun", false);
            anim.SetBool("isMoving", false);
        }
        else
        {
            anim.SetBool("isClimb", isTouchingWall);
            anim.SetBool("isJump", !isTouchingWall);
            anim.SetBool("isRun", false);
            anim.SetBool("isMoving", isTouchingWall && currentWallTimer <= 0);
        }
    }

    void HandleItemTimers()
    {
        
        if (shieldTimer > 0)
        {
            shieldTimer -= Time.deltaTime;
            if (playerLayer != -1 && trapLayer != -1) Physics2D.IgnoreLayerCollision(playerLayer, trapLayer, true);
        }
        else
        {
            shieldTimer = 0;
            if (playerLayer != -1 && trapLayer != -1) Physics2D.IgnoreLayerCollision(playerLayer, trapLayer, false);
        }

      
        if (speedTimer > 0)
        {
            speedTimer -= Time.deltaTime;
            horizontalSpeed = originalSpeed * speedMultiplier;
        }
        else
        {
            speedTimer = 0;
            horizontalSpeed = originalSpeed;
        }

        
        if (spriteRenderer != null)
        {
            if (shieldTimer > 0)
            {
              
                spriteRenderer.color = shieldColor;
            }
            else
            {
                
                spriteRenderer.color = originalColor;
            }
        }
    }

    public void GetShield(float duration) { shieldTimer = duration; }
    public void GetSpeedUp(float duration) { speedTimer = duration; }
    public void GetDoubleJump() { canDoubleJump = true; }

    public void ResetItemEffects()
    {
        shieldTimer = 0;
        speedTimer = 0;
        canDoubleJump = false;
        horizontalSpeed = originalSpeed;

        if (playerLayer != -1 && trapLayer != -1)
            Physics2D.IgnoreLayerCollision(playerLayer, trapLayer, false);

        if (spriteRenderer != null) spriteRenderer.color = originalColor;
    }

    void FixedUpdate()
    {
        if (!hasStarted) return;

        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
        else if (isTouchingWall)
        {
            currentWallTimer -= Time.fixedDeltaTime;

            if (currentWallTimer > 0)
            {
                rb.linearVelocity = new Vector2(0, 0);
                currentSlideSpeed = initialSlideSpeed;
            }
            else
            {
                currentSlideSpeed += slideAcceleration * Time.fixedDeltaTime;
                if (currentSlideSpeed > maxSlideSpeed) currentSlideSpeed = maxSlideSpeed;
                rb.linearVelocity = new Vector2(0, -currentSlideSpeed);
            }
        }
        else
        {
            rb.linearVelocity = new Vector2(direction * horizontalSpeed, rb.linearVelocity.y);
        }
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            hasStarted = true;

            if (isGrounded)
            {
                isGrounded = false;
                rb.linearVelocity = new Vector2(direction * horizontalSpeed, jumpForce);
                if (audioSource != null) audioSource.PlayOneShot(jumpSFX);
            }
            else if (isTouchingWall)
            {
                direction *= -1;
                rb.linearVelocity = new Vector2(direction * horizontalSpeed, jumpForce);
                Flip();
                isTouchingWall = false;
                if (audioSource != null) audioSource.PlayOneShot(jumpSFX);
            }
            else if (canDoubleJump)
            {
                canDoubleJump = false;
                rb.linearVelocity = new Vector2(direction * horizontalSpeed, doubleJumpForce);
                if (audioSource != null) audioSource.PlayOneShot(jumpSFX);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IItem item = collision.GetComponent<IItem>();

        if (item != null)
        {
            
            if (audioSource != null) audioSource.PlayOneShot(itemPickupSFX);

            item.ApplyEffect(this);
            Destroy(collision.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            isTouchingWall = false;
            hasStarted = false;
        }

        if (collision.gameObject.CompareTag("Wall"))
        {
            isTouchingWall = true;
            isGrounded = false;
            currentWallTimer = wallStayTime;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = false;
        if (collision.gameObject.CompareTag("Wall")) isTouchingWall = false;
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    public void TeleportTo(Vector2 targetPos, float portalJumpForce)
    {
        transform.position = targetPos;
        lastPos = targetPos;
        isTouchingWall = false;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, portalJumpForce);
    }
}