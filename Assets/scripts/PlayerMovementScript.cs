using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementScript : MonoBehaviour
{
    void Update()
    {
        
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("player is jumping");
        }
    }
}
