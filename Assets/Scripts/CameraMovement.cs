using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    public Transform cameraTransform;
    public float mouseSensitivity = 0.5f;
    public float maxLookAngle = 85f;
    private float _rotationX = 0f;
    public bool canMove;
    
    [Header("Action Input")]
    public InputActionReference lookAction;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        canMove = true;
    }

    private void Update()
    {
        if (canMove)
        {
            Look();
        }
        
    }

    private void Look()
    {
        Vector2 input = lookAction.action.ReadValue<Vector2>();
        
        float mouseX = input.x * mouseSensitivity;
        float mouseY = input.y * mouseSensitivity;
        
        transform.Rotate(0f, mouseX, 0f);
        _rotationX -= mouseY;
        _rotationX = Mathf.Clamp(_rotationX, -maxLookAngle, maxLookAngle);
        cameraTransform.localRotation = Quaternion.Euler(_rotationX, 0f, 0f);
    }

    public void DisableController()
    {
        canMove = false;
        lookAction.action.Disable();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    
    public void EnableController()
    {
        canMove = true;
        lookAction.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
