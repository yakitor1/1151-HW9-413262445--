using UnityEngine;

public class BounceCloud : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float bounceForce = 1200f;   // 彈力
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        Rigidbody2D rb = col.rigidbody;

        // 只有從上面踩下來才彈
        if (rb != null && col.transform.position.y > transform.position.y)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);   // 清掉往下的速度
            rb.AddForce(Vector2.up * bounceForce);
        }
    }
}
