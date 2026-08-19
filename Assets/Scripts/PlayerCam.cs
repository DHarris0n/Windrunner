using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class PlayerCam : MonoBehaviour
{

    public InputActionReference look;
    public InputActionReference rotate;

    public float sensX;
    public float sensY;
    public float sensZ;

    public Transform orientation;
    public Rigidbody rb;

    float xRotation;
    float yRotation;
    float zRotation;

    private Vector2 camDir;
    private Vector2 camRot;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = true;
    }

    private void FixedUpdate()
    {
        camDir = look.action.ReadValue<Vector2>();
        camRot = rotate.action.ReadValue<Vector2>();

        Debug.Log(camRot);

        float mouseX = camDir.x * Time.deltaTime * sensX;
        float mouseY = camDir.y * Time.deltaTime * sensY;

        float scrollZ = camRot.y * Time.deltaTime * sensZ;

        Debug.Log(scrollZ);

        yRotation += mouseX;
        xRotation -= mouseY;
        zRotation += scrollZ;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, zRotation);

        //issue
        rb.MoveRotation(Quaternion.Euler(transform.rotation.x, yRotation, transform.rotation.z));


        orientation.rotation = Quaternion.Euler(transform.rotation.x, yRotation, zRotation);


    }

    void OnLook(InputValue value)
    {
        camDir = value.Get<Vector2>();
    }

    void OnRotate(InputValue value)
    {
        camRot = value.Get<Vector3>();
    }
}
