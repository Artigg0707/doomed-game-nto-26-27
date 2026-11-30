using UnityEngine;

public class Quit : MonoBehaviour
{
    [Tooltip("Панель меню, которую нужно показать по Esc (объект Menu в иерархии). Если пусто — выйдет из игры.")]
    public GameObject menuPanel;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (menuPanel != null)
            {
                menuPanel.SetActive(true);
            }
            else
            {
                Application.Quit();
            }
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
}
