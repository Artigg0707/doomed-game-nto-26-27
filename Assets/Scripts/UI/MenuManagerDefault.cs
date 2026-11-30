using UnityEngine;

public class MenuManagerDefault : MonoBehaviour
{
    public Animation animation;

    void Start()
    {
        
    }


    void Update()
    {
        
    }

    public void CloseMenu()
    {
        animation.Play("CloseSceneAnim");
    }
}
