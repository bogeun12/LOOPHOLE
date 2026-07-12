using UnityEngine;

public class PolicePatrol : MonoBehaviour
{
    [Header("순찰 설정")]
    public float speed = 3f;
    public Transform wallCheck;   
    public float checkRadius = 0.1f;
    public LayerMask wallLayer;    

    private Rigidbody2D rb;
    private int direction = -1;     
    private float originalScaleX;   

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

      
        originalScaleX = Mathf.Abs(transform.localScale.x);
    }

    void FixedUpdate()
    {
    
        bool isTouchingWall = Physics2D.OverlapCircle(wallCheck.position, checkRadius, wallLayer);

      
        if (isTouchingWall)
        {
            direction *= -1;
        }


        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);

    
        Vector3 scale = transform.localScale;

 
        scale.x = direction * originalScaleX;

        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        if (wallCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(wallCheck.position, checkRadius);
        }
    }

}