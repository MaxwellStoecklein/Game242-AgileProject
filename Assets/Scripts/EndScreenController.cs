using UnityEngine;

public class EndScreenController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ControlManager.instance.PlayerControls.Player.Disable();
        ControlManager.instance.PlayerControls.UI.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Reload()
    {
        ControlManager.instance.Reload();
    }
}
