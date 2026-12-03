using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Transform paddle;
    private GameManager gameManager;

    private bool attachedToPaddle = true;
    private bool ballLost = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        paddle = GameObject.FindGameObjectWithTag("Paddle").transform;
        gameManager = FindAnyObjectByType<GameManager>();
    }

    void Update()
    {
        if (!attachedToPaddle)
        {
            return;
        }

        transform.position = new Vector2(
            paddle.position.x,
            paddle.position.y + 0.6f
        );

        if (Input.GetKeyDown(KeyCode.Space))
        {
            LaunchBall();
        }
    }

    void FixedUpdate()
    {
        if (!attachedToPaddle && rb.linearVelocity != Vector2.zero)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * speed;
        }
    }

    void LaunchBall()
    {
        attachedToPaddle = false;
        rb.linearVelocity = new Vector2(1f, 1f).normalized * speed;
    }

    public void ResetBall()
    {
        ballLost = false;
        attachedToPaddle = true;
        rb.linearVelocity = Vector2.zero;

        transform.position = new Vector2(
            paddle.position.x,
            paddle.position.y + 0.6f
        );
    }

    public void MakeExtraBall(Vector2 direction)
    {
        attachedToPaddle = false;
        rb.linearVelocity = direction.normalized * speed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            float difference = transform.position.x - collision.transform.position.x;
            rb.linearVelocity = new Vector2(difference, 1f).normalized * speed;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("DeathZone") && !ballLost)
        {
            ballLost = true;
            BallLost();
        }
    }

    void BallLost()
    {
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");

        foreach (GameObject currentBall in balls)
        {
            Ball ball = currentBall.GetComponent<Ball>();

            if (ball != null && ball != this && !ball.ballLost)
            {
                Destroy(gameObject);
                return;
            }
        }

        gameManager.LoseLife(this);
    }
}
