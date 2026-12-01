using UnityEngine;

public class SceneMusic : MonoBehaviour
{
    public AudioClip music;

    void Start()
    {
        MusicManager manager = FindFirstObjectByType<MusicManager>();
        if (manager != null)
        {
            manager.PlayMusic(music);
        }
    }
}