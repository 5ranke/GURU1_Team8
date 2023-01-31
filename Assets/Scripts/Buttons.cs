using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Buttons : MonoBehaviour
{
    bool pauseActive = false;

    public void ButtonBG()
    {
        switch (this.gameObject.name)
        {
            case "RestartButton":
                SceneManager.LoadScene(3);
                break;
            case "PauseButton":
                if (pauseActive)
                {
                    Time.timeScale = 1;
                    pauseActive = false;
                }
                else
                {
                    Time.timeScale = 0;
                    pauseActive = true;
                }
                break;
           
        }

    }
   

}
