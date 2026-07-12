using UnityEngine;

public class GameExit : MonoBehaviour
{
    
    public void QuitGame()
    {
        Debug.Log("게임을 종료합니다!");

     
        Application.Quit();

    
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
