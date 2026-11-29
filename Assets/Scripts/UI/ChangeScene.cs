using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public static int numScene = 0;
    public void ChangeScenes()
    {
        SceneManager.LoadScene(numScene);
    }

    public void ChangeCorrectScene(int num)
    {
        SceneManager.LoadScene(num);
    }
}
