using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreSlider : MonoBehaviour
{
    private Slider scoreSlider;
    // Start is called before the first frame update
    void Start()
    {
        scoreSlider = GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        float s = GameManager.Instance.score;
        if (s >= 100)
        {
            s = 100;
        }

        if (scoreSlider.value <= 0)
            transform.Find("Fill Area").gameObject.SetActive(false);
        else
            transform.Find("Fill Area").gameObject.SetActive(true);

        scoreSlider.value = s / 100f;

    }
}
