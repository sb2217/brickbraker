using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public float fallSpeed = 3f;

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Paddle"))
        {
            Paddle paddle = collision.GetComponent<Paddle>();
            paddle.MultiBall();
            Destroy(gameObject);
        }

        if (collision.CompareTag("DeathZone"))
        {
            Destroy(gameObject);
        }
    }
}
