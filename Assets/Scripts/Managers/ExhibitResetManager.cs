using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// "Reset the museum" button. On Start() we cache every exhibit's initial
/// pose (and Rigidbody velocities, if any) so that a single call to
/// <see cref="ResetExhibit"/> can return the sandbox to its launch state
/// after visitors have made a mess.
/// </summary>
public class ExhibitResetManager : MonoBehaviour
{
    [Tooltip("Every Transform here will be snapshotted in Start() and " +
             "restored on ResetExhibit(). Drop in roots, not whole hierarchies — " +
             "children move with their parent automatically.")]
    public List<Transform> exhibitObjects = new List<Transform>();

    /// <summary>
    /// Snapshot of an exhibit's launch-time state. Velocity fields are only
    /// meaningful when <see cref="hasRigidbody"/> is true.
    /// </summary>
    private struct ExhibitSnapshot
    {
        public Vector3    position;
        public Quaternion rotation;
        public bool       hasRigidbody;
        public Rigidbody  rb;              // cached so we don't GetComponent in ResetExhibit
        public Vector3    linearVelocity;
        public Vector3    angularVelocity;
    }

    // Keyed by Transform so the order of exhibitObjects can change at runtime
    // without invalidating the cache.
    private readonly Dictionary<Transform, ExhibitSnapshot> snapshots
        = new Dictionary<Transform, ExhibitSnapshot>();

    private void Start()
    {
        foreach (Transform t in exhibitObjects)
        {
            if (t == null) continue;          // tolerate empty slots in the Inspector list

            Rigidbody rb = t.GetComponent<Rigidbody>();

            snapshots[t] = new ExhibitSnapshot
            {
                position        = t.position,
                rotation        = t.rotation,
                hasRigidbody    = rb != null,
                rb              = rb,
                linearVelocity  = rb != null ? rb.linearVelocity  : Vector3.zero,
                angularVelocity = rb != null ? rb.angularVelocity : Vector3.zero,
            };
        }
    }

    /// <summary>
    /// Send every cached exhibit back to its initial pose with zero velocity.
    /// Safe to wire directly to a UI Button.
    /// </summary>
    public void ResetExhibit()
    {
        foreach (KeyValuePair<Transform, ExhibitSnapshot> entry in snapshots)
        {
            Transform t = entry.Key;
            if (t == null) continue;          // exhibit was destroyed at runtime — skip

            ExhibitSnapshot snap = entry.Value;

            // SetPositionAndRotation is one Transform write instead of two —
            // cheaper, and avoids a transient half-rotated state.
            t.SetPositionAndRotation(snap.position, snap.rotation);

            if (!snap.hasRigidbody || snap.rb == null) continue;

            // Zero linear + angular velocity so the body actually stays put.
            // Sleeping ensures the physics engine doesn't immediately re-integrate
            // a contact-driven micro-velocity on the next FixedUpdate.
            snap.rb.linearVelocity  = Vector3.zero;
            snap.rb.angularVelocity = Vector3.zero;
            snap.rb.Sleep();
        }
    }

    /// <summary>
    /// Re-snapshot the current pose of every tracked exhibit. Call this if you
    /// want "reset" to return to a state other than scene-load.
    /// </summary>
    public void RecaptureCurrentAsBaseline()
    {
        snapshots.Clear();
        Start();   // reuse the snapshotting logic
    }
}
