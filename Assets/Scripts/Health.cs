using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public float Current { get; private set; }
    public bool IsDead { get; private set; }

    Animator animator;

    void Awake()
    {
        Current = maxHealth;
        animator = GetComponentInChildren<Animator>();
    }

    public void TakeDamage(float amount)
    {
        if (IsDead)
            return;

        Current -= amount;
        if (Current <= 0f)
            Die();
    }

    void Die()
    {
        IsDead = true;
        Current = 0f;

        if (animator != null)
            animator.SetTrigger("Die");

        var ai = GetComponent<EnemyAI>();
        if (ai != null)
            ai.enabled = false;

        var cc = GetComponent<CharacterController>();
        if (cc != null)
            cc.enabled = false;

        Destroy(gameObject, 3.5f);
    }
}
