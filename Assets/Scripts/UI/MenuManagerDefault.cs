using UnityEngine;

public class MenuManagerDefault : MonoBehaviour
{
    public Animation animation;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CloseMenu()
    {
        animation.Play("CloseSceneAnim");
    }
}
