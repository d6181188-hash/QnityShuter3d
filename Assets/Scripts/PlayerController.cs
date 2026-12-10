using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Налаштування руху")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    [Header("Налаштування камери (Огляд мишкою)")]
    public Transform cameraTransform;
    public float mouseSensitivity = 2f;
    private float xRotation = 0f;

    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isDead = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        // Приховуємо та блокуємо курсор у центрі екрана
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Автоматичний пошук камери всередині персонажа, якщо не вказана вручну
        if (cameraTransform == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null) cameraTransform = cam.transform;
        }
    }

    void Update()
    {
        if (isDead) return;

        HandleCameraLook();
        HandleMovementAndJump();
        HandleActions();
    }

    private void HandleCameraLook()
    {
        if (cameraTransform == null) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Обертання камери вгору-вниз
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -75f, 75f);
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Обертання самого персонажа вліво-вправо
        transform.Rotate(Vector3.up * mouseX);
    }

    private void HandleMovementAndJump()
    {
        // Перевірка, чи персонаж на землі
        isGrounded = controller.isGrounded;
        animator.SetBool("IsGrounded", isGrounded);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Отримання вводу з клавіатури (WASD / Стрілки)
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        bool isMoving = move.magnitude > 0.1f;
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && isMoving;

        // Вибір швидкості та передача параметра Speed в Animator
        float currentSpeed = isRunning ? runSpeed : (isMoving ? walkSpeed : 0f);
        controller.Move(move.normalized * currentSpeed * Time.deltaTime);

        // Плавна зміна параметра Speed для переходів idle -> walk -> run
        animator.SetFloat("Speed", currentSpeed, 0.1f, Time.deltaTime);

        // Стрибок (Пробіл)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            animator.SetTrigger("Jump");
        }

        // Застосування гравітації
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleActions()
    {
        // Стрільба (Ліва кнопка миші)
        bool isFiring = Input.GetMouseButton(0);
        animator.SetBool("IsFiring", isFiring);

        // Тестова смерть на клавішу K (можна викликати метод Die() при отриманні шкоди)
        if (Input.GetKeyDown(KeyCode.K))
        {
            Die();
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        animator.SetTrigger("Death");

        // Розблокувати курсор після смерті
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}