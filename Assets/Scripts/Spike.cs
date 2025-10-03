using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spike : MonoBehaviour
{
    // Start is called before the first frame update

    public float time1;
    public float time2;
    public GameObject[] spikes;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Invoke("GeneratSpikes", time1);
        }
    }

    void GeneratSpikes()
    {
        foreach(GameObject gb in spikes)
        {

            gb.SetActive(true);
        }
        
        
        Invoke("DestroySpikes",time2);

    }

    void DestroySpikes()
    {
        foreach (GameObject gb in spikes)
        {

            gb.SetActive(false);
        }
    }
}
