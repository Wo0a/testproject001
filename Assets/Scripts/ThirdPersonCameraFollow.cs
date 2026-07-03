using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.2f, 0f);
    [SerializeField] private float distance = 7f;
    [SerializeField] private float height = 2.5f;
    [SerializeField] private float mouseSensitivity = 120f;
    [SerializeField] private float followSmoothTime = 0.08f;
    [SerializeField] private float minPitch = 10f;
    [SerializeField] private float maxPitch = 60f;

    private Vector3 followVelocity;
    private float yaw;
    private float pitch = 25f;

    private void Awake()
    {
        if (target == null)
        {
            GameObject capsule = GameObject.Find("Capsule");
            if (capsule != null)
            {
                target = capsule.transform;
            }
        }

        Vector3 eulerAngles = transform.eulerAngles;
        yaw = eulerAngles.y;
        pitch = Mathf.Clamp(eulerAngles.x, minPitch, maxPitch);
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        UpdateOrbitInput();

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = target.position + targetOffset;
        Vector3 desiredPosition = focusPoint + rotation * new Vector3(0f, height, -distance);

        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref followVelocity, followSmoothTime);
        transform.LookAt(focusPoint);
    }

    private void UpdateOrbitInput()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.rightButton.isPressed)
        {
            return;
        }

        Vector2 delta = mouse.delta.ReadValue();
        yaw += delta.x * mouseSensitivity * Time.deltaTime;
        pitch -= delta.y * mouseSensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }
}
