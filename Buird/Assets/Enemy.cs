using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private Vector2 direction = new Vector2(-1f, 0.5f);

    private void FixedUpdate()
    {
        if (GameManager.Instance.IsGameOver) return;

        transform.Translate(direction.normalized * moveSpeed * Time.fixedDeltaTime);

        if (transform.position.x < -15f || transform.position.y > 10f)
        {
            Destroy(gameObject);
        }
    }
}