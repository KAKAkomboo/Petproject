using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TrainTravelController : MonoBehaviour, IInteractable
{
    [Header("Куди їдемо")]
    public string nextSceneName = "Station2";

    [Header("Умова виїзду")]
    public bool conditionMet = false;
    public string lockedPrompt = "Потрібно виконати завдання на станції";
    public string readyPrompt = "Рушити далі";

    [Header("Перехід")]
    public ScreenFader fader;
    public float fadeDuration = 2f;
    public float holdBlackTime = 3f;
    public AudioSource audioSource;
    public AudioClip travelClip;
    public PlayerController player;

    private bool traveling;

    public string GetPrompt()
    {
        if (traveling)
        {
            return "";
        }
        return conditionMet ? readyPrompt : lockedPrompt;
    }

    public void Interact()
    {
        if (traveling || !conditionMet)
        {
            return;
        }
        StartCoroutine(TravelRoutine());
    }


    public void SetConditionMet()
    {
        conditionMet = true;
    }

    IEnumerator TravelRoutine()
    {
        traveling = true;

        if (player != null)
        {
            player.SetInputEnabled(false);
        }

        if (audioSource != null && travelClip != null)
        {
            audioSource.PlayOneShot(travelClip);
        }

        yield return fader.FadeOutRoutine(fadeDuration);
        yield return new WaitForSecondsRealtime(holdBlackTime);

        SceneManager.LoadScene(nextSceneName);
    }
}