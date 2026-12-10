using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Рух")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 9.5f;
    public float jumpHeight = 1.4f;
    public float gravity = -22f;
    public float airControl = 0.65f;

    [Header("Камера (FPS)")]
    public Transform cameraTransform;
    public Vector3 cameraLocalOffset = new Vector3(0f, 1.62f, 0.12f);
    public float mouseSensitivity = 0.12f;
    public float minPitch = -80f;
    public float maxPitch = 75f;
    public bool lockCursor = true;

    [Header("Анімація")]
    public Animator animator;

    CharacterController controller;
    Vector3 velocity;
    float pitch;
    bool jumpQueued;
    PlayerCombat combat;

    public bool IsGrounded { get; private set; }
    public bool IsSprinting { get; private set; }
    public bool IsMoving { get; private set; }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        combat = GetComponent<PlayerCombat>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator != null)
            animator.applyRootMotion = false;

        SetupFirstPersonCamera();
        HideSelfFromCamera();

        gameObject.tag = "Player";
        SetLayerRecursively(transform, LayerMask.NameToLayer("Player"));

        if (lockCursor)
            SetCursorLocked(true);
    }

    void SetupFirstPersonCamera()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (cameraTransform == null)
            return;

        var camCollider = cameraTransform.GetComponent<Collider>();
        if (camCollider != null)
            camCollider.enabled = false;

        cameraTransform.SetParent(transform, false);
        cameraTransform.localPosition = cameraLocalOffset;
        cameraTransform.localRotation = Quaternion.identity;
        pitch = 0f;
    }

    void HideSelfFromCamera()
    {
        foreach (var renderer in GetComponentsInChildren<Renderer>(true))
            renderer.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
    }

    void Update()
    {
        HandleCursor();
        Look();
        Move();
        UpdateAnimator();
    }

    void HandleCursor()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            SetCursorLocked(false);

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
            SetCursorLocked(true);
    }

    void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    void Look()
    {
        if (Mouse.current == null || Cursor.lockState != CursorLockMode.Locked)
            return;

        Vector2 delta = Mouse.current.delta.ReadValue();
        transform.Rotate(0f, delta.x * mouseSensitivity, 0f);

        if (cameraTransform == null)
            return;

        pitch = Mathf.Clamp(pitch - delta.y * mouseSensitivity, minPitch, maxPitch);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void Move()
    {
        float horizontal = 0f;
        float vertical = 0f;
        bool sprintHeld = false;
        bool jumpPressed = false;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontal -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontal += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) vertical -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) vertical += 1f;
            sprintHeld = Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed;
            jumpPressed = Keyboard.current.spaceKey.wasPressedThisFrame;
        }

        Vector3 input = new Vector3(horizontal, 0f, vertical);
        float inputMagnitude = Mathf.Clamp01(input.magnitude);
        IsMoving = inputMagnitude > 0.05f;

        IsGrounded = controller.isGrounded;
        if (IsGrounded && velocity.y < 0f)
            velocity.y = -2f;

        bool movingForward = vertical > 0.1f;
        IsSprinting = sprintHeld && IsMoving && movingForward && IsGrounded && (combat == null || !combat.IsReloading);

        if (jumpPressed && IsGrounded && IsSprinting)
            jumpQueued = true;

        float speed = IsSprinting ? sprintSpeed : walkSpeed;
        Vector3 wish = transform.TransformDirection(input.normalized);
        if (!IsGrounded)
            speed *= airControl;

        controller.Move(wish * speed * Time.deltaTime);

        if (jumpQueued)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (animator != null)
                animator.SetTrigger("Jump");
            jumpQueued = false;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void UpdateAnimator()
    {
        if (animator == null)
            return;

        float speedParam = 0f;
        if (IsMoving)
            speedParam = IsSprinting ? 1f : 0.5f;

        animator.SetFloat("Speed", speedParam);
        animator.SetFloat("run", speedParam);
        animator.SetBool("Sprint", IsSprinting);
        animator.SetBool("idle", !IsMoving);
        animator.SetBool("Grounded", IsGrounded);
    }

    static void SetLayerRecursively(Transform root, int layer)
    {
        if (layer < 0)
            return;

        root.gameObject.layer = layer;
        for (int i = 0; i < root.childCount; i++)
            SetLayerRecursively(root.GetChild(i), layer);
    }
}
