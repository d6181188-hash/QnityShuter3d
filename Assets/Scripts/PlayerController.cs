using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Налаштування руху")]
    public float moveSpeed = 6f;
    public float rotationSpeed = 14f;
    public float gravity = -20f;

    [Header("Посилання")]
    public Transform cameraTransform; // Перетягніть сюди Main Camera
    public Animator animator;

    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // 1. Ввід з клавіатури (WASD / стрілки)
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontal -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontal += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) vertical -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) vertical += 1f;
        }

        Vector3 inputDir = new Vector3(horizontal, 0f, vertical);
        float inputMagnitude = Mathf.Clamp01(inputDir.magnitude);

        // 2. Переводимо напрямок у координати камери (по горизонтальній площині)
        Vector3 moveDir = Vector3.zero;
        if (inputMagnitude > 0.05f)
        {
            if (cameraTransform != null)
            {
                Vector3 camForward = cameraTransform.forward;
                Vector3 camRight = cameraTransform.right;
                camForward.y = 0f;
                camRight.y = 0f;
                camForward.Normalize();
                camRight.Normalize();

                moveDir = (camForward * vertical + camRight * horizontal).normalized;
            }
            else
            {
                moveDir = inputDir.normalized;
            }

            controller.Move(moveDir * moveSpeed * Time.deltaTime);

            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // 3. Гравітація
        if (controller.isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // 4. Анімації
        if (animator != null)
        {
            bool isMoving = inputMagnitude > 0.05f;
            animator.SetFloat("run", inputMagnitude);
            animator.SetBool("idle", !isMoving);
        }
    }
}