using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public Transform target;

    public float rotationSpeed = 120;
    public float mouseSensitivity = 3;
    public float verticalOffset = 2;

    float yaw = 45;
    float tilt = 25;
    float distance = 18;
    Vector3 pivot;

    void Start()
    {
        pivot = target.position + Vector3.up * verticalOffset;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        float delta = Time.deltaTime;

        HandleInput(delta);

        pivot = Vector3.Lerp(pivot, target.position + Vector3.up * verticalOffset, delta * 4);
        
        transform.rotation = Quaternion.Euler(tilt, yaw, 0);
        transform.position = pivot - transform.forward * distance;
    }

    void HandleInput(float delta)
    {
        if (Time.timeScale == 0f)
            return;

        Vector3 input = new Vector3(-Axis(KeyCode.UpArrow, KeyCode.DownArrow), -Axis(KeyCode.LeftArrow, KeyCode.RightArrow), 0);
        input = Vector3.ClampMagnitude(input, 1f) * rotationSpeed * delta;

        yaw += input.y + Input.GetAxis("Mouse X") * mouseSensitivity;
        tilt += input.x - Input.GetAxis("Mouse Y") * mouseSensitivity;
        tilt = Mathf.Clamp(tilt, 10, 80);

    }

    static float Axis(KeyCode negative, KeyCode positive)
    {
        return (Input.GetKey(positive) ? 1f : 0f) - (Input.GetKey(negative) ? 1f : 0f);
    }
}
