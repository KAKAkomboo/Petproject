using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public AudioSource sourceA;
    public AudioSource sourceB;
    public float fadeTime = 2f;
    [Range(0f, 1f)] public float volume = 0.5f;

    private AudioSource active;
    private AudioSource inactive;
    private AudioClip currentClip;
    private Coroutine fadeRoutine;

    void Awake()
    {
        active = sourceA;
        inactive = sourceB;
        sourceA.loop = true;
        sourceB.loop = true;
        sourceA.playOnAwake = false;
        sourceB.playOnAwake = false;
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == currentClip)
        {
            return;
        }

        currentClip = clip;

        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }
        fadeRoutine = StartCoroutine(CrossFade(clip));
    }

    public void StopMusic()
    {
        PlayMusic(null);
    }

    IEnumerator CrossFade(AudioClip clip)
    {
        AudioSource temp = active;
        active = inactive;
        inactive = temp;

        active.clip = clip;
        active.volume = 0f;
        if (clip != null)
        {
            active.Play();
        }

        float startInactive = inactive.volume;
        float t = 0f;

        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            float k = t / fadeTime;
            active.volume = Mathf.Lerp(0f, volume, k);
            inactive.volume = Mathf.Lerp(startInactive, 0f, k);
            yield return null;
        }

        active.volume = (clip != null) ? volume : 0f;
        inactive.volume = 0f;
        inactive.Stop();
    }
}