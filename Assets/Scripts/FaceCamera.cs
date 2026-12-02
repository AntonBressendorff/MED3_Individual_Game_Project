using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    private Transform cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        cam = Camera.main.transform;
    }

    // Update is called once per frame
    private void LateUpdate()
    {
        if (cam != null) transform.rotation = cam.rotation;
    }
}
