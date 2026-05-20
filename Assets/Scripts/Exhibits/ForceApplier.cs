using UnityEngine;

/// <summary>
/// Drag-race "thruster" — while <see cref="isThrusting"/> is true, pushes the
/// attached Rigidbody along its local forward axis at <see cref="thrustForce"/>
/// newtons. Because we use ForceMode.Force, heavier bodies (higher mass)
/// accelerate more slowly for the same thrust — that's the whole exhibit.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class ForceApplier : MonoBehaviour
{
    [Header("Thrust")]
    [Tooltip("Newtons applied along transform.forward each FixedUpdate while thrusting.")]
    public float thrustForce = 50f;

    [Tooltip("Toggle to start/stop applying thrust. Can be flipped from the Inspector, " +
             "a UI Toggle, or another script.")]
    public bool isThrusting;

    private Rigidbody rb;

    private void Awake()
    {
        // Cache once — GetComponent in FixedUpdate is wasteful and RequireComponent
        // guarantees it's there.
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (!isThrusting) return;

        // ForceMode.Force == continuous, mass-dependent. F = m * a, so the same
        // thrustForce produces a smaller acceleration on the heavier cube.
        rb.AddForce(transform.forward * thrustForce, ForceMode.Force);
    }
}
