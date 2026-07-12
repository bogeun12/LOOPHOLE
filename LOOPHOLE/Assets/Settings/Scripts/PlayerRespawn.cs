using UnityEngine;
using System.Collections;

public class PlayerRespawn : MonoBehaviour
{
    public Transform respawnPoint;   
    public CameraShake camShake;    
    private Rigidbody2D rb;

 
    [Header("효과음 세팅")]
    public AudioSource audioSource;
    public AudioClip deathSFX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
       
        if (collision.CompareTag("DeadZone") || collision.CompareTag("Trap"))
        {
            StartCoroutine(RespawnSequence());
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
      
        if (collision.gameObject.CompareTag("Trap"))
        {
            StartCoroutine(RespawnSequence());
            return;
        }

      
        if (collision.gameObject.CompareTag("DeadZone"))
        {
            if (collision.contacts[0].normal.y > 0.5f)
            {
        
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 12f);
            }
            else
            {
         
                StartCoroutine(RespawnSequence());
            }
        }
    }

    private IEnumerator RespawnSequence()
    {
        
        if (audioSource != null && deathSFX != null)
        {
            audioSource.PlayOneShot(deathSFX);
        }

        camShake.Shake(0.15f, 3f);

     
        rb.simulated = false;
        rb.linearVelocity = Vector2.zero;

       
        yield return new WaitForSeconds(0.3f);

       
        transform.position = respawnPoint.position;

        rb.simulated = true;

       
        CleanUpMap();
    }

   
    void CleanUpMap()
    {
        
        GameObject[] traps = GameObject.FindGameObjectsWithTag("Trap");
        foreach (GameObject trap in traps)
        {
           
            if (trap.name.Contains("(Clone)"))
            {
                Destroy(trap);
            }
        }

       
        Teleport[] teleports = FindObjectsOfType<Teleport>();
        foreach (Teleport tp in teleports)
        {
            if (tp.gameObject.name.Contains("(Clone)"))
            {
                Destroy(tp.gameObject);
            }
        }
    }
}