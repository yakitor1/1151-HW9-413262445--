using UnityEngine;

public class CoinController : MonoBehaviour
{
    public float spinSpeed = 4f;    // 轉動速度
    public float bobHeight = 0.15f; // 上下浮動的幅度

    Vector3 startPos;
    Vector3 baseScale;

    void Start()
    {
        startPos = transform.position;
        baseScale = transform.localScale;
    }

    void Update()
    {
        // 左右旋轉
        float s = Mathf.Cos(Time.time * spinSpeed);
        transform.localScale = new Vector3(baseScale.x * s, baseScale.y, baseScale.z);

        // 上下浮動
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * 2f) * bobHeight;
    }
}
