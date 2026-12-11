using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour {

    [Header("Health")]
    [SerializeField] private int maxHealth = 5;

    [Header("Invulnerability")]
    [SerializeField] private float invulnerabilityDuration = 1f;
    [SerializeField] private float blinkInterval = 0.1f;

    [Header("Shield")]
    [SerializeField] private int maxShield = 2;

    private int currentHealth;
    private bool isInvulnerable = false;
    private bool isDead = false;

    private int currentShield = 0;

    private SpriteRenderer spriteRenderer;
    private TwinBee playerController;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;
    public int CurrentShield => currentShield;
    public int MaxShield => maxShield;
    public bool HasShield => currentShield > 0;

    private void Awake() {
        currentHealth = maxHealth;

        spriteRenderer = GetComponent<SpriteRenderer>();
        playerController = GetComponent<TwinBee>();
    }

    public void TakeDamage(int damage) {
        if (isDead || isInvulnerable || damage <= 0)
            return;

        if (currentShield > 0) {
            currentShield--;

            Debug.Log("Shield: " + currentShield + "/" + maxShield);

            StartCoroutine(InvulnerabilityCoroutine());

            return;
        }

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

        int previousHealth = currentHealth;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);

        int recoveredHealth = currentHealth - previousHealth;

        Debug.Log("Health recovered: " + recoveredHealth);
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

        if (GameManager.Instance != null) {
            GameManager.Instance.GameOver();
        }
    }

    public void ActivateShield() {
        if (isDead)
            return;

        currentShield = maxShield;

        Debug.Log("Shield: " + currentShield + "/" + maxShield);
    }
}