using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ASceneManager : Singleton<ASceneManager>
{
    // Start is called before the first frame update
    void Start() { }

    // Update is called once per frame
    void Update() { }

    public void TransScene(string from, string to)
    {
        StartCoroutine(TransToScene(from, to));
    }

    IEnumerator TransToScene(string from, string to)
    {
        UIFade.Instance.Fade();
        yield return new WaitUntil(() => UIFade.Instance.State == UIFadeState.blackened);
        try
        {
            Destroy(Camera.main.gameObject);
        }
        catch
        {
            //do nothing
        }
        yield return SceneManager.UnloadSceneAsync(from, UnloadSceneOptions.None);//UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
        yield return new WaitForSecondsRealtime(2);
        yield return SceneManager.LoadSceneAsync(to, LoadSceneMode.Additive);
        UIFade.Instance.Unfade();
        yield return new WaitUntil(() => UIFade.Instance.State == UIFadeState.unblackened);
        Scene newScene = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
        SceneManager.SetActiveScene(newScene);
    }

    public void TransScene(string to)
    {
        StartCoroutine(TransToScene(to));
    }

    IEnumerator TransToScene(string to)
    {
        UIFade.Instance.Fade();
        yield return new WaitUntil(() => UIFade.Instance.State == UIFadeState.blackened);
        yield return SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene().name, UnloadSceneOptions.None);//UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
        yield return new WaitForSecondsRealtime(2);
        yield return SceneManager.LoadSceneAsync(to, LoadSceneMode.Additive);
        UIFade.Instance.Unfade();
        yield return new WaitUntil(() => UIFade.Instance.State == UIFadeState.unblackened);
        Scene newScene = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
        SceneManager.SetActiveScene(newScene);
    }

    bool hasSonScene = false;
    Coroutine c = null;
    string sonSceneName = "";
    public bool HasSonScene
    {
        get
        {
            return hasSonScene;
        }
    }

    public void AddSonScene(string sceneName)
    {
        if (c != null)
        {
            StopCoroutine(c);
        }
        StartCoroutine(AddingSonScene(sceneName));
    }

    IEnumerator AddingSonScene(string sceneName)
    {
        UIFade.Instance.Fade();
        yield return new WaitUntil(() => UIFade.Instance.State == UIFadeState.blackened);
        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        hasSonScene = true;
        sonSceneName = sceneName;
        UIFade.Instance.Unfade();
        yield return new WaitUntil(() => UIFade.Instance.State == UIFadeState.unblackened);
        Scene newScene = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
        SceneManager.SetActiveScene(newScene);
    }

    public void StopSonScene()
    {
        if (c != null)
        {
            StopCoroutine(c);
        }
        StartCoroutine(StopingSonScene());
    }

    IEnumerator StopingSonScene()
    {
        UIFade.Instance.Fade();
        yield return new WaitUntil(() => UIFade.Instance.State == UIFadeState.blackened);
        if (hasSonScene && sonSceneName != "")
        {
            yield return SceneManager.UnloadSceneAsync(sonSceneName, UnloadSceneOptions.None);
            hasSonScene = false;
            sonSceneName = "";
        }
        UIFade.Instance.Unfade();
        yield return new WaitUntil(() => UIFade.Instance.State == UIFadeState.unblackened);
        Scene newScene = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
        SceneManager.SetActiveScene(newScene);
    }

}