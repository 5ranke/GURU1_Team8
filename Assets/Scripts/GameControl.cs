using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class GameControl : MonoBehaviour
{
    [SerializeField] GameObject g_panel;
    [SerializeField] Text text;

    void Start()
    {

        g_panel.SetActive(false);
        text.text = "Ω∫≈»√¢ ø≠±‚";
    }

    // Update is called once per frame
    public void panel()
    {
        if(g_panel.activeSelf)
        {
            g_panel.SetActive(false);
            text.text = "Ω∫≈»√¢ ø≠±‚";
        }
        else
        {
            g_panel.SetActive(true);
            text.text = "Ω∫≈»√¢ ¥›±‚";
        }
    }
}
