using UnityEngine;

public class CloseWindow : MonoBehaviour
{
    public GameObject gameObject;
    public void DestroyGameObject()
    {
        Destroy(gameObject);
    }

    public void CloseWindows()
    {
        gameObject.SetActive(false);
    }
    public void OpenWindows()
    {
        gameObject.SetActive(true);
    }
}
