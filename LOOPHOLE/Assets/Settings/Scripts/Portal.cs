using UnityEngine;
using UnityEngine.SceneManagement; 
using System.Collections; 

public class Portal : MonoBehaviour
{
    
    public string nextSceneName;

    [Header("효과음 세팅")]
    public AudioSource audioSource;
    public AudioClip portalSFX;

    private bool isTransitioning = false; 


    private void OnTriggerEnter2D(Collider2D other)
    {
       
        if (other.CompareTag("Player") == true && isTransitioning == false)
        {
            isTransitioning = true; 

        
            if (audioSource != null && portalSFX != null)
            {
                audioSource.PlayOneShot(portalSFX);
            }

       
            StartCoroutine(LoadSceneAfterDelay());
        }
    }


    private IEnumerator LoadSceneAfterDelay()
    {
   
        yield return new WaitForSeconds(1.0f);

     
        SceneManager.LoadScene(nextSceneName);
    }
}