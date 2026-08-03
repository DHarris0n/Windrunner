using Unity.VisualScripting;
using UnityEditor.Experimental;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class gravscri : MonoBehaviour {

    public InputActionReference move;

    public ConstantForce cf;
    public Rigidbody rb;

    public float moveSpeed;
    private Vector3 moveDir;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cf = GetComponent<ConstantForce>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(x:moveDir.x * moveSpeed, 0, z:moveDir.z * moveSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(moveDir);
        moveDir = move.action.ReadValue<Vector3>();
    }

    void OnAttack(InputValue value)
    {
        if (value.isPressed)
        {
            cf.force += new Vector3(0, 100, 0);
        }
    }

    void OnRightClick(InputValue value)
    {
        if (value.isPressed)
        {
            cf.force -= new Vector3(0, 100, 0);
        }
    }
    void OnMove(InputValue value)
    {
        moveDir = value.Get<Vector3>();
    }
}
