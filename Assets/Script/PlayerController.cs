using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    Animator animator;
    Vector3 baseScale; // 記住原本的大小

    public float jumpForce = 650.0f;
    public float walkForce = 30.0f;
    float maxWalkSpeed = 2.0f;

    public AudioClip jumpSE; //角色跳躍音效
    public AudioClip coinSE; //角色收集金幣音效
    AudioSource aud; //音效播放

    public string nextScene = "ClearScene";

    void Start()
    {
        Application.targetFrameRate = 60;
        this.rigid2D = GetComponent<Rigidbody2D>();
        this.animator = GetComponent<Animator>();
        this.aud = GetComponent<AudioSource>();
        this.baseScale = transform.localScale;
    }

    void Update()
    {
        bool grounded = Mathf.Abs(this.rigid2D.linearVelocity.y) < 0.01f;

        // 跳躍
        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
            this.aud.PlayOneShot(this.jumpSE);
            this.rigid2D.AddForce(transform.up * this.jumpForce);
        }

        // 左右移動
        int key = 0;
        if (Input.GetKey(KeyCode.RightArrow)) key = 1;
        if (Input.GetKey(KeyCode.LeftArrow)) key = -1;

        float speedx = Mathf.Abs(this.rigid2D.linearVelocity.x);
        if (speedx < this.maxWalkSpeed)
        {
            this.rigid2D.AddForce(transform.right * key * this.walkForce);
        }

        // 翻轉
        if (key != 0)
        {
            transform.localScale = new Vector3(
                Mathf.Abs(baseScale.x) * key, baseScale.y, baseScale.z);
        }

        //  控制動畫
        this.animator.SetBool("isJump", !grounded);
        this.animator.SetBool("isRun", grounded && speedx > 0.1f);

        // 掉出畫面重來
        if (transform.position.y < -10)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            FindFirstObjectByType<GameDirector>().AddCoin();
            if (coinSE != null) aud.PlayOneShot(coinSE);
            Destroy(other.gameObject);
        }
        else if (other.name == "flag")
        {
            FindFirstObjectByType<GameDirector>().LevelClear();
            SceneManager.LoadScene(nextScene);
        }
    }
}