using System;
using DoomedGame.Audio;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    private static MenuManager _instance;
    public static MenuManager Instance => _instance;

    [Header("Сцена игры")]
    [Tooltip("Имя сцены с игровым процессом (как в Build Settings)")]
    [SerializeField]
    private string gameSceneName = "GameScene 1";

    [Header("Сохранение")]
    [SerializeField]
    private string saveSlot = "save1";

    [Header("Панель настроек")]
    [Tooltip("Перетащи сюда объект панели настроек. По умолчанию выключена.")]
    [SerializeField]
    private GameObject settingsPanel;

    [SerializeField]
    private GameObject endlessWarningPanel;

    [SerializeField]
    private GameObject goalWarningPanel;

    [Header("Громкость музыки")]
    [Tooltip("Слайдер громкости музыки на панели настроек")]
    [SerializeField]
    private Slider musicSlider;

    private const string VolumeKey = "MusicVolume";

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        if (musicSlider != null)
        {
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
            ApplySavedVolume();
        }
    }

    private void Start()
    {
        // Музыка на главном меню — эмбиент.
        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayCategory(MusicCategory.Menu);

        if (MusicManager.Instance != null && musicSlider != null)
        {
            musicSlider.value = MusicManager.Instance.masterVolume;
        }
    }


    public void NewGame()
    {
        if (SaveSystem.Instance != null)
        {
            SaveSystem.Instance.ResetCurrentSlot();
        }
        MusicManager.Instance?.OnGameplayStart();
        //SceneManager.LoadScene(gameSceneName);
    }


    public void LoadLastSave()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogWarning("[MenuManager] SaveSystem не найден на сцене");
            return;
        }

        if (!SaveSystem.Instance.HasSave(saveSlot))
        {
            Debug.LogWarning($"[MenuManager] Сохранение слота '{saveSlot}' не найдено");
            return;
        }

        SaveSystem.pendingData = SaveSystem.Instance.LoadGameData(saveSlot);
        if (SaveSystem.pendingData == null)
        {
            Debug.LogWarning($"[MenuManager] Не удалось прочитать сохранение слота '{saveSlot}'");
            return;
        }

        SaveSystem.loadPending = true;
        MusicManager.Instance?.OnGameplayStart();
        //SceneManager.LoadScene(gameSceneName);
    }


    public void OpenSettings()
    {
        if (settingsPanel == null)
        {
            settingsPanel = GameObject.Find("SettingsPanel") ?? GameObject.Find("SettingPanel");
        }
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            ApplySavedVolume();
        }
        else
        {
            Debug.LogWarning("[MenuManager] Панель настроек не назначена в инспекторе MenuManager");
        }
    }

    public void SetMusicVolume(float value)
    {
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.SetMasterVolume(value);
        }
        SaveVolume(value);
    }

    private void ApplySavedVolume()
    {
        float saved = PlayerPrefs.GetFloat(VolumeKey, 0.7f);
        if (musicSlider != null)
        {
            musicSlider.value = saved;
        }
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.SetMasterVolume(saved);
        }
    }

    private void SaveVolume(float value)
    {
        PlayerPrefs.SetFloat(VolumeKey, value);
        PlayerPrefs.Save();
    }

    public void CloseSettings()
    {
        if (settingsPanel == null)
        {
            settingsPanel = GameObject.Find("SettingsPanel") ?? GameObject.Find("SettingPanel");
        }
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }


    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void StartEndlessMode()
    {
        if (endlessWarningPanel != null)
        {
            endlessWarningPanel.SetActive(true);
        }
    }

    public void ConfirmEndless()
    {
        PlayerPrefs.SetInt("EndlessMode", 1);
        PlayerPrefs.Save();
        MusicManager.Instance?.OnGameplayStart();
        //SceneManager.LoadScene(gameSceneName);
    }

    public void HideEndlessWarning()
    {
        if (endlessWarningPanel != null)
        {
            endlessWarningPanel.SetActive(false);
        }
    }

    public void ShowGoalWarning()
    {
        if (goalWarningPanel != null)
        {
            goalWarningPanel.SetActive(true);
        }
    }

    public void HideGoalWarning()
    {
        if (goalWarningPanel != null)
        {
            goalWarningPanel.SetActive(false);
        }
    }

    public void ConfirmGoal()
    {
        HideGoalWarning();
        NewGame();

        // Запускаем переход на игровую сцену (как при подтверждении бесконечного режима)
        var sceneChanger = FindObjectOfType<ChangeAnimationChangeScene>();
        if (sceneChanger != null)
            sceneChanger.StartGame();
        else
            SceneManager.LoadScene(gameSceneName);
    }
}
