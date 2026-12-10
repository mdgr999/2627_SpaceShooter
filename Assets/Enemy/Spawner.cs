using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour {

    [Header("Enemies")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject[] additionalEnemyPrefabs;

    [Header("Spawn Area")]
    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform bottomRight;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 2f;

    private void Start() {
        StartCoroutine(InstantiateCoroutine());
    }

    private IEnumerator InstantiateCoroutine() {
        while (true) { 
            yield return new WaitForSeconds(spawnInterval);

            float randX = Random.Range(
                Mathf.Min(topLeft.position.x, bottomRight.position.x),
                Mathf.Max(topLeft.position.x, bottomRight.position.x));
            float randY = Random.Range(
                Mathf.Min(topLeft.position.y, bottomRight.position.y),
                Mathf.Max(topLeft.position.y, bottomRight.position.y));

            Vector3 instantiationPosition = new Vector3(randX, randY, 0f);

            GameObject selectedEnemy = GetRandomEnemy();

            if (selectedEnemy != null) {
                Instantiate(selectedEnemy, instantiationPosition, Quaternion.identity);
            }
        }
    }

    private GameObject GetRandomEnemy() {
        int additionalCount = additionalEnemyPrefabs == null ? 0 : additionalEnemyPrefabs.Length;

        int randomIndex = Random.Range(0, additionalCount + 1);

        if (randomIndex == 0)
            return enemyPrefab;

        return additionalEnemyPrefabs[randomIndex - 1];
    }
}