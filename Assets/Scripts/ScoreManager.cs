using Bolt;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public static int StaminaScore = 100;


    public static int GradeScore = 100;


    public static int MoneyScore = 100;

    public Text GradeScoreUI;
    public Text StaminaScoreUI;
    public Text MoneyScoreUI;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        //StaminaScore = 100;
        //GradeScore = 100;
        //MoneyScore = 100;
        GradeScoreUI.text = GradeScore.ToString();
        StaminaScoreUI.text = StaminaScore.ToString();
        MoneyScoreUI.text = MoneyScore.ToString();
    }

    void Update()
    {
        if(GradeScore <= 0)
        { SceneManager.LoadScene("BadEnding"); }
        if (StaminaScore <= 0)
        { SceneManager.LoadScene("BadEnding1"); }
        if (MoneyScore <= 0)
        { SceneManager.LoadScene("BadEnding2"); }
    }


    public void SubGrade()
    {
        GradeScore -= 20;
        GradeScoreUI.text = GradeScore.ToString();
    }
}
