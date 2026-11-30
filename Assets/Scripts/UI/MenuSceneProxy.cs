using DoomedGame.Audio;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSceneProxy : MonoBehaviour
{
    public void OpenSettings()
    {
        MenuManager.Instance?.OpenSettings();
    }

    public void CloseSettings()
    {
        MenuManager.Instance?.CloseSettings();
    }

    public void NewGame()
    {
        MenuManager.Instance?.NewGame();
    }

    public void LoadLastSave()
    {
        MenuManager.Instance?.LoadLastSave();
    }

    public void QuitGame()
    {
        MenuManager.Instance?.QuitGame();
    }

    public void StartEndlessMode()
    {
        MenuManager.Instance?.StartEndlessMode();
    }

    public void HideEndlessWarning()
    {
        MenuManager.Instance?.HideEndlessWarning();
    }

    public void ShowGoalWarning()
    {
        MenuManager.Instance?.ShowGoalWarning();
    }

    public void ConfirmGoal()
    {
        MenuManager.Instance?.ConfirmGoal();
    }

    public void HideGoalWarning()
    {
        MenuManager.Instance?.HideGoalWarning();
    }

    public void ConfirmEndless()
    {
        MenuManager.Instance?.ConfirmEndless();
    }

    public void SetMusicVolume(float value)
    {
        MusicManager.Instance?.SetMasterVolume(value);
    }

    public void SaveGame()
    {
        SaveSystem.Instance?.SaveGame();
    }

    public void LoadMenu()
    {
        MusicManager.Instance?.OnReturnToMenu();
        SceneManager.LoadScene("MainMenu");
    }
}
