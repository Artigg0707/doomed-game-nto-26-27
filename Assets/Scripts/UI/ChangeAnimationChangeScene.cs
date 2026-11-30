using UnityEngine;
using UnityEngine.EventSystems;

public class ChangeAnimationChangeScene : MonoBehaviour
{
    public int nextScene = 0;

    public MenuManager menuManager;
    public GameObject prefabClose;
    private bool startContinue = false;
    void Update()
    {
        if (Input.GetMouseButtonDown(1) && startContinue == false &&
            (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
        {
            startContinue = true;
            ChangeScene.numScene = nextScene;

            Vector3 globalPosition = new Vector3(0f, 0f, 0f);

            Instantiate(prefabClose, globalPosition, Quaternion.identity);
        }
    }
    public void changeScene()
    {
        startContinue = true;
        ChangeScene.numScene = nextScene;
        Vector3 globalPosition = new Vector3(0f, 0f, 0f);
        Instantiate(prefabClose, globalPosition, Quaternion.identity);
    }

    public void NewGameAnim()
    {
        if (menuManager != null)
        {
            menuManager.ShowGoalWarning();
            return;
        }
        menuManager.NewGame();
        changeScene();
    }

    public void StartGame()
    {
        changeScene();
    }

    public void LoadLastSaveAnim()
    {
        menuManager.LoadLastSave();
        changeScene();
    }

    public void ConfirmEndlessAnim()
    {
        menuManager.ConfirmEndless();
        changeScene();
    }

    public void quitGame()
    {
        Application.Quit();
    }
}
