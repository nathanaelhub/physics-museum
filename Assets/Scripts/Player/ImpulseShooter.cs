using UnityEngine;

/// <summary>
/// First-person "physics gun" — on left-click, casts a ray from the center of
/// the screen and applies an instantaneous impulse to whatever Rigidbody it
/// hits. Force is applied at the hit point (not the centre of mass) so that
/// off-centre hits also generate torque — the Jenga-tower exhibit needs that
/// to topple believably.
/// </summary>
public class ImpulseShooter : MonoBehaviour
{
    [Header("Ray")]
    [Tooltip("Maximum hit distance, in metres, of the impulse ray.")]
    public float range = 50f;

    [Tooltip("Camera used to define the ray. Leave null to use Camera.main.")]
    public Camera shootCamera;

    [Header("Impulse")]
    [Tooltip("Magnitude of the impulse, in N·s. Applied along the ray direction. " +
             "Δv on the target ≈ impulseForce / target.mass.")]
    public float impulseForce = 50f;

    [Tooltip("Optional layer filter — leave as 'Everything' to hit any collider.")]
    public LayerMask hitMask = ~0;

    private void Awake()
    {
        // Resolve the camera once. Camera.main is a tagged lookup; cheap but
        // not free, so we cache it.
        if (shootCamera == null) shootCamera = Camera.main;
    }

    private void Update()
    {
        // Legacy Input Manager — works out of the box in a fresh Unity project.
        // If you switch to the new Input System, replace this with an InputAction.
        if (!Input.GetMouseButtonDown(0)) return;

        if (shootCamera == null)
        {
            Debug.LogWarning($"{nameof(ImpulseShooter)}: no camera assigned and " +
                             "Camera.main is null. Tag a camera 'MainCamera' or " +
                             "assign shootCamera in the Inspector.");
            return;
        }

        // ViewportPointToRay with (0.5, 0.5) is the unambiguous "screen centre"
        // regardless of resolution — ScreenPointToRay with Screen.width/2 etc.
        // works too but reads as more incidental.
        Ray ray = shootCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (!Physics.Raycast(ray, out RaycastHit hit, range, hitMask,
                             QueryTriggerInteraction.Ignore))
            return;

        // hit.rigidbody is null for static colliders — silently no-op on the wall.
        Rigidbody rb = hit.rigidbody;
        if (rb == null) return;

        // AddForceAtPosition + Impulse: instantaneous Δp = direction * impulseForce
        // applied at hit.point, which produces both linear and angular response.
        rb.AddForceAtPosition(ray.direction * impulseForce, hit.point, ForceMode.Impulse);
    }
}
