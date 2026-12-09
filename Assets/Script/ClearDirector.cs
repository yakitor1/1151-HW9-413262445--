using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using TMPro;

public class ClearDirector : MonoBehaviour
{
    public TextMeshProUGUI resultCoin;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        resultCoin.text = "Coin " + GameDirector.sessionCoins + " / " + GameDirector.allCoin;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0)){
            SceneManager.LoadScene("TitleScene");
        }
    }
}
