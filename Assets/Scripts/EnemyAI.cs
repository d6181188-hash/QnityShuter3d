using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyAI : MonoBehaviour
{
    public float moveSpeed = 3.4f;
    public float gravity = -20f;
    public float detectRange = 55f;
    public float stopDistance = 2.2f;

    Transform player;
    CharacterController controller;
    Animator animator;
    Health health;
    Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        health = GetComponent<Health>();

        var playerGo = GameObject.FindGameObjectWithTag("Player");
        if (playerGo != null)
            player = playerGo.transform;

        if (animator != null)
            animator.applyRootMotion = false;
    }

    void Update()
    {
        if (health != null && health.IsDead)
            return;

        if (player == null)
            return;

        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;
        bool chasing = distance < detectRange && distance > stopDistance;

        if (chasing)
        {
            Vector3 dir = toPlayer.normalized;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 8f * Time.deltaTime);
            controller.Move(dir * moveSpeed * Time.deltaTime);
        }
        else if (distance <= stopDistance && toPlayer.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toPlayer.normalized), 8f * Time.deltaTime);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        if (animator != null)
        {
            animator.SetFloat("Speed", chasing ? 0.5f : 0f);
            animator.SetFloat("run", chasing ? 0.5f : 0f);
            animator.SetBool("Sprint", false);
            animator.SetBool("idle", !chasing);
            animator.SetBool("Grounded", controller.isGrounded);
        }
    }
}
