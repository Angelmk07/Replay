using UnityEngine;

public class ScrollingObject : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private bool loop = false;
    [SerializeField] private float resetX = -20f;
    [SerializeField] private float startX = 20f;

    private void FixedUpdate()
    {
        if (GameManager.Instance.IsGameOver) return;

        transform.Translate(Vector3.left * speed * Time.fixedDeltaTime);

        if (loop && transform.position.x < resetX)
        {
            Vector3 pos = transform.position;
            pos.x = startX;
            transform.position = pos;
        }
    }
}