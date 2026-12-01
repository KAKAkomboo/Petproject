using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScreenFader : MonoBehaviour
{
    public CanvasGroup fadeGroup;
    public float defaultDuration = 1.5f;
    public bool fadeInOnStart = true;

    public bool IsFading { get; private set; }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        if (fadeInOnStart)
        {
            fadeGroup.alpha = 1f;
            StartCoroutine(FadeRoutine(0f, defaultDuration));
        }
        else
        {
            fadeGroup.alpha = 0f;
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopAllCoroutines();
        fadeGroup.alpha = 1f;
        StartCoroutine(FadeRoutine(0f, defaultDuration));
    }

    public void FadeOut()
    {
        StartCoroutine(FadeRoutine(1f, defaultDuration));
    }

    public void FadeIn()
    {
        StartCoroutine(FadeRoutine(0f, defaultDuration));
    }

    public IEnumerator FadeOutRoutine(float duration)
    {
        yield return FadeRoutine(1f, duration);
    }

    IEnumerator FadeRoutine(float target, float duration)
    {
        IsFading = true;
        fadeGroup.blocksRaycasts = true;

        float start = fadeGroup.alpha;
        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Lerp(start, target, t / duration);
            yield return null;
        }

        fadeGroup.alpha = target;
        fadeGroup.blocksRaycasts = (target > 0.99f);
        IsFading = false;
    }
}