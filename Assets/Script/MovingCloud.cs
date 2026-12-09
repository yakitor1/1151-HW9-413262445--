using UnityEngine;

public class MovingCloud : MonoBehaviour
{
    public float range = 1.5f;   // 左右移動的距離
    public float speed = 1.0f;   // 移動速度
    Rigidbody2D rb;
    Vector2 startPos;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = rb.position;
    }

    void Update()
    {
        float offset = Mathf.Sin(Time.time * speed) * range;
        rb.MovePosition(startPos + Vector2.right * offset);
    }
}