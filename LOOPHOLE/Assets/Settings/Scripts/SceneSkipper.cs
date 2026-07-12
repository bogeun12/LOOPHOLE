using UnityEngine;
using UnityEngine.SceneManagement; 

public class SceneSkipper : MonoBehaviour
{
    [Header("스킵 시 이동할 씬 이름")]

    public string nextSceneName = "StartScene";

 
    public void SkipToNextScene()
    {
        
        SceneManager.LoadScene(nextSceneName);
    }
}