using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject Player;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float spawnX = 12f;
    [SerializeField] private float minSpawnY = -3.5f;
    [SerializeField] private float maxSpawnY = -2f;

    public float Timer
    {
        get => timer;
        set => timer = value;
    }

    private float timer;

    private void FixedUpdate()
    {
        if (GameManager.Instance.IsGameOver) return;
        if (ReplayManager.Instance == null || ReplayManager.Instance.Rng == null) return;

        timer += Time.fixedDeltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        float y = ReplayManager.Instance.Rng.Range(minSpawnY, maxSpawnY);
        Vector3 spawnPos = new Vector3(Player.transform.position.x + spawnX, y, 0f);
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}