using UnityEngine;

public class PlayerPowerUps : MonoBehaviour
{

    [Header("Triple Shot")]
    [SerializeField] private float tripleShotDuration = 10f;

    [Header("Rapid Fire")]
    [SerializeField] private float rapidFireDuration = 8f;
    [SerializeField] private float rapidFireMultiplier = 2f;

    [Header("Bombs")]
    [SerializeField] private int initialBombs = 3;
    [SerializeField] private int maxBombs = 5;
    [SerializeField] private int bombDamage = 3;

    private float tripleShotEndTime;
    private float rapidFireEndTime;

    private int currentBombs;

    public bool HasTripleShot => Time.time < tripleShotEndTime;

    public bool HasRapidFire => Time.time < rapidFireEndTime;

    public float TripleShotRemaining => Mathf.Max(0f, tripleShotEndTime - Time.time);

    public float RapidFireRemaining => Mathf.Max(0f, rapidFireEndTime - Time.time);

    public int CurrentBombs => currentBombs;
    public int MaxBombs => maxBombs;

    public float FireRateMultiplier => HasRapidFire ? rapidFireMultiplier : 1f;

    private void Awake() {
        currentBombs = Mathf.Clamp(initialBombs, 0, maxBombs);
    }

    public void ActivateTripleShot() {
        tripleShotEndTime = Time.time + tripleShotDuration;

        Debug.Log("TRIPLE SHOT ACTIVATED");
    }

    public void ActivateRapidFire() {
        rapidFireEndTime = Time.time + rapidFireDuration;

        Debug.Log("RAPID FIRE ACTIVATED");
    }

    public void AddBomb(int amount) {
        currentBombs = Mathf.Clamp(currentBombs + amount, 0, maxBombs);

        Debug.Log("Bombs: " + currentBombs);
    }

    public void UseBomb() {
        if (currentBombs <= 0)
            return;

        currentBombs--;

        EnemyShot[] enemyShots = FindObjectsByType<EnemyShot>(FindObjectsSortMode.None);

        foreach (EnemyShot enemyShot in enemyShots) {
            enemyShot.gameObject.SetActive(false);
            Destroy(enemyShot.gameObject);
        }

        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        foreach(Enemy enemy in enemies) {
            enemy.TakeDamage(bombDamage);
        }

        Debug.Log("BOMB USED. Remaining: " + currentBombs);
    }
}