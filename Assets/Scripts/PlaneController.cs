using System;
using UnityEngine;

public class PlaneController : MonoBehaviour
{
    [Header("Engine")]
    public float maxThrust = 10f;
    public float throttleSpeed = 0.5f;      // How fast throttle ramps up/down

    [Header("Aerodynamics")]
    public float liftCoefficient = 0.0035f;     
    public float dragCoefficient = 0.001f; // liftCoefficient = gravityForce / (cruiseSpeed * cruiseSpeed)
    public float stallSpeed = 30f;           
    public float cruiseSpeed = 60f;

    [Header("Rotation")]
    public float pitchTorque = 5f;          // How fast nose pitches up/down
    public float maxPitchAngle = 35f;        // Clamp nose angle in flight

    [Header("Ground")]
    public float groundDrag = 3f;            // Braking friction on runway
    public float rotationSpeed_Ground = 2f; // Taxi turning speed

    public float alignmentStrength = 3f;

    private bool tookOff = false;

    private Rigidbody2D rb;
    private float throttle = 0f;            // 0..1
    public float Throttle => throttle;
    public Vector2 Velocity => rb.linearVelocity;

    public static event Action OnPlaneCrashed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 1.5f;
    }

    void Update()
    {
        if (!tookOff && transform.position.y > 2f)
        {
            tookOff = true;
        }
    }

    void FixedUpdate()
    {
        float airspeed = Vector2.Dot(rb.linearVelocity, (Vector2)transform.right);
        Vector2 forward = transform.right;

        HandleThrottle();
        ApplyThrust(forward);
        ApplyDrag(airspeed);
        ApplyLift(airspeed);
        ApplyTorque();
        ApplyVelocityAlignment();
    }

    void HandleThrottle()
    {
        if (Input.GetKey(KeyCode.W)) throttle += throttleSpeed * Time.fixedDeltaTime;
        if (Input.GetKey(KeyCode.S)) throttle -= throttleSpeed * Time.fixedDeltaTime;
        throttle = Mathf.Clamp01(throttle);
    }

    void ApplyThrust(Vector2 forward)
    {
        Vector2 thrust = forward * throttle * maxThrust;
        rb.AddForce(thrust);
    }

    void ApplyDrag(float airspeed)
    {
        Vector2 dragForce = airspeed * airspeed * dragCoefficient * -rb.linearVelocity.normalized;
        rb.AddForce(dragForce);
    }

    void ApplyLift(float airspeed)
    {
        if (airspeed < stallSpeed) return;

        float gravityForce = rb.mass * 9.81f * rb.gravityScale; // ~14.7
        float liftForce = Mathf.Min(liftCoefficient * airspeed * airspeed, gravityForce);
        rb.AddForce(Vector2.up * liftForce);
    }

    void ApplyTorque()
    {
        float pitchInput = 0f;
        if (Input.GetKey(KeyCode.UpArrow)) pitchInput = 1f;
        if (Input.GetKey(KeyCode.DownArrow)) pitchInput = -1f;

        rb.AddTorque(pitchInput * pitchTorque);

        // Clamp the angle
        float angle = rb.rotation;
        // if (angle > 180f) angle -= 360f; // Convert to -180..180 range
        // angle = Mathf.Clamp(angle, -maxPitchAngle, maxPitchAngle);
        rb.rotation = angle;
    }

    private void ApplyVelocityAlignment()
    {
        float speed = rb.linearVelocity.magnitude;
        if (speed < 0.1f) return; // No alignment at near-zero speed

        Vector2 noseDirection = (Vector2)transform.right;
        Vector2 velocityDirection = rb.linearVelocity.normalized;

        Vector2 difference = noseDirection - velocityDirection;

        float clampedSpeed = Mathf.Min(speed, 50f);
        rb.AddForce(difference * clampedSpeed * alignmentStrength);
        // rb.AddForce(difference * speed * alignmentStrength);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ocean"))
        {
            PlaneCrashed();
        }
    }

    void PlaneCrashed()
    {
        OnPlaneCrashed?.Invoke();
        Destroy(gameObject);
    }

    [Header("Landing Thresholds")]
    public float maxLandingAngle = 25f;   // degrees
    public float maxLandingSpeed = 40f;   // units/sec
    public float crashSpeed = 41f;

    void OnCollisionEnter2D(Collision2D col)
    {
        if (!col.gameObject.CompareTag("Ground")) return;
        if (!tookOff) return;

        Vector2 vel = rb.linearVelocity;
        float speed = vel.magnitude;
        float angle = Vector2.Angle(transform.right, Vector2.right);

        bool tooFast  = speed > maxLandingSpeed;
        bool tooSteep = angle > maxLandingAngle;

        Debug.Log($"Landed with speed {speed:F1} and angle {angle:F1} degrees");

        if (speed > crashSpeed)
        {
            Debug.Log("crash");    
            PlaneCrashed();                  // way too fast, instant crash
        }
        else if (tooFast && tooSteep)
        {   
            Debug.Log("too fast + steep"); // both wrong
            PlaneCrashed();
        }
        else if (tooSteep)
        {
            Debug.Log("nose-dive");        // coming in like a dart
            PlaneCrashed();
        }   
        else if (tooFast)
        {
            Debug.Log("too fast");         // flat but speeding
            PlaneCrashed();
        }
        else
        {
            Debug.Log("good landing");                  // 
            tookOff = false; // reset for next takeoff
        }
    }
}