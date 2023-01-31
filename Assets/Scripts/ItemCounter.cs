using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ItemCounter : MonoBehaviour
{
    public static int numItems;

    Text itemCounterText;
    void Start()
    {
        numItems= 0;
        itemCounterText = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        itemCounterText.text = "Ate " + numItems.ToString() + " sushi";
    }
}
