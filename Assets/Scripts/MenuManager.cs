using System;
using UnityEngine;
using UnityEngine.SceneManagement;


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
    [Tooltip("Перетащи сюда объект панели настрое. По умолчанию выключена.")]
    [SerializeField]
    private GameObject settingsPanel;

    [SerializeField]
    private GameObject endlessWarningPanel;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }


    public void NewGame()
    {
        if (SaveSystem.Instance != null)
        {
            SaveSystem.Instance.ResetCurrentSlot();
        }
        SceneManager.LoadScene(gameSceneName);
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

        SaveSystem.Instance.LoadCurrentSlot();
        SceneManager.LoadScene(gameSceneName);
    }


    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("[MenuManager] Панель настроек не назначена в инспекторе MenuManager");
        }
    }

    public void CloseSettings()
    {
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

    public void LoadMenu()
    {
        SceneManager.LoadScene("MainMenu");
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
        SceneManager.LoadScene(gameSceneName);
    }

    public void HideEndlessWarning()
    {
        if (endlessWarningPanel != null)
        {
            endlessWarningPanel.SetActive(false);
        }
    }
}
