using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoneyGameManager : MonoBehaviour
{
    const float ORIGIN_SPEED = 3;

    public static float globalSpeed;
    public static float MGscore;
    public static bool isLive;
    public GameObject uiOver;
   
    void Awake()
    {
        isLive= true;

        if (!PlayerPrefs.HasKey("MGscore"))
            PlayerPrefs.SetFloat("MGscore", 0);
    }
    // Update is called once per frame
    void Update()
    {
        if (!isLive)
            return;
        
            MGscore += Time.deltaTime * 2;
            globalSpeed = ORIGIN_SPEED + MGscore * 0.01f;
        
    }

    public void GameOver()
    {
        ScoreManager.MoneyScore += (int)MGscore;
        uiOver.SetActive(true);
        isLive= false;

        float highScore = PlayerPrefs.GetFloat("MGscore");
        PlayerPrefs.SetFloat("MGscore", Mathf.Max(highScore,MGscore));
    }

    public void Restart()
    {
        SceneManager.LoadScene(4);
        ScoreManager.StaminaScore -= 20;
        MGscore = 0;
        isLive = true;
        
    }
}
