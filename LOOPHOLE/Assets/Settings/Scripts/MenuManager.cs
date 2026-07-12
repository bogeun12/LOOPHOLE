using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio; 
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("오디오 설정")]
    public AudioMixer audioMixer; 

    [Header("메뉴 화면 (Panel)")]
    public GameObject menuPanel;

    [Header("소리 슬라이더 연결")]
    public Slider bgmSlider;
    public Slider sfxSlider;

    private bool isMenuOpen = false;

    
    public static float savedBgmVolume = 0.5f;
    public static float savedSfxVolume = 0.5f;

    void Start()
    {
        if (bgmSlider != null)
        {
            bgmSlider.value = savedBgmVolume;
            SetBGMVolume(savedBgmVolume);
            bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = savedSfxVolume;
            SetSFXVolume(savedSfxVolume);
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
            isMenuOpen = false;
        }
    }

    
    public void SetBGMVolume(float volume)
    {
        savedBgmVolume = volume;
     
        if (volume <= 0.001f) audioMixer.SetFloat("BGMVolume", -80f);
        else audioMixer.SetFloat("BGMVolume", Mathf.Log10(volume) * 20f);
    }

    public void SetSFXVolume(float volume)
    {
        savedSfxVolume = volume;
        if (volume <= 0.001f) audioMixer.SetFloat("SFXVolume", -80f);
        else audioMixer.SetFloat("SFXVolume", Mathf.Log10(volume) * 20f);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isMenuOpen) CloseMenu();
            else OpenMenu();
        }
    }

    public void OpenMenu()
    {
        menuPanel.SetActive(true);
        Time.timeScale = 0f;
        isMenuOpen = true;
    }

    public void CloseMenu()
    {
        menuPanel.SetActive(false);
        Time.timeScale = 1f;
        isMenuOpen = false;
    }

    public void GoToStartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartScene");
    }
}