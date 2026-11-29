using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public static int numScene = 0;
    public void ChangeScenes()
    {
        SceneManager.LoadScene(numScene);
    }
}
