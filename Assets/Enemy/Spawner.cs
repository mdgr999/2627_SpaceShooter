using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Spawner : MonoBehaviour {

    [Header("Enemies")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject[] additionalEnemyPrefabs;

    [Header("Spawn Area")]
    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform bottomRight;
    [SerializeField] private float spawnMargin = 0.7f;

    [Header("Wave Settings")]
    [SerializeField] private int initialEnemyCount = 8;
    [SerializeField] private int enemiesPerWave = 4;
    [SerializeField] private int maxEnemiesPerWave = 60;

    [SerializeField] private float spawnInterval = 1.8f;
    [SerializeField] private float intervalReduction = 0.2f;
    [SerializeField] private float minimumSpawnInterval = 0.5f;
    [SerializeField] private float timeBetweenWaves = 3f;
    [SerializeField] private float initialDelay = 2f;

    private int currentWave = 0;

    private Camera mainCamera;

    private List<GameObject> activeEnemies = new List<GameObject>();

    private void Start() {
        mainCamera = Camera.main;
        StartCoroutine(WaveCoroutine());
    }

    private IEnumerator WaveCoroutine() {
        yield return new WaitForSeconds(initialDelay);

        while (!IsGameOver()) {
            currentWave++;

            if (GameManager.Instance != null) {
                GameManager.Instance.StartWave(currentWave);
            }

            int enemyCount = Mathf.Min(initialEnemyCount + (currentWave - 1) * enemiesPerWave, maxEnemiesPerWave);

            float currentInterval = Mathf.Max(minimumSpawnInterval, spawnInterval - (currentWave - 1) * intervalReduction);

            for (int i = 0; i < enemyCount; i++) {
                if (IsGameOver())
                    yield break;

                SpawnEnemy();

                if (i < enemyCount - 1) {
                    yield return new WaitForSeconds(currentInterval);
                }
            }

            while (activeEnemies.Count > 0) {
                if (IsGameOver())
                    yield break;

                activeEnemies.RemoveAll(enemy => enemy == null);

                yield return null;
            }

            if (IsGameOver())
                yield break;

            ClearEnemyShots();

            if (GameManager.Instance != null) {
                GameManager.Instance.CompleteWave();
            }

            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    private void SpawnEnemy() {
        GameObject selectedEnemy = GetRandomEnemy();

        if (selectedEnemy == null)
            return;

        Vector3 spawnPosition = GetSpawnPosition();

        GameObject newEnemy = Instantiate(
            selectedEnemy,
            spawnPosition,
            Quaternion.identity
        );

        activeEnemies.Add(newEnemy);
    }

    private Vector3 GetSpawnPosition() {
        float minX = Mathf.Min(topLeft.position.x, bottomRight.position.x);
        float maxX = Mathf.Max(topLeft.position.x,bottomRight.position.x);

        float spawnY = Mathf.Max(topLeft.position.y, bottomRight.position.y);

        if (mainCamera != null) {
            float halfWidth = mainCamera.orthographicSize * mainCamera.aspect;

            float cameraX = mainCamera.transform.position.x;
            float cameraMinX = cameraX - halfWidth + spawnMargin;
            float cameraMaxX = cameraX + halfWidth - spawnMargin;

            if (cameraMinX <= cameraMaxX) {
                minX = Mathf.Max(minX, cameraMinX);
                maxX = Mathf.Max(maxX, cameraMaxX);

                if (minX > maxX) {
                    minX = cameraMinX;
                    maxX = cameraMaxX;
                }
            } else {
                minX = cameraX;
                maxX = cameraX;
            }

            spawnY = mainCamera.transform.position.y + mainCamera.orthographicSize + spawnMargin;
        }

        return new Vector3(Random.Range(minX, maxX), spawnY, 0f);
    }

    private GameObject GetRandomEnemy() {
        List<GameObject> availableEnemies = new List<GameObject>();

        if (enemyPrefab != null) {
            availableEnemies.Add(enemyPrefab);
        }

        if (additionalEnemyPrefabs != null) {
            int unlockedEnemies = Mathf.Min(currentWave - 1, additionalEnemyPrefabs.Length);

            for (int i = 0; i < unlockedEnemies; i++) {
                if (additionalEnemyPrefabs[i] != null) {
                    availableEnemies.Add(additionalEnemyPrefabs[i]);
                }
            }
        }

        if (availableEnemies.Count == 0)
            return null;

        int randomIndex = Random.Range(0, availableEnemies.Count);

        return availableEnemies[randomIndex];
    }

    private void ClearEnemyShots() {
        EnemyShot[] enemyShots = FindObjectsByType<EnemyShot>(FindObjectsSortMode.None);

        foreach (EnemyShot enemyShot in enemyShots) {
            enemyShot.gameObject.SetActive(false);

            Destroy(enemyShot.gameObject);
        }
    }

    private bool IsGameOver() {
        return GameManager.Instance != null && GameManager.Instance.IsGameOver;
    }
}