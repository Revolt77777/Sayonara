using UnityEngine;
using System.Collections;

public class Follower : MonoBehaviour
{
    [SerializeField]
    NormalController nm;
    Vector3 ls;

    bool isRunning;
    bool isJumping;
    bool isFalling;
    bool isOnWall;
    Animator am;

    SpriteRenderer s;
    BoxCollider2D b;

    public float Timer = 3;
    float myTimer = 0;

    private void Start(){
        am = GetComponent<Animator>();
        ls = transform.localScale;
        s =  GetComponent<SpriteRenderer>();
        b = GetComponent<BoxCollider2D>();
    }

    public void Restart(){
        myTimer = 0;
        nm.Clear();
    }

    private void Update(){
        UpdateFollower();
        UpdateAnim();
    }

    void UpdateFollower(){
        if(myTimer < Timer){
            myTimer += Time.deltaTime;
            s.enabled = false;
            b.enabled = false;
            return;
        }else{
            s.enabled = true;
            b.enabled = true;
        }
        if (nm.GetTimeBackStatus() != null)
        {
            transform.position = nm.GetTimeBackStatus().pos;
            transform.localScale = new Vector3(Mathf.Abs(ls.x) * nm.GetTimeBackStatus().scale, ls.y, ls.z);
            isRunning = nm.GetTimeBackStatus().isRunning;
            isJumping = nm.GetTimeBackStatus().isJumping;
            isFalling = nm.GetTimeBackStatus().isFalling;
            isOnWall = nm.GetTimeBackStatus().isOnWall;
        }
    }

    void UpdateAnim() {
        am.SetBool("isRunning", isRunning);
        am.SetBool("isJumping", isJumping);
        am.SetBool("isFalling", isFalling);
        am.SetBool("isOnWall", isOnWall);
    }
}
