using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class Dino : MonoBehaviour
{
    public enum State { Stand, Run, Jump, Hit }
    public float startJumpPower;
    public float jumpPower;
    public bool isGround;

    public bool isJumpKey;

    public UnityEvent onHit;

    Rigidbody2D rigid;
    Animator anim;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    // 기본점프
    void Update()
    {
        if (!MoneyGameManager.isLive)
            return;
        if((Input.GetButtonDown("Jump") || Input.GetMouseButtonDown(0)) && isGround)
        {
            rigid.AddForce(Vector2.up * startJumpPower, ForceMode2D.Impulse);
            ChangeAnim(State.Jump);
        }

        isJumpKey = Input.GetButton("Jump") || Input.GetMouseButtonDown(0);
    }
    
    // 롱점프
    void FixedUpdate()
    {
        if (isJumpKey && !isGround)
        {
            jumpPower = Mathf.Lerp(jumpPower, 0, 0.1f);
            rigid.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
        }
    }
    void OnCollisionStay2D(Collision2D collision)
    {
        if(!isGround)
        {
            ChangeAnim(State.Run);

            jumpPower = 1;
        }
        
        isGround = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        ChangeAnim(State.Jump);

        isGround= false;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        rigid.simulated = false;

        ChangeAnim(State.Hit);
        onHit.Invoke();
    }
    void ChangeAnim(State state)
    {
        anim.SetInteger("State", (int)state);
    }
}
