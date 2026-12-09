using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleDirector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public 
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void loadLevel(string SceneName)
    {
        GameDirector.sessionCoins = 0;
        BGMplayer.Click(); //ÂIÀ»«ö¶sÁn­µ
        SceneManager.LoadScene(SceneName);
    }
}
