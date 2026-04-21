using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float shortJumpForce = 4.5f;
    [SerializeField] private float fastFallVelocity = -10f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (GameManager.Instance.IsGameOver)
            return;

        if (ReplayManager.Instance == null)
            return;

        if (!ReplayManager.Instance.LiveInputEnabled)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ExecuteCommand(ReplayCommandType.Jump);
            ReplayManager.Instance.RecordCommand(ReplayCommandType.Jump);
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            ExecuteCommand(ReplayCommandType.ShortJump);
            ReplayManager.Instance.RecordCommand(ReplayCommandType.ShortJump);
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            ExecuteCommand(ReplayCommandType.FastFall);
            ReplayManager.Instance.RecordCommand(ReplayCommandType.FastFall);
        }
    }

    public void ExecuteReplayCommand(ReplayCommand command)
    {
        ExecuteCommand(command.type);
    }

    private void ExecuteCommand(ReplayCommandType type)
    {
        switch (type)
        {
            case ReplayCommandType.Jump:
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                break;

            case ReplayCommandType.ShortJump:
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * shortJumpForce, ForceMode2D.Impulse);
                break;

            case ReplayCommandType.FastFall:
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, fastFallVelocity);
                break;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Hazard"))
            Die();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hazard"))
            Die();
    }

    private void Die()
    {
        GameManager.Instance.GameOver();
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
    }
}