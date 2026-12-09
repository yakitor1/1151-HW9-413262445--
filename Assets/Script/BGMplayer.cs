using UnityEngine;

public class BGMplayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    static BGMplayer instance;   // 記錄目前正在播的那一個
    public AudioClip click;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void Awake()
    {
        // 已經有一個在播了 → 這個是多出來的，刪掉
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        // 第一個出現的 → 留下來，換場景也不刪除
        instance = this;
        DontDestroyOnLoad(gameObject);
        GetComponent<AudioSource>().Play();
    }
    public static void Click()              
    {
        instance.GetComponent<AudioSource>().PlayOneShot(instance.click);
    }
}
