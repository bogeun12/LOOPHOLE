using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement; 

public class EndingCredits : MonoBehaviour
{
    [Header("UI 연결")]
    public TextMeshProUGUI creditsText; 
    public TextMeshProUGUI titleText;   

    [Header("연출 설정")]
    public float scrollSpeed = 50f;
    public float scrollDuration = 25f;
    public float titleFadeDuration = 3f;

    void Start()
    {
        Application.targetFrameRate = 60;

        if (titleText != null)
        {
            Color c = titleText.color;
            c.a = 0f;
            titleText.color = c;
        }

        StartCoroutine(PlayEndingSequence());
    }

    IEnumerator PlayEndingSequence()
    {
        float timer = 0f;

        
        while (timer < scrollDuration)
        {
            if (creditsText != null)
            {
                creditsText.rectTransform.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;
            }
            timer += Time.deltaTime;
            yield return null;
        }

 
        if (creditsText != null)
        {
            creditsText.gameObject.SetActive(false);
        }


        yield return new WaitForSeconds(2f);

   
        if (titleText != null)
        {
            float fadeAlpha = 0f;
            while (fadeAlpha < 1f)
            {
                fadeAlpha += Time.deltaTime / titleFadeDuration;
                Color titleColor = titleText.color;
                titleColor.a = fadeAlpha;
                titleText.color = titleColor;

                yield return null;
            }
        }

     
        yield return new WaitForSeconds(5f);

     
        SceneManager.LoadScene("StartScene");
    }
}