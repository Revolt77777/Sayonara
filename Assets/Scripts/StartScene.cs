using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScene : MonoBehaviour
{
    int i = 0;
    public GameObject a;
    public GameObject b;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S) ){
            i = Mathf.Abs(i-1);
        }
        if(i == 0){
            a.SetActive(true);
            b.SetActive(false);
        }else{
            a.SetActive(false);
            b.SetActive(true);
        }
        if(Input.GetKeyDown(KeyCode.J)){
            if(i == 0){
                SceneManager.LoadScene("Animation");
            }
            else{
                Application.Quit();
            }
        }
    }
}
