using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour {

    [Header("Health")]
    [SerializeField] private int maxHealth = 5;

    [Header("Invulnerability")]
    [SerializeField] private float invulnerabilityDuration = 1f;
    [SerializeField] private float blinkInterval = 0.1f;

    private int currentHealth;
    private bool isInvulnerable = false;
    private bool isDead = false;

    private SpriteRenderer spriteRenderer;
    private TwinBee playerController;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Awake() {
        currentHealth = maxHealth;

        spriteRenderer = GetComponent<SpriteRenderer>();
        playerController = GetComponent<TwinBee>();
    }

    public void TakeDamage(int damage) {
        if (isDead || isInvulnerable || damage <= 0)
            return;

        currentHealth = Mathf.Max(currentHealth - damage, 0);

        Debug.Log("Player Health: " + currentHealth + "/" + maxHealth);

        if(currentHealth <= 0) {
            Die();
        } else {
            StartCoroutine(InvulnerabilityCoroutine());
        }
    }

    public void Heal(int amount) {
        if (isDead || amount <= 0)
            return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);

        Debug.Log("PlayerHealth: " + currentHealth + "/" + maxHealth);
    }

    private IEnumerator InvulnerabilityCoroutine() {
        isInvulnerable = true;

        float elapsedTime = 0f;
        float interval = Mathf.Max(blinkInterval, 0.01f);

        while (elapsedTime < invulnerabilityDuration) {
            if (spriteRenderer != null) {
                spriteRenderer.enabled = !spriteRenderer.enabled;
            }

            yield return new WaitForSeconds(interval);

            elapsedTime += interval;
        }

        if (spriteRenderer != null) {
            spriteRenderer.enabled = true;
        }

        isInvulnerable = false;
    }

    private void Die() {
        isDead = true;

        if (playerController != null) {
            playerController.enabled = false;
        }

        if (spriteRenderer != null) {
            spriteRenderer.enabled = false;
        }

        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();

        foreach (Collider2D playerCollider in colliders) {
            playerCollider.enabled = false;
        }

        Debug.Log("GAME OVER");
    }
}