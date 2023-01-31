using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class ScoreUpdate : MonoBehaviour
{
    public void ChangeScoreBtn()
    {
        switch (this.gameObject.name)
        {
            case "Grade_Button":
                ScoreManager.StaminaScore -= 20;
                break;
            case "Stamina_Button":
                ScoreManager.MoneyScore -= 20;
                break;
            case "Money_Button":
                ScoreManager.StaminaScore -= 20;
                break;
            case "JoinButton":
                ScoreManager.GradeScore = 100;
                ScoreManager.StaminaScore = 100;
                ScoreManager.MoneyScore = 100;
                break;
            case "RestartButton":
                ScoreManager.MoneyScore -= 20;
                break;
        }

    }




}
