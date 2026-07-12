using UnityEngine;
using System.Collections;

public class LaserTrapch4 : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D laserCollider;

    [Header("레이저 색상 및 투명도")]
    public Color laserColor = Color.red;
    [Range(0f, 1f)] public float warningAlpha = 0.3f;

    [Header("타이밍 설정")]
    public float blinkSpeed = 0.2f;         
    public float activeDuration = 1.0f;       

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        laserCollider = GetComponent<BoxCollider2D>();

        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(laserColor.r, laserColor.g, laserColor.b, 0f);
        }
        if (laserCollider != null)
        {
            laserCollider.enabled = false;
        }

        StartCoroutine(LaserCycle());
    }

    IEnumerator LaserCycle()
    {
        while (true)
        {

            laserCollider.enabled = false; 

            for (int i = 0; i < 3; i++)
            {
               
                spriteRenderer.color = new Color(laserColor.r, laserColor.g, laserColor.b, warningAlpha);
                yield return new WaitForSeconds(blinkSpeed);

             
                spriteRenderer.color = new Color(laserColor.r, laserColor.g, laserColor.b, 0f);
                yield return new WaitForSeconds(blinkSpeed);
            }

      
            spriteRenderer.color = new Color(laserColor.r, laserColor.g, laserColor.b, 1f);
            laserCollider.enabled = true; 

            yield return new WaitForSeconds(activeDuration);

        }
    }
}