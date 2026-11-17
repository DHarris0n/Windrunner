using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Settings : MonoBehaviour
{
    public InputActionReference Action;
    // Update is called once per frame
    void Update()
    {
        Application.targetFrameRate = 120;

        if (Action != null && Action.action.WasPressedThisFrame())
        {
            Application.Quit();
            Debug.Log("quit");
        }
    }


}
