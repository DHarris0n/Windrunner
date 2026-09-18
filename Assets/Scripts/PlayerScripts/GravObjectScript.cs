using UnityEngine;

public class GravObject : MonoBehaviour
{
    [Header("Gravity")]
    public float gravityStrength = 20f;

    [Header("Rotation")]
    public float rotationSpeed = 3f;

    private Rigidbody rb;

    private Vector3 targetUp =
        Vector3.up;

    private Vector3 desiredUp =
        Vector3.up;

    public Vector3 TargetUp =>
        targetUp;

    private void Awake()
    {
        rb =
            GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError(
                gameObject.name +
                " needs a Rigidbody."
            );

            enabled = false;
            return;
        }

        rb.freezeRotation = true;
    }

    private void FixedUpdate()
    {
        targetUp =
            Vector3.Slerp(
                targetUp,
                desiredUp,
                rotationSpeed *
                Time.fixedDeltaTime
            );

        rb.AddForce(
            -targetUp *
            gravityStrength,
            ForceMode.Acceleration
        );

        Vector3 forward =
            Vector3.ProjectOnPlane(
                transform.forward,
                targetUp
            );

        if (forward.sqrMagnitude > 0.001f)
        {
            forward.Normalize();

            Quaternion targetRotation =
                Quaternion.LookRotation(
                    forward,
                    targetUp
                );

            Quaternion newRotation =
                Quaternion.Slerp(
                    rb.rotation,
                    targetRotation,
                    rotationSpeed *
                    Time.fixedDeltaTime
                );

            rb.MoveRotation(
                newRotation
            );
        }

        Debug.DrawRay(
            transform.position,
            -targetUp * 3f,
            Color.blue
        );
    }

    public void SetGravity(Vector3 newUp)
    {
        desiredUp =
            newUp.normalized;
    }
}
