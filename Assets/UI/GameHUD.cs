using UnityEngine;
using TMPro;

public class GameHUD : MonoBehaviour {

    [Header("Player References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerPowerUps playerPowerUps;

    [Header("Score and Wave")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text waveText;

    [Header("Player Status")]
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text shieldText;
    [SerializeField] private TMP_Text bombsText;

    [Header("Temporary Power Ups")]
    [SerializeField] private TMP_Text tripleShotText;
    [SerializeField] private TMP_Text rapidFireText;

    [Header("Wave Messages")]
    [SerializeField] private TMP_Text waveMessageText;
    [SerializeField] private float waveMessageDuration = 2f;

    private int lastWave = -1;
    private float waveMessageEndTime;

    private void Update() {
        if (GameManager.Instance == null)
            return;

        UpdateScore();
        UpdatePlayerStatus();
        UpdatePowerUps();
        UpdateWaveMessage();
    }

    private void UpdateScore() {
        GameManager manager = GameManager.Instance;

        scoreText.text = "SCORE: " + manager.Score.ToString("D6");

        highScoreText.text = "HI-SCORE: " + manager.HighScore.ToString("D6");

        waveText.text = "WAVE " + manager.CurrentWave.ToString("D2");
    }

    private void UpdatePlayerStatus() {
        healthText.text = "HULL: " + playerHealth.CurrentHealth + "/" + playerHealth.MaxHealth;

        shieldText.text = "SHIELD: " + playerHealth.CurrentShield + "/" + playerHealth.MaxShield;

        bombsText.text = "BOMBS: " + playerPowerUps.CurrentBombs + "/" + playerPowerUps.MaxBombs;
    }

    private void UpdatePowerUps() {
        if (playerPowerUps.HasTripleShot) {
            tripleShotText.text = "TRIPLE SHOT: " + playerPowerUps.TripleShotRemaining.ToString("F1") + "s";
            tripleShotText.alpha = 1f;
        } else {
            tripleShotText.text = "TRIPLE SHOT: OFF";
            tripleShotText.alpha = 0.4f;
        }

        if (playerPowerUps.HasRapidFire) {
            rapidFireText.text = "RAPID FIRE: " + playerPowerUps.RapidFireRemaining.ToString("F1") + "s";
            rapidFireText.alpha = 1f;
        } else {
            rapidFireText.text = "RAPID FIRE: OFF";
            rapidFireText.alpha = 0.4f;
        }
    }

    private void UpdateWaveMessage() {
        GameManager manager = GameManager.Instance;

        if (manager.IsGameOver) {
            waveMessageText.text = "";
            return;
        }

        if (manager.CurrentWave == 0) {
            waveMessageText.text = "GET READY!";
            return;
        }

        if (manager.CurrentWave != lastWave) {
            lastWave = manager.CurrentWave;

            waveMessageEndTime = Time.time + waveMessageDuration;
        }

        if (manager.IsBetweenWaves) {
            waveMessageText.text = "WAVE COMPLETE!\n+" + (manager.CurrentWave * 500) + " POINTS";
            return;
        }

        if (Time.time < waveMessageEndTime) {
            waveMessageText.text = "WAVE " + manager.CurrentWave.ToString("D2");
        } else {
            waveMessageText.text = "";
        }
    }
}