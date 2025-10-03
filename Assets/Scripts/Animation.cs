using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Animation : MonoBehaviour
{
    public TextAsset tx;
    public Image a;
    public Image b;
    public TMP_Text text;
    public List<Sprite> s;
    public string scene;

    public float timer = 3;
    float myTimer =0;
    string[] a2;
    int l = 0;
    // Start is called before the first frame update
    void Start()
    {
        a2 = tx.ToString().Split("\n");
        l = a2.Length;
        text.text = a2[0];
    }
    int i = 0;
    // Update is called once per frame
    void Update()
    {
        myTimer += Time.deltaTime;
        if(myTimer >= timer){
            i += 1;
            if(i >= l){
                i -= 1;
                SceneManager.LoadScene(scene);
            }
            if(a2[i][0]=='@'){
                int j = int.Parse(a2[i][1].ToString());
                if(j == 1){
                    a.sprite = s[int.Parse(a2[i][2].ToString())];
                }else{
                    b.sprite = s[int.Parse(a2[i][2].ToString())];
                }
            }
            else{
                text.text = a2[i];
            }
            myTimer = 0;
            //Invoke(scene1, 65);
        }
        
    }

  
}
