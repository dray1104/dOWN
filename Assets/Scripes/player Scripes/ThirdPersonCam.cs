using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCam : MonoBehaviour
{
    public Transform cam;
    public float mouseSensitivity = 100f;
    public float CameraDistance = 5f;
    public float CameraHeight = 2f;

    private Rigidbody rb;
    private float yaw;
    private float pitch;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;

    }

    // Update is called once per frame
    void Update()
    {
        Look();
    }

    private void LateUpdate()
    {
        PostionCamera();
    }
    void Look()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * mouseSensitivity * Time.deltaTime;
        yaw += mouseDelta.x * mouseSensitivity ;
        pitch -= mouseDelta.y * mouseSensitivity ;
        pitch = Mathf.Clamp(pitch, -90f, 90f);

        transform.rotation = Quaternion.Euler(0f, yaw - 90f, 0f);

    }
    void PostionCamera()
    {
        Quaternion camRotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = transform.position + Vector3.up * CameraHeight;

        cam.position = focusPoint - camRotation * Vector3.forward * CameraDistance;
        cam.rotation = camRotation; 
        if (Physics.Linecast(focusPoint, cam.position, out RaycastHit hit))
        {
            cam.position = hit.point;
        }
    }

}
