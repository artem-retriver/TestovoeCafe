using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [SerializeField] private float mouseXSensitivity = 100f;
    [SerializeField] private Transform playerBody;

    private float _xRotation;
        
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
        
    private void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseXSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseXSensitivity * Time.deltaTime;

        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }
}