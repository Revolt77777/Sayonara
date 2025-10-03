using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum UIFadeState
{
    blackened, unblackened, blackening, unblackening
}
public class UIFade : Singleton<UIFade>
{
    [SerializeField] float speed = 0.01f;
    Image BlackScreen;
    [SerializeField] UIFadeState state = UIFadeState.unblackened;

    Coroutine c;

    private void Start()
    {
        c = null;
        BlackScreen = transform.GetChild(0).GetComponent<Image>();
    }
    public void Fade()
    {
        state = UIFadeState.blackening;
        if (c != null)
        {
            StopCoroutine(c);
        }
        c = StartCoroutine(StartFadeAction(0));
    }

    public UIFadeState State
    {
        get
        {
            return state;
        }
    }



    public void Unfade()
    {
        state = UIFadeState.unblackening;
        if (c != null)
        {
            StopCoroutine(c);
        }
        c = StartCoroutine(StartFadeAction(1));
    }

    IEnumerator StartFadeAction(int type)
    {
        Color t = BlackScreen.color;
        if (type == 1)
        {
            while (t.a > 0)
            {
                BlackScreen.color = new Color(t.r, t.g, t.b, t.a - speed);
                t = BlackScreen.color;
                yield return new WaitForSecondsRealtime(0.01f);
            }
            BlackScreen.color = new Color(t.r, t.g, t.b, 0);
            state = UIFadeState.unblackened;
            yield return null;
        }
        else
        {
            while (t.a < 1)
            {
                BlackScreen.color = new Color(t.r, t.g, t.b, t.a + speed);
                t = BlackScreen.color;
                yield return new WaitForSecondsRealtime(0.01f);
            }
            BlackScreen.color = new Color(t.r, t.g, t.b, 1);
            state = UIFadeState.blackened;
            yield return null;
        }
    }


}
