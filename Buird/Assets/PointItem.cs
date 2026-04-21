using UnityEngine;

public class PointItem : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float magnetRadius = 2.5f;
    [SerializeField] private float magnetSpeed = 8f;
    [SerializeField] private int scoreValue = 1;

    [SerializeField] private Transform player;
    public bool MagnetActive
    {
        get => magnetActive;
        set => magnetActive = value;
    }

    private bool magnetActive;

    private void FixedUpdate()
    {
        if (GameManager.Instance.IsGameOver) return;
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= magnetRadius)
            magnetActive = true;

        if (magnetActive)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                magnetSpeed * Time.fixedDeltaTime
            );
        }
        else
        {
            transform.Translate(Vector3.left * moveSpeed * Time.fixedDeltaTime);
        }

        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }

    public void GetInfoPlayer(Transform player)
    {
        this.player = player;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddScore(scoreValue);
            Destroy(gameObject);
        }
    }
}