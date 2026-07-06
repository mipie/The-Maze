using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : MonoBehaviour
{
     [Header("Configuration Movement")]
     public float runSpeed = 5f;
     public float gravity = -9.81f;
     public float jumpHeight = 1.5f;
     public float walkSpeed = 2f;
     
     [Header("Action Input")]
     public InputActionReference moveAction;
     public InputActionReference jumpAction;
     
     private CharacterController _controller;
     private CameraMovement _cameraMovement;
     private Vector3 _playerVelocity;
     private bool _isGrounded;
    
     private void Awake()
     {
         _controller = gameObject.GetComponent<CharacterController>();
         _cameraMovement = gameObject.GetComponent<CameraMovement>();
         
     }

    // Update is called once per frame
    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (_cameraMovement.canMove)
            {
                _cameraMovement.DisableController();
            }
            else
            {
                _cameraMovement.EnableController();    
            }
        }
        if (_cameraMovement.canMove)
        {
            Move();
        }
    }

    private void Move()
    {
        _isGrounded = _controller.isGrounded;
        if (_isGrounded && _playerVelocity.y < 0f)
        {
            _playerVelocity.y = -1f;
        }
        
        // Read Input
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        Vector3 move = transform.right * input.x + transform.forward * input.y;
        move = Vector3.ClampMagnitude(move, 1.0f);
        
        // Jump
        if (jumpAction.action.triggered && _isGrounded)
        {
            // v² = v₀² + 2a·Δy La velocity = vitesse initial exposant 2
            _playerVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        
        // Apply gravity
        _playerVelocity.y += gravity * Time.deltaTime;
            
        // Combine horizontal and vertical movement
        Vector3 finalMove = (GetSpeed() * Time.deltaTime * move) + (_playerVelocity.y * Time.deltaTime * Vector3.up);
        
        _controller.Move(finalMove);
    }

    private float GetSpeed()
    {
        if (Keyboard.current.shiftKey.isPressed)
        {
            return runSpeed;
        }
        
        return walkSpeed;
        
    }
}
