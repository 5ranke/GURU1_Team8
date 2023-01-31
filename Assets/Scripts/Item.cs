using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] float speed = -5f;
    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, 10f);
    }

    void Update()
    {
        transform.position = new Vector2(transform.position.x + speed*Time.deltaTime, transform.position.y);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.tag.Equals("Player"))
        {
            SfxControl.SFxGetItem();
            ItemCounter.numItems += 1;
            ScoreManager.StaminaScore += 5;
            Destroy(gameObject);
        }
    }
}
