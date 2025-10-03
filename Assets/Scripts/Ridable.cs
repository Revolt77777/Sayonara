using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Ridable : MonoBehaviour
{
    public Transform[] movingPos;
    public float movingSpeed;
    public float waitTime;
    public float maxWaitTime;
    public int i = 0;
    [SerializeField]
    public float RidableMovingAcceleration;
    [SerializeField]
    public Vector2 Direction;
    
    
    [SerializeField]
    bool isMoving;
    public virtual void Start()
    {
      
        SetTarget();
    }

    // Update is called once per frame
    public virtual void FixedUpdate()
    {
        if (isMoving)
        {
            if (Vector2.Distance(movingPos[i].position, transform.position) < 0.1f)
            {
                if (waitTime < 0.0f)
                {
                    if (i == 0)
                    {
                        i = 1;
                    }
                    else
                    {
                        i = 0;
                    }
                    SetTarget();
                    waitTime = maxWaitTime;
                }
                else
                {
                    waitTime -= Time.deltaTime;

                   
                }
            }
            else
            {
                this.transform.position = Vector2.MoveTowards
                 (this.transform.position, movingPos[i].position, RidableMovingAcceleration * Time.deltaTime);
            }
        }
    }

    public virtual void SetTarget()
    {
        Direction = (movingPos[i].position - transform.position);
        Direction.Normalize();
    }

    public virtual void SetTarget(Vector2 xy)
    {

    }

    public virtual void StartMove()
    {

    }

    public virtual Vector2 GetSpeed()
    {
        if (waitTime == maxWaitTime)
        {
            return RidableMovingAcceleration * Direction;
        }
        else
        {

            return Vector2.zero;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isMoving && (collision.CompareTag("Player") || collision.CompareTag("GroundCheck") || collision.CompareTag("WallCheck")))
        {
            isMoving = true;
            SetTarget();
            
        }
    }
}