using UnityEngine;

public class Teleport : MonoBehaviour
{
    [Header("연결할 반대편 텔레포트 (자동 연동됨)")]
    public Transform destination;

    private static float nextTeleportTime = 0f;
    public float cooldown = 0.5f;

    [Header("포탈 점프 설정")]
    public float portalJumpForce = 18f; 


    [Header("효과음 세팅")]
    public AudioSource audioSource;
    public AudioClip teleportSFX;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (Time.time < nextTeleportTime) return;

            if (destination != null)
            {
                nextTeleportTime = Time.time + cooldown;

              
                Chapter4Player player = collision.GetComponent<Chapter4Player>();
                if (player != null)
                {
                  
                    if (audioSource != null && teleportSFX != null)
                    {
                        audioSource.PlayOneShot(teleportSFX);
                    }

                    player.TeleportTo(destination.position, portalJumpForce);
                }
            }
        }
    }
}