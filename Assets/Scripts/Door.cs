using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Door : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject door;
    public Transform priPos;
    public Transform doorFinalPos;
    public float doorTime;
    public float recoverTime;
    public float doorBackTime;
    public float duration;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (door.transform.position == doorFinalPos.position)
        {
            Invoke("Back", duration);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Invoke("Open", doorTime);
        }
    }
    void Open()
    {

        door.transform.DOMove(doorFinalPos.position, recoverTime);

    }
    void Back()
    {
        door.transform.DOMove(priPos.position, doorBackTime);
    }
}