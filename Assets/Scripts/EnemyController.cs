using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public int maxHP = 100;
    public int HP;
    public float attackInterval = 5f;
    private float attackTimer;
    public GameStateManager gameState;

    [Header("VFX / Audio")]
    public Animator animator;

    void Awake()
    {
        HP = maxHP;
    }

    void Start()
    {
        attackTimer = attackInterval;
    }

    void Update()
    {
        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            StartCoroutine(AttackRoutine());
            attackTimer = attackInterval;
        }
    }

    public IEnumerator AttackRoutine()
    {
        // Placeholder attack: play animation, wait, then apply effect
        if (animator != null) animator.SetTrigger("Attack");
        // Example: deal damage to player (player not implemented in MVP)
        yield return new WaitForSeconds(0.4f);
        // TODO: integrate with player HP system if present
    }

    public void TakeDamage(int amount)
    {
        HP -= amount;
        // Play hit reaction
        if (animator != null) animator.SetTrigger("Hit");
        if (HP <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Play death VFX/animation
        if (animator != null) animator.SetTrigger("Die");
        // Notify GameStateManager
        if (gameState != null)
        {
            gameState.EndEncounter(true);
        }
        // Optionally destroy after delay
        Destroy(gameObject, 1.0f);
    }

    // Reset enemy to initial state for new encounter
    public void ResetEnemy()
    {
        HP = maxHP;
        attackTimer = attackInterval;
        // Reset animations/state if needed
    }
}
