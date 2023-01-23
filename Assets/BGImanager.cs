using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BGImanager : MonoBehaviour
{
    public GameObject BackGround;
    public float time=0.2f;
    
    // Start is called before the first frame update
    void Start()
    {
        BackGround.SetActive(true);
        StartCoroutine(BGmanager());
    }

    public IEnumerator BGmanager()
    {
        while (true)
        {
            BackGround.SetActive(false);
            yield return new WaitForSeconds(time);
            BackGround.SetActive(true);
            yield return new WaitForSeconds(time);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
