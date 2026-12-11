using UnityEngine;

public class PowerUp : MonoBehaviour {
    
    public enum PowerUpType {
        Health,
        Shield,
        TripleShot,
        RapidFire,
        ExtraBomb
    }

    [Header("Power Up")]
    [SerializeField] private PowerUpType powerUpType;
    [SerializeField] private int amount = 1;

    [Header("Movement")]
    [SerializeField] private float fallSpeed = 1.5f;
    [SerializeField] private float lifeTime = 10f;

    private bool collected = false;

    public PowerUpType Type => powerUpType;

    private void Start() {
        Destroy(gameObject, lifeTime);
    }

    private void Update() {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (collected)
            return;

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null || playerHealth.IsDead)
            return;

        PlayerPowerUps playerPowerUps = playerHealth.GetComponent<PlayerPowerUps>();

        if (playerPowerUps == null)
            return;

        collected = true;

        switch (powerUpType) {
            case PowerUpType.Health:
                playerHealth.Heal(amount);
                break;

            case PowerUpType.Shield:
                playerHealth.ActivateShield();
                break;

            case PowerUpType.TripleShot:
                playerPowerUps.ActivateTripleShot();
                break;

            case PowerUpType.RapidFire:
                playerPowerUps.ActivateRapidFire();
                break;

            case PowerUpType.ExtraBomb:
                playerPowerUps.AddBomb(amount);
                break;
        }

        Debug.Log("Power-up collected: " + powerUpType);

        Destroy(gameObject);
    }

    public bool CanSpawn(PlayerHealth playerHealth, PlayerPowerUps playerPowerUps) {
        switch (powerUpType) {
            case PowerUpType.Health:
                return playerHealth.CurrentHealth < playerHealth.MaxHealth;
           
            case PowerUpType.ExtraBomb:
                return playerPowerUps.CurrentBombs < playerPowerUps.MaxBombs;

            default:
                return true;
        }
    }
}