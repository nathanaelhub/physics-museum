using UnityEngine;

/// <summary>
/// Skydiver exhibit — exposes the Rigidbody's current speed in the Inspector
/// each physics tick so you can watch it climb toward terminal velocity, and
/// provides a "deploy parachute" hook that bumps the body's linear damping.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class TerminalVelocityTracker : MonoBehaviour
{
    [Header("Read-only — updated each FixedUpdate")]
    [Tooltip("Current |velocity| of the Rigidbody in m/s. Inspector-visible " +
             "so you can watch it asymptote toward terminal velocity.")]
    public float currentSpeed;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        // .magnitude is a sqrt; fine here since we only read it once per tick
        // and we want a human-readable scalar in the Inspector.
        currentSpeed = rb.linearVelocity.magnitude;
    }

    /// <summary>
    /// Simulate a parachute opening by raising the Rigidbody's linear damping.
    /// Higher damping ⇒ velocity-proportional resistance ⇒ lower terminal velocity.
    /// Wire this to a UI Button's OnClick with the desired drag value (try ~5).
    /// </summary>
    public void DeployParachute(float newDragValue)
    {
        rb.linearDamping = newDragValue;
    }
}
