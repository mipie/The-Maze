using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CharacterMovement : MonoBehaviour
{
     [Header("Configuration Movement")]
     public float runSpeed = 5f;
     public float gravity = -9.81f;
     public float jumpHeight = 1.0f;
     public float walkSpeed = 2f;
     
     [Header("Action Input")]
     public InputActionReference moveAction;
     public InputActionReference jumpAction;
     
     [Header("Stamina Configuration")]
     public Image staminaBar;
     public float currentStamina, maxStamina;
     public float runCost;
     public float chargeRate;
     private Coroutine _recharge;
     
     
     private CharacterController _controller;
     private CameraMovement _cameraMovement;
     private Vector3 _playerVelocity;
     private bool _isGrounded;
     public int nbrCollectibles;
    
     private void Awake()
     {
         _controller = gameObject.GetComponent<CharacterController>();
         _cameraMovement = gameObject.GetComponent<CameraMovement>();
         staminaBar = UIManager.Instance.staminaBar;
         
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

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger hit: " + other.gameObject.tag);
        if (other.gameObject.CompareTag("Portal"))
        {
            PlayerPrefs.SetFloat("TimeRemaining", UIManager.Instance.timer);
            SceneManager.LoadScene("WinMenu");
        }

        if (!other.gameObject.CompareTag("Collectible")) return;
        
        nbrCollectibles += 1;
        Destroy(other.gameObject);
        PlayerPrefs.SetInt("Collectibles", nbrCollectibles);
        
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
        if (!Keyboard.current.shiftKey.isPressed) return walkSpeed;
        
        currentStamina -= Time.deltaTime * runCost;
        if (currentStamina < 0)
        {
            currentStamina = 0;
            return walkSpeed;
        }
        staminaBar.fillAmount = currentStamina / maxStamina;
        if (_recharge != null) StopCoroutine(_recharge);
        _recharge = StartCoroutine(RechargeStamina());
        return runSpeed;
    }

    private IEnumerator RechargeStamina()
    {
        yield return new WaitForSeconds(1f);

        while (currentStamina < maxStamina)
        {
            currentStamina += chargeRate / 10f;
            if (currentStamina > maxStamina) currentStamina = maxStamina;
            staminaBar.fillAmount = Mathf.Clamp01(currentStamina / maxStamina); 
            yield return new WaitForSeconds(1f);
        }
    }
}
