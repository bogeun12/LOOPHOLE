using System.Collections;
using UnityEngine;

public class LaserTrap : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Collider2D laserCollider;

    [Header("깜빡임 투명도 설정")]
    public float warningAlpha = 0.4f;

    [Header("랜덤 난이도 설정 (최소~최대)")]
    public int minBlinkCount = 1;     
    public int maxBlinkCount = 4;     
    public float minFireTime = 0.5f; 
    public float maxFireTime = 2.5f;  

    private Color originalColor;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        laserCollider = GetComponent<Collider2D>();

        originalColor = spriteRenderer.color;

       
        StartCoroutine(LaserSequence());
    }

    IEnumerator LaserSequence()
    {
        while (true)
        {
      
            int blinkCount = Random.Range(minBlinkCount, maxBlinkCount + 1);
            float fireDuration = Random.Range(minFireTime, maxFireTime);

        
            laserCollider.enabled = false; 

            for (int i = 0; i < blinkCount; i++)
            {
                spriteRenderer.enabled = true;
                spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, warningAlpha);
                yield return new WaitForSeconds(0.15f); 

                spriteRenderer.enabled = false;
                yield return new WaitForSeconds(0.15f); 
            }

       
            spriteRenderer.enabled = true;
            spriteRenderer.color = originalColor; 
            laserCollider.enabled = true;         

            yield return new WaitForSeconds(fireDuration);

          
        }
    }
}