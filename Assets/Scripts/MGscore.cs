using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MGscore : MonoBehaviour
{
    public bool isHighScore;

    float highScore;
    Text uiText;

    // Start is called before the first frame update
    void Start()
    {
        uiText = GetComponent<Text>();

        if(isHighScore)
        {
            highScore = PlayerPrefs.GetFloat("MGscore");
            uiText.text = highScore.ToString("F0");
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (isHighScore && MoneyGameManager.MGscore < highScore)
            return;
        uiText.text = MoneyGameManager.MGscore.ToString("F0");
    }
}
