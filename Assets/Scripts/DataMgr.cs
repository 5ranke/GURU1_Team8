using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Character
{ 
    DS, SF, DM

}


public class DataMgr : MonoBehaviour
{
    public static DataMgr instance;
    private void Awake()
    {
        if(instance == null) instance = this;
        else if(instance != null) return;
        DontDestroyOnLoad(gameObject);
    }

    public Character currentCharacter;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
