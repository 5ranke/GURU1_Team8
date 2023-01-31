using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class CalenderControl : MonoBehaviour
{
    [SerializeField] GameObject Calender;
    [SerializeField] Text text;
    void Start()
    {
        Calender.SetActive(false);
        text.text = "달력 열기";
    }

    public void calender()
    {
        if (Calender.activeSelf)
        {
            Calender.SetActive(false);
            text.text = "달력 열기";
        }
        else
        {
            Calender.SetActive(true);
            text.text = "달력 닫기";
        }
    }
}
