using UnityEngine;
using UnityEngine.InputSystem;

public class PCPlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;
    public float gravity = -9.81f;

    [Header("Jump")]
    public float jumpHeight = 1.2f;

    [Header("Crouch")]
    public float crouchHeight = 1.0f;
    public float normalHeight = 2.0f;
    public float crouchSpeed = 3f;

    [Header("Look")]
    public float mouseSensitivity = 0.15f;

    private CharacterController controller;
    private Camera playerCamera;

    private float verticalVelocity;
    private float xRotation = 0f;

    private bool isCrouching = false;

    private float normalCameraHeight;
    private float crouchCameraHeight;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerCamera = GetComponentInChildren<Camera>();

        // Save original values
        normalHeight = controller.height;
        normalCameraHeight = playerCamera.transform.localPosition.y;

        crouchCameraHeight = normalCameraHeight - 0.5f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Move();
        Look();
        HandleCrouch();
    }

    void Move()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current.wKey.isPressed)
            input.y += 1;

        if (Keyboard.current.sKey.isPressed)
            input.y -= 1;

        if (Keyboard.current.aKey.isPressed)
            input.x -= 1;

        if (Keyboard.current.dKey.isPressed)
            input.x += 1;

        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 move =
            transform.right * input.x +
            transform.forward * input.y;

        // Sprint
        float currentSpeed = moveSpeed;

        if (Keyboard.current.leftShiftKey.isPressed && !isCrouching)
        {
            currentSpeed = sprintSpeed;
        }

        // Ground
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        // Jump
        if (Keyboard.current.spaceKey.wasPressedThisFrame &&
            controller.isGrounded &&
            !isCrouching)
        {
            verticalVelocity = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );
        }

        // Gravity
        verticalVelocity += gravity * Time.deltaTime;

        move.y = verticalVelocity;

        controller.Move(
            move * currentSpeed * Time.deltaTime
        );
    }

    void HandleCrouch()
    {
        bool crouchPressed =
            Keyboard.current.leftCtrlKey.isPressed;

        if (crouchPressed)
        {
            isCrouching = true;
        }
        else
        {
            isCrouching = false;
        }

        // Target height
        float targetHeight = isCrouching
            ? crouchHeight
            : normalHeight;

        controller.height = Mathf.Lerp(
            controller.height,
            targetHeight,
            crouchSpeed * Time.deltaTime
        );

        // Move camera down while crouching
        float targetCameraY = isCrouching
            ? crouchCameraHeight
            : normalCameraHeight;

        Vector3 cameraPosition =
            playerCamera.transform.localPosition;

        cameraPosition.y = Mathf.Lerp(
            cameraPosition.y,
            targetCameraY,
            crouchSpeed * Time.deltaTime
        );

        playerCamera.transform.localPosition =
            cameraPosition;
    }

    void Look()
    {
        if (Mouse.current == null)
            return;

        Vector2 mouseInput =
            Mouse.current.delta.ReadValue();

        float mouseX =
            mouseInput.x * mouseSensitivity;

        float mouseY =
            mouseInput.y * mouseSensitivity;

        xRotation -= mouseY;

        xRotation = Mathf.Clamp(
            xRotation,
            -80f,
            80f
        );

        playerCamera.transform.localRotation =
            Quaternion.Euler(
                xRotation,
                0f,
                0f
            );

        transform.Rotate(
            Vector3.up * mouseX
        );
    }
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.collider.attachedRigidbody;

        if (rb == null)
            return;

        if (rb.isKinematic)
            return;

        Vector3 pushDirection = new Vector3(
            hit.moveDirection.x,
            0f,
            hit.moveDirection.z
        );

        if (pushDirection.sqrMagnitude < 0.01f)
            return;

        rb.AddForce(
            pushDirection.normalized * 2f,
            ForceMode.Impulse
        );
    }
}