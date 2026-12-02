using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    [SerializeField] private Transform target;

    [Tooltip("Position relative to the target. Y = height, Z = distance behind.")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 11.5f, -8f);

    [Tooltip("Fixed camera angle. X = pitch (90 would be straight down).")]
    [SerializeField] private Vector3 fixedRotation = new Vector3(55f, 0f, 0f);

    [Tooltip("0 = rigid follow. Small values give a soft follow")]
    [SerializeField] private float smoothTime = 0.08f;

    private Vector3 velocity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        transform.rotation = Quaternion.Euler(fixedRotation);
    }

    // LateUpdate is called every frame, if the Behaviour is enabled
    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
    }
}
