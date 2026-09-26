using UnityEngine;

public class GravitySource : MonoBehaviour
{
    [Header("Gravity Source")]
    public float radius = 20f;
    public float force = 1f;

    [Tooltip("How quickly the gravity force falls off with distance.")]
    public bool distanceFalloff = true;

    [Tooltip("Prevent the source from pulling itself.")]
    public bool ignoreSelf = true;

    [Tooltip("Rigidbody that should never be affected by this gravity source.")]
    public Rigidbody ignoredRigidbody;

    [Header("Duration")]
    public float duration = 5f;

    private Rigidbody sourceRigidbody;
    private float remainingTime;

    private void Awake()
    {
        sourceRigidbody = GetComponent<Rigidbody>();

        remainingTime = duration;
    }

    public void Initialize(
        float newRadius,
        float newForce,
        float newDuration,
        Rigidbody newIgnoredRigidbody)
    {
        radius = newRadius;
        force = newForce;
        duration = newDuration;

        ignoredRigidbody = newIgnoredRigidbody;

        remainingTime = duration;
    }

    private void FixedUpdate()
    {
        // Count down the duration.
        remainingTime -= Time.fixedDeltaTime;

        // Destroy the gravity source when the timer expires.
        if (remainingTime <= 0f)
        {
            Destroy(this);
            return;
        }

        Collider[] objectsInRange =
            Physics.OverlapSphere(
                transform.position,
                radius
            );

        foreach (Collider col in objectsInRange)
        {
            Rigidbody target =
                col.attachedRigidbody;
            if (target == null)
                continue;
            print(target.name);
            // Ignore the player.
            if (target == ignoredRigidbody)
                continue;

            // Don't pull the source object itself.
            if (ignoreSelf &&
                target == sourceRigidbody)
            {
                continue;
            }

            Vector3 direction =
                transform.position -
                target.worldCenterOfMass;

            float distance =
                direction.magnitude;

            if (distance <= 0.01f)
                continue;

            direction.Normalize();

            float currentForce = force;

            // Force becomes weaker farther from the source.
            if (distanceFalloff)
            {
                currentForce *=
                    1f -
                    Mathf.Clamp01(
                        distance / radius
                    );
            }

            target.AddForce(
                direction * currentForce,
                ForceMode.Impulse
            );
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;

        Gizmos.DrawWireSphere(
            transform.position,
            radius
        );
    }
}
