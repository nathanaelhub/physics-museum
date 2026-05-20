using UnityEngine;

/// <summary>
/// Drives an object along a pure-kinematic trajectory using the equation
///     x_f = 0.5 * a * t^2 + v_i * t + x_i
/// No Rigidbody is used; transform.position is set directly each frame.
/// Useful for an "exhibit" where the math is the point and physics noise
/// (collisions, drag) would obscure it.
/// </summary>
public class KinematicProjectile : MonoBehaviour
{
    [Header("Initial Conditions")]
    [Tooltip("Initial velocity v_i (m/s) applied at the moment Launch() is called.")]
    public Vector3 initialVelocity = new Vector3(5f, 8f, 0f);

    [Tooltip("Constant acceleration a (m/s^2). Defaults to Earth gravity in -Y.")]
    public Vector3 constantAcceleration = new Vector3(0f, -9.81f, 0f);

    // Runtime state
    private Vector3 initialPosition;   // x_i — cached at Launch()
    private float   timeElapsed;       // t — seconds since Launch()
    private bool    isLaunched;        // gate for Update()

    private void Awake()
    {
        // Cache the starting pose so a Launch() before Start() still works,
        // and so ResetToStart() has something to return to.
        initialPosition = transform.position;
    }

    /// <summary>
    /// Begin updating position via the kinematic equation. Calling Launch()
    /// again restarts the trajectory from the current transform.position.
    /// </summary>
    public void Launch()
    {
        initialPosition = transform.position;
        timeElapsed     = 0f;
        isLaunched      = true;
    }

    /// <summary>
    /// Stop integrating without snapping the object back. Handy for a "pause"
    /// button on the exhibit.
    /// </summary>
    public void Stop()
    {
        isLaunched = false;
    }

    /// <summary>
    /// Send the projectile back to its cached initial position and zero the clock.
    /// </summary>
    public void ResetToStart()
    {
        isLaunched         = false;
        timeElapsed        = 0f;
        transform.position = initialPosition;
    }

    private void Update()
    {
        if (!isLaunched) return;

        timeElapsed += Time.deltaTime;

        // x_f = 0.5 * a * t^2 + v_i * t + x_i
        Vector3 newPosition =
            0.5f * constantAcceleration * (timeElapsed * timeElapsed)
            + initialVelocity * timeElapsed
            + initialPosition;

        transform.position = newPosition;
    }
}
