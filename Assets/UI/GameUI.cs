using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GameUI : MonoBehaviour {

    [Header("Panels")]
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Game Over Information")]
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text finalWaveText;
    [SerializeField] private TMP_Text finalHighScoreText;

    [Header("Player")]
    [SerializeField] private GameObject player;

    private GameManager manager;
    private bool showingControls;

    private void Start() {
        manager = GameManager.Instance;

        if (manager == null) {
            Debug.LogError("GameManager not found.");
            enabled = false;
            return;
        }

        showingControls = false;

        RefreshPanels();
    }

    private void Update() {
        HandlePauseInput();
        RefreshPanels();
    }

    private void HandlePauseInput() {
        if (Keyboard.current == null)
            return;

        if (!Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (manager.IsGameOver)
            return;

        if (manager.IsInMainMenu) {
            if (showingControls)
                HideControls();

            return;
        }

        if (manager.IsPaused) {
            ResumeGame();
        } else {
            PauseGame();
        }
    }

    private void RefreshPanels() {
        bool inMainMenu = manager.IsInMainMenu;
        bool gameOver = manager.IsGameOver;
        bool paused = manager.IsPaused;

        mainMenuPanel.SetActive(inMainMenu && !showingControls);

        controlsPanel.SetActive(inMainMenu && showingControls);

        hud.SetActive(!inMainMenu);

        pausePanel.SetActive(paused && !gameOver && !inMainMenu);

        gameOverPanel.SetActive(gameOver);

        if (player != null) {
            player.SetActive(!inMainMenu);
        }

        if (gameOver) {
            UpdateGameOverInformation();
        }
    }

    private void UpdateGameOverInformation() {
        finalScoreText.text = "FINAL SCORE: " + manager.Score.ToString("D6");

        finalWaveText.text = "WAVE REACHED: " + manager.CurrentWave.ToString("D2");

        finalHighScoreText.text = "HI-SCORE: " + manager.HighScore.ToString("D6");
    }

    public void StartGame() {
        showingControls = false;

        manager.StartGame();

        RefreshPanels();
    }

    public void PauseGame() {
        manager.PauseGame();

        RefreshPanels();
    }

    public void ResumeGame() {
        manager.ResumeGame();

        RefreshPanels();
    }

    public void RestartGame() {
        manager.RestartGame();
    }

    public void ReturnToMainMenu() {
        manager.ReturnToMainMenu();
    }

    public void ShowControls() {
        showingControls = true;

        RefreshPanels();
    }

    public void HideControls() {
        showingControls = false;

        RefreshPanels();
    }

    public void QuitGame() {
        manager.QuitGame();
    }
}