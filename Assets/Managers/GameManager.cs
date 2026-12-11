using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour {
    
    public static GameManager Instance { get; private set; }

    private int score;
    private int highScore;
    private int currentWave;
    private bool isGameOver;
    private bool isBetweenWaves;

    public int Score => score;
    public int HighScore => highScore;
    public int CurrentWave => currentWave;
    public bool IsGameOver => isGameOver;
    public bool IsBetweenWaves => isBetweenWaves;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Time.timeScale = 1f;

        score = 0;
        currentWave = 0;
        isGameOver = false;

        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    private void Update() {
        if (isGameOver && Keyboard.current != null) {
            if (Keyboard.current.rKey.wasPressedThisFrame) {
                RestartGame();
            }
        }
    }

    public void AddScore(int amount) {
        if (isGameOver || amount <= 0)
            return;

        score += amount;

        if (score > highScore) {
            highScore = score;

            PlayerPrefs.SetInt("HighScore", highScore);
        }

        Debug.Log("Score: " + score + " | High Score: " + highScore);
    }

    public void StartWave(int wave) {
        if (isGameOver)
            return;

        currentWave = wave;
        isBetweenWaves = false;

        Debug.Log("WAVE " + currentWave);
    }

    public void CompleteWave() {
        if (isGameOver || isBetweenWaves)
            return;

        isBetweenWaves = true;

        int bonus = currentWave * 500;

        AddScore(bonus);

        Debug.Log("WAVE " + currentWave + " COMPLETE. Bonus: " + bonus);
    }

    public void GameOver() {
        if (isGameOver)
            return;

        isGameOver = true;

        PlayerPrefs.Save();

        Debug.Log("GAME OVER. Final Score: " + score);
        Debug.Log("Press R to restart");

        Time.timeScale = 0f;
    }

    public void RestartGame() {
        PlayerPrefs.Save();

        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnApplicationQuit() {
        PlayerPrefs.Save();
    }

    private void OnDestroy() {
        if (Instance == this) {
            Instance = null;
        }
    }
}