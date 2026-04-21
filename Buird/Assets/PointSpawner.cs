using UnityEngine;

public class PointSpawner : MonoBehaviour
{
    [SerializeField] private GameObject pointPrefab;
    [SerializeField] private GameObject Player;
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private float spawnX = 12f;
    [SerializeField] private float minY = -1f;
    [SerializeField] private float maxY = 1f;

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
            SpawnPoint();
        }
    }

    private void SpawnPoint()
    {
        float y = ReplayManager.Instance.Rng.Range(minY, maxY);
        Vector3 spawnPos = new Vector3(Player.transform.position.x + spawnX, y, 0f);

        GameObject go = Instantiate(pointPrefab, spawnPos, Quaternion.identity);
        if (go.TryGetComponent(out PointItem item))
        {
            item.GetInfoPlayer(Player.transform);
        }
    }
}