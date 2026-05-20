using UnityEngine;

/// <summary>
/// Wraps a one-shot angular impulse so it can be triggered from a UI button,
/// an animation event, or another script. The vector is in world-space N·m·s
/// and acts about the Rigidbody's centre of mass — the actual angular velocity
/// gained depends on the body's inertia tensor (Δω ≈ I⁻¹·τ_impulse).
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class TorqueApplier : MonoBehaviour
{
    [Tooltip("Instantaneous angular impulse in N·m·s. Magnitude controls how " +
             "fast the body spins; direction is the world-space rotation axis.")]
    public Vector3 torqueVector = new Vector3(0f, 10f, 0f);

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    /// <summary>
    /// Apply <see cref="torqueVector"/> as an instantaneous angular impulse.
    /// Hook this to a UI Button's OnClick() to "spin the exhibit."
    /// </summary>
    public void ApplyInstantSpin()
    {
        rb.AddTorque(torqueVector, ForceMode.Impulse);
    }
}
