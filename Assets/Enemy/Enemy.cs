using UnityEngine;
using System.Collections.Generic;

public class Enemy : MonoBehaviour {

    public enum MovementType {
        Straight,
        ZigZag
    }

    public enum AttackType {
        None,
        Aimed,
        Spread
    }

    [Header("Movement")]
    [SerializeField] private MovementType movementType;
    [SerializeField] private float speed = -3f;
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private float despawnMargin = 0.5f;

    [Header("ZigZag Movement")]
    [SerializeField] private float zigzagAmplitude = 2f;
    [SerializeField] private float zigzagFrequency = 2f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 1;

    [Header("Damage")]
    [SerializeField] private int contactDamage = 1;

    [Header("Attack")]
    [SerializeField] private AttackType attackType;
    [SerializeField] private GameObject enemyShotPrefab;
    [SerializeField] private float fireInterval = 2f;

    [Header("Spread Attack")]
    [SerializeField] private int projectileCount = 3;
    [SerializeField] private float spreadAngle = 30f;

    [Header("Power Up Drops")]
    [Range(0f, 1f)]
    [SerializeField] private float dropChance = 0.15f;
    [SerializeField] private GameObject[] powerUpPrefabs;

    [Header("Score")]
    [SerializeField] private int scoreValue = 100;

    private Camera mainCamera;

    private int currentHealth;
    private bool isDead = false;

    private float initialX;
    private float movementTime;
    private float nextFireTime;
    
    private PlayerHealth player;

    private void Awake() {
        currentHealth = maxHealth;
    }

    private void Start() {
        initialX = transform.position.x;

        mainCamera = Camera.main;

        player = FindFirstObjectByType<PlayerHealth>();

        nextFireTime = Time.time + fireInterval;

        Destroy(gameObject, lifeTime);
    }

    private void Update() {
        if (GameManager.Instance != null) {
            if (!GameManager.Instance.IsPlaying)
                return;
        }

        if (isDead)
            return;

        MoveEnemy();

        if (IsBelowScreen()) {
            isDead = true;
            Destroy(gameObject);
            return;
        }

        HandleAttack();
    }

    private void MoveEnemy() {
        movementTime += Time.deltaTime;

        Vector3 position = transform.position;

        position.y -= Mathf.Abs(speed) * Time.deltaTime;

        if (movementType == MovementType.ZigZag) {
            position.x = initialX + Mathf.Sin(movementTime * zigzagFrequency) * zigzagAmplitude;
        }

        transform.position = position;
    }

    private bool IsBelowScreen() {
        if (mainCamera == null)
            return false;

        float bottomLimit = mainCamera.transform.position.y - mainCamera.orthographicSize - despawnMargin;

        return transform.position.y < bottomLimit;
    }

    private bool IsOnScreen() {
        if (mainCamera == null)
            return false;

        Vector3 viewportPosition = mainCamera.WorldToViewportPoint(transform.position);

        return viewportPosition.x >= 0f &&
               viewportPosition.x <= 1f &&
               viewportPosition.y >= 0f &&
               viewportPosition.y >= -1f &&
               viewportPosition.z > 0f;
    }

    private void HandleAttack() {
        if (attackType == AttackType.None || enemyShotPrefab == null || player == null || player.IsDead) {
            return;
        }

        if (Time.time < nextFireTime) {
            return;
        }

        if (!IsOnScreen())
            return;

        switch (attackType) {
            case AttackType.Aimed:
                FireAimedShot();
                break;

            case AttackType.Spread:
                FireSpreadShot();
                break;
        }

        nextFireTime = Time.time + fireInterval;
    }

    private void FireAimedShot() {
        Vector2 direction = (player.transform.position - transform.position).normalized;

        SpawnProjectile(direction);
    }

    private void FireSpreadShot () {
        int count = Mathf.Max(projectileCount, 1);

        for (int i = 0; i < count; i++) {
            float angle = count == 1 ? 0f : Mathf.Lerp(-spreadAngle / 2f, spreadAngle / 2f, (float)i / (count - 1));
        
            Vector2 direction = Quaternion.Euler(0f, 0f, angle) * Vector2.down;

            SpawnProjectile(direction);
        }
    }

    private void SpawnProjectile(Vector2 direction){
        GameObject projectile = Instantiate(enemyShotPrefab, transform.position, Quaternion.identity);

        EnemyShot enemyShot = projectile.GetComponent<EnemyShot>();

        if(enemyShot != null) {
            enemyShot.Initialize(direction);
        }
    }

    public void TakeDamage(int damage) {
        if (isDead || damage <= 0)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0) {
            if (GameManager.Instance != null) {
                GameManager.Instance.AddScore(scoreValue);
            }

            DropPowerUp();
            Die();
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (isDead)
            return;

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null && !playerHealth.IsDead) {
            playerHealth.TakeDamage(contactDamage);

            Die();
        }
    }

    private void Die() {
        if (isDead)
            return;
        isDead = true;

        Destroy(gameObject);
    }

    private void DropPowerUp() {
        if (powerUpPrefabs == null || powerUpPrefabs.Length == 0) {
            return;
        }

        if (!IsOnScreen())
            return;

        if (Random.value >= dropChance)
            return;

        if (player == null || player.IsDead)
            return;

        PlayerPowerUps playerPowerUps = player.GetComponent<PlayerPowerUps>();

        if (playerPowerUps == null)
            return;

        List<GameObject> availablePowerUps = new List<GameObject>();

        foreach (GameObject prefab in powerUpPrefabs) {
            if (prefab == null)
                continue;

            PowerUp powerUp = prefab.GetComponent<PowerUp>();

            if (powerUp == null)
                continue;

            if (powerUp.CanSpawn(player, playerPowerUps)) {
                availablePowerUps.Add(prefab);
            }
        }

        if (availablePowerUps.Count == 0)
            return;

        int randomIndex = Random.Range(0, availablePowerUps.Count);

        Instantiate(
            availablePowerUps[randomIndex],
            transform.position,
            Quaternion.identity
        );
    }
}