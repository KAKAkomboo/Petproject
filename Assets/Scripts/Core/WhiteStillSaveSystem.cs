using UnityEngine;
using UnityEngine.SceneManagement;

public static class WhiteStillSaveSystem
{
    const string KEY_HAS_SAVE = "WS_HasSave";
    const string KEY_SAVED_SCENE = "WS_SavedScene";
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

    public static void SaveProgressOnLevelStart(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName) || sceneName == "MainMenu") return;
        PlayerPrefs.SetInt(KEY_HAS_SAVE, 1);
        PlayerPrefs.SetString(KEY_SAVED_SCENE, sceneName);
        PlayerPrefs.Save();
    }

    public static void ClearSaveForNewGame()
    {
        PlayerPrefs.SetInt(KEY_HAS_SAVE, 1);
        PlayerPrefs.SetString(KEY_SAVED_SCENE, "Train_Hub");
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
        PlayerController pc = Object.FindAnyObjectByType<PlayerController>();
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
    void Start()
    {
        string active = SceneManager.GetActiveScene().name;
        WhiteStillSaveSystem.SaveProgressOnLevelStart(active);
        WhiteStillSaveSystem.ApplyAllSettings();
    }
}
