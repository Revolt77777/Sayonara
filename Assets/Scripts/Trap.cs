using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Trap : MonoBehaviour
{
    // Start is called before the first frame update
    Rigidbody2D rgb2;
    BoxCollider2D bc2;
    [SerializeField]
    public Transform fallPos;
    public Transform priPos;
    public float fallTime;
    public float upTime;
    public float time;
    void Start()
    {
        bc2 = GetComponent<BoxCollider2D>();

    }

    // Update is called once per frame
    void Update()
    {
        if (this.transform.position == fallPos.position)
        {

            this.transform.position = priPos.position;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Invoke("Collapse", time);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {

        }
    }
    void Collapse()
    {

        transform.DOMove(fallPos.position, fallTime);

    }
}
