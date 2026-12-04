using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class WhiteStillSaveSystem
{
    const string KEY_HAS_SAVE = "WS_HasSave";
    const string KEY_SAVED_SCENE = "WS_SavedScene";
    const string KEY_SAVE_DATE = "WS_SaveDate";
    const string KEY_PLAY_SECONDS = "WS_PlaySeconds";
    const string KEY_CLEARED = "WS_GameCleared";
    const string KEY_MASTER_VOL = "WS_MasterVolume";
    const string KEY_MOUSE_SENS = "WS_MouseSensitivity";
    const string KEY_FULLSCREEN = "WS_Fullscreen";

    public static bool HasSave()
    {
        return PlayerPrefs.GetInt(KEY_HAS_SAVE, 0) == 1 && !string.IsNullOrEmpty(GetSavedScene());
    }

    public static string GetSavedScene()
    {
        return PlayerPrefs.GetString(KEY_SAVED_SCENE, "Train_Hub");
    }

    public static string GetSavedDate()
    {
        return PlayerPrefs.GetString(KEY_SAVE_DATE, DateTime.Now.ToString("MMM dd, yyyy  HH:mm"));
    }

    public static float GetPlaySeconds()
    {
        return PlayerPrefs.GetFloat(KEY_PLAY_SECONDS, 0f);
    }

    public static void AddPlaySeconds(float dt)
    {
        if (dt <= 0f) return;
        float total = GetPlaySeconds() + dt;
        PlayerPrefs.SetFloat(KEY_PLAY_SECONDS, total);
    }

    public static string GetFormattedPlayTime()
    {
        int totalSec = Mathf.FloorToInt(GetPlaySeconds());
        int h = totalSec / 3600;
        int m = (totalSec % 3600) / 60;
        int s = totalSec % 60;
        return string.Format("{0:00}:{1:00}:{2:00}", h, m, s);
    }

    public static bool IsCleared()
    {
        return PlayerPrefs.GetInt(KEY_CLEARED, 0) == 1;
    }

    public static void MarkGameCleared()
    {
        PlayerPrefs.SetInt(KEY_CLEARED, 1);
        PlayerPrefs.Save();
    }

    public static void SaveProgressOnLevelStart(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName) || sceneName == "MainMenu") return;
        PlayerPrefs.SetInt(KEY_HAS_SAVE, 1);
        PlayerPrefs.SetString(KEY_SAVED_SCENE, sceneName);
        PlayerPrefs.SetString(KEY_SAVE_DATE, DateTime.Now.ToString("MMM dd, yyyy  HH:mm"));
        PlayerPrefs.Save();
    }

    public static void ClearSaveForNewGame()
    {
        PlayerPrefs.SetInt(KEY_HAS_SAVE, 1);
        PlayerPrefs.SetString(KEY_SAVED_SCENE, "Train_Hub");
        PlayerPrefs.SetString(KEY_SAVE_DATE, DateTime.Now.ToString("MMM dd, yyyy  HH:mm"));
        PlayerPrefs.SetFloat(KEY_PLAY_SECONDS, 0f);
        PlayerPrefs.Save();
    }

    public static float GetMasterVolume()
    {
        return PlayerPrefs.GetFloat(KEY_MASTER_VOL, 0.85f);
    }

    public static void SetMasterVolume(float val)
    {
        val = Mathf.Clamp01(val);
        PlayerPrefs.SetFloat(KEY_MASTER_VOL, val);
        AudioListener.volume = val;
        PlayerPrefs.Save();
    }

    public static float GetMouseSensitivity()
    {
        return PlayerPrefs.GetFloat(KEY_MOUSE_SENS, 2.0f);
    }

    public static void SetMouseSensitivity(float val)
    {
        val = Mathf.Clamp(val, 0.3f, 8.0f);
        PlayerPrefs.SetFloat(KEY_MOUSE_SENS, val);
        PlayerPrefs.Save();
        ApplySensitivityToActivePlayer(val);
    }

    public static bool GetFullscreen()
    {
        return PlayerPrefs.GetInt(KEY_FULLSCREEN, 1) == 1;
    }

    public static void SetFullscreen(bool full)
    {
        PlayerPrefs.SetInt(KEY_FULLSCREEN, full ? 1 : 0);
        Screen.fullScreen = full;
        PlayerPrefs.Save();
    }

    public static void ApplyAllSettings()
    {
        AudioListener.volume = GetMasterVolume();
        Screen.fullScreen = GetFullscreen();
        ApplySensitivityToActivePlayer(GetMouseSensitivity());
    }

    public static void ApplySensitivityToActivePlayer(float sens)
    {
        PlayerController pc = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
        if (pc != null)
        {
            var field = pc.GetType().GetField("mouseSensitivity");
            if (field == null) field = pc.GetType().GetField("lookSensitivity");
            if (field != null && field.FieldType == typeof(float))
            {
                field.SetValue(pc, sens);
            }
        }
    }
}

public class LevelAutoSaveHook : MonoBehaviour
{
    private float saveTimer = 0f;

    void Start()
    {
        string active = SceneManager.GetActiveScene().name;
        WhiteStillSaveSystem.SaveProgressOnLevelStart(active);
        WhiteStillSaveSystem.ApplyAllSettings();
    }

    void Update()
    {
        if (Time.timeScale > 0f)
        {
            WhiteStillSaveSystem.AddPlaySeconds(Time.unscaledDeltaTime);
            saveTimer += Time.unscaledDeltaTime;
            if (saveTimer >= 10f)
            {
                saveTimer = 0f;
                PlayerPrefs.Save();
            }
        }
    }
}
