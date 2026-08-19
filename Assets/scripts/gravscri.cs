using Unity.VisualScripting;
using UnityEditor.Experimental;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Tilemaps.Tilemap;

public class gravscri : MonoBehaviour {

    public ConstantForce cf;
    public Rigidbody rb;

    public bool wallCheck;
    public Transform orientation;
    public LayerMask whatIsGround;

    public float xRotation = 0;
    public float zRotation = 0;

    public Vector2 camDir;
    public GameObject objectToSpawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cf = GetComponent<ConstantForce>();
    }


    private void FixedUpdate()
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward) * 10;
        Debug.DrawRay(transform.position, forward, Color.red);
    }

    public void OnAttack(InputValue value)
    {
        
        Vector3 forward = transform.TransformDirection(Vector3.forward) * 10;

        if (value.isPressed)
        {

            // Create a ray from the camera through the mouse position
            RaycastHit hit;

            // Execute the raycast
            if (Physics.Raycast(transform.position, forward, out hit, 100f, whatIsGround))
            {
                // OPTION 2: Calculate a rotation that aligns with the ground surface normal
                // This points the "Up" vector (Vector3.up) towards the surface normal
                Quaternion surfaceAlignment = Quaternion.FromToRotation(Vector3.up, hit.normal);

                // Spawn the new object at the hit point, aligned flat against the surface
                Instantiate(objectToSpawn, hit.point, surfaceAlignment);
            }
        }
    }
        

public void OnRightClick(InputValue value)
    {
        if (value.isPressed)
        {
            wallCheck = false;

            Debug.Log(wallCheck);
        }
    }
}




