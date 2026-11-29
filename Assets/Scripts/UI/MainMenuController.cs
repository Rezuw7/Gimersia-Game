using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject menuButtons;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditPanel;

    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button creditButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button creditBackButton;

    [Header("Audio")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    [Header("Display")]
    [SerializeField] private Toggle fullscreenToggle;

    [Header("Scene")]
    [SerializeField] private string gameSceneName = "MainScene";

    private const string MUSIC_KEY = "MusicVolume";
    private const string SFX_KEY = "SFXVolume";
    private const string FULLSCREEN_KEY = "Fullscreen";

    private void Awake()
    {
        if (menuButtons != null)
            menuButtons.SetActive(true);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (creditPanel != null)
            creditPanel.SetActive(false);

        startButton.onClick.AddListener(StartGame);
        settingsButton.onClick.AddListener(OpenSettings);
        exitButton.onClick.AddListener(ExitGame);
        backButton.onClick.AddListener(CloseSettings);

        if (creditButton != null)
            creditButton.onClick.AddListener(OpenCredit);

        if (creditBackButton != null)
            creditBackButton.onClick.AddListener(CloseCredit);

        musicVolumeSlider.value = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        sfxVolumeSlider.value = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);

        bool fullscreen = PlayerPrefs.GetInt(FULLSCREEN_KEY, 1) == 1;
        fullscreenToggle.isOn = fullscreen;
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
    }

    private void Start()
    {
        SetMusicVolume(musicVolumeSlider.value);
        SetSFXVolume(sfxVolumeSlider.value);

        ApplyDisplayMode(fullscreenToggle.isOn);
    }

    private void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    private void OpenSettings()
    {
        if (creditPanel != null)
            creditPanel.SetActive(false);

        settingsPanel.SetActive(true);
    }

    private void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    private void OpenCredit()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (creditPanel != null)
            creditPanel.SetActive(true);
    }

    private void CloseCredit()
    {
        if (creditPanel != null)
            creditPanel.SetActive(false);
    }

    private void ExitGame()
    {
        PlayerPrefs.Save();
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void SetMusicVolume(float value)
    {
        SetMixerVolume("MusicVolume", value);
        PlayerPrefs.SetFloat(MUSIC_KEY, value);
    }

    private void SetSFXVolume(float value)
    {
        SetMixerVolume("SFXVolume", value);
        PlayerPrefs.SetFloat(SFX_KEY, value);
    }

    private void SetMixerVolume(string parameter, float value)
    {
        if (audioMixer == null)
            return;

        float decibels = value <= 0.0001f
            ? -80f
            : Mathf.Log10(value) * 20f;

        if (!audioMixer.SetFloat(parameter, decibels))
        {
            Debug.LogWarning("Audio Mixer parameter belum ditemukan: " + parameter);
        }
    }

    private void SetFullscreen(bool isFullscreen)
    {
        ApplyDisplayMode(isFullscreen);

        PlayerPrefs.SetInt(
            FULLSCREEN_KEY,
            isFullscreen ? 1 : 0
        );
    }

    private void ApplyDisplayMode(bool isFullscreen)
    {
        if (isFullscreen)
        {
            Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
        }
        else
        {
            Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
        }
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}