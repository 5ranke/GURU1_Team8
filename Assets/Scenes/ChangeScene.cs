using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public void ChangeSceneBtn()
    {
        switch (this.gameObject.name)
        {
            case "Grade_Button":
                SceneManager.LoadScene("ImproveGrade");
                break;
            case "Stamina_Button":
                SceneManager.LoadScene("ImproveGrade 1");
                break;
            case "Money_Button":
                SceneManager.LoadScene("ImproveGrade 2");
                break;
            case "JoinButton":
                ScoreManager.GradeScore = 100;
                ScoreManager.StaminaScore = 100;
                ScoreManager.MoneyScore = 100;
                SceneManager.LoadScene("MainMenu");                
                break;
            case "ReplayButton":
                SceneManager.LoadScene("Lobby");
                break;
        }

    }
}
