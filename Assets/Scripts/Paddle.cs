using UnityEngine;

public class Paddle : MonoBehaviour
{
    public float speed = 8f;
    public GameObject ballPrefab;

    private Rigidbody2D rb;
    private float move;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        move = Input.GetAxis("Horizontal");
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(move * speed, 0);

        float clampedX = Mathf.Clamp(rb.position.x, -7f, 7f);

        if (clampedX != rb.position.x)
        {
            rb.position = new Vector2(clampedX, rb.position.y);
            rb.linearVelocity = Vector2.zero;
        }
    }

    public void MultiBall()
    {
        int currentCount = GameObject.FindGameObjectsWithTag("Ball").Length;
        int targetCount = Mathf.Max(currentCount, Random.Range(2, 6));

        for (int i = currentCount; i < targetCount; i++)
        {
            Vector2 position = new Vector2(transform.position.x, transform.position.y + 0.6f);
            GameObject newBall = Instantiate(ballPrefab, position, Quaternion.identity);
            Ball ball = newBall.GetComponent<Ball>();
            float randomX = Random.Range(-1f, 1f);
            ball.MakeExtraBall(new Vector2(randomX, 1f));
        }
    }
}
