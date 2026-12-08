using UnityEngine;

public class FollowCar : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 6f, -10f);
    public float smoothTime = 0.15f;
    private Vector3 velocity;

    void Start()
    {
        if (target != null) transform.position = target.TransformPoint(offset);
    }

    void LateUpdate()
    {
        if (target == null) return;
        transform.position = Vector3.SmoothDamp(transform.position, target.TransformPoint(offset), ref velocity, smoothTime);
        transform.LookAt(target.position + Vector3.up * 1.5f + target.forward * 3f);
    }
}
