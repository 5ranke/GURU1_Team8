using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TimeSystem : MonoBehaviour
{
    private const int TIMESCALE = 7200; // 1 second = 2 hour, 일주일은 84초, 3월 2일 오전 9시~ 6월 21일 오후 6시까지 총 22분 18초

    public Text clockText;
    public Text dayText;
    public Text seasonText;
    public Text yearText;
    public Text monthText;
    public static double minute;
    public static double hour = 9;
    public static double day = 2;
    public static double second;
    public static double month = 3;
    public static double year = 2023;


    //7일마다 성적이 20씩 깎이게 만들 시간 담당 변수
    public static double currTime;
    
    void Awake()
    {
        //month = 3;
        //day = 2;
        //year = 2023;
        //hour = 9;

        
    }

    void Update()
    {
        CalculateTime();
        CalculateSeason();

        //6월 21일 오후 6시까지 게임오버 안되면 굿엔딩
        if(month == 6 && day ==21 && hour == 18)
        {
            SceneManager.LoadScene("GoodEnding");
        }
    }


    void TextCallFunction()
    {
        dayText.text = day + "일";
        clockText.text = string.Format("시간: "+ "{0:00}:{1:00}", hour, minute);
        yearText.text = year + "년";
        monthText.text = month + "월";
    }

    void CalculateSeason()
    {
        if(month == 12 || month == 1 || month == 2)
        {
            seasonText.text = "겨울";
        }
        if (month == 3 || month == 4 || month == 5)
        {
            seasonText.text = "봄";
        }
        if (month == 6 || month == 7 || month == 8)
        {
            seasonText.text = "여름";
        }
        if (month == 9 || month == 10 || month == 11)
        {
            seasonText.text = "가을";
        }
    }

    void CalculateMonth()
    {
        if(month ==1 || month == 3 || month == 5 || month ==7 || month == 8 || month == 10 || month == 12) 
        { 
            if(day>=32)
            {
                month++;
                day = 1;
                TextCallFunction();
                CalculateSeason();
            }
        }
        if(month == 4 || month == 6 || month == 9 || month == 11)
        {
            if(day >= 31)
            {
                month++; day = 1; TextCallFunction(); CalculateSeason();
            }
        }
        if(month == 2)
        {
            month++;
            day = 1;
            TextCallFunction(); CalculateSeason();
        }

        
    }
    void CalculateTime()
    {
        //7일마다 성적이 20씩 깎이는 함수
        currTime += Time.deltaTime;
        if (currTime >= 84)        
        {
            //ScoreManager.GradeScore -= 20;
            //ScoreManager.instance.GradeScoreUI.text = ScoreManager.GradeScore.ToString();

            ScoreManager.instance.SubGrade();
            currTime = 0;
        }

        second += Time.deltaTime * TIMESCALE;
        if (second >= 60)
        {
            minute++;
            second = 0;
            TextCallFunction();
        }
        else if (minute >= 60)
        {
            hour++;
            minute = 0;
            TextCallFunction();

        }
        else if (hour >= 24)
        {
            day++;
            hour = 0;
            TextCallFunction();
        }
        else if (day >= 28)
        {
            CalculateMonth();
        }
        else if (month > 12)
        {
            month = 1;
            year++;
            TextCallFunction();
            CalculateSeason();
        }
    }


}
