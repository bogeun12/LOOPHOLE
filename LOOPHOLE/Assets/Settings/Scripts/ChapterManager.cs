using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement;

public class ChapterManager : MonoBehaviour
{
    [Header("UI 연결")]

    public TextMeshProUGUI distanceText;

    [Header("목표 설정")]
    public float targetHeight = 100f; 
    public Transform player; 

    void Update()
    {
        if (player == null) return;

     
        float currentHeight = player.position.y;
        if (currentHeight < 0) currentHeight = 0;

  
        if (distanceText != null)
        {
            distanceText.text = $"{currentHeight:F1}m / {targetHeight}m";
        }


        if (currentHeight >= targetHeight)
        {
            LoadNextChapter();
        }
    }

    void LoadNextChapter()
    {

        SceneManager.LoadScene("Chapter5");
    }
}