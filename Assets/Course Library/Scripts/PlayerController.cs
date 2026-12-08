using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float speed = 15f;
    public float turnSpeed = 65f;
    private Rigidbody body;
    private float throttle;
    private float steering;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        var keys = Keyboard.current;
        throttle = 0f;
        steering = 0f;
        if (keys == null) return;
        if (keys.wKey.isPressed || keys.upArrowKey.isPressed) throttle += 1f;
        if (keys.sKey.isPressed || keys.downArrowKey.isPressed) throttle -= 1f;
        if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) steering += 1f;
        if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) steering -= 1f;
    }

    void FixedUpdate()
    {
        Vector3 velocity = transform.forward * (throttle * speed);
        velocity.y = body.linearVelocity.y;
        body.linearVelocity = velocity;
        body.MoveRotation(body.rotation * Quaternion.Euler(0f, steering * throttle * turnSpeed * Time.fixedDeltaTime, 0f));
    }
}
