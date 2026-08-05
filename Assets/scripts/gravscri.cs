using Unity.VisualScripting;
using UnityEditor.Experimental;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class gravscri : MonoBehaviour {

    public ConstantForce cf;
    public Rigidbody rb;

    public bool wallCheck;
    public LayerMask whatIsGround;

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
        if (value.isPressed)
        {

            wallCheck = Physics.Raycast(transform.position, Vector3.forward, 100f, whatIsGround);

            Debug.Log(wallCheck);

            //cf.force += new Vector3(0, 50, 0);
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
