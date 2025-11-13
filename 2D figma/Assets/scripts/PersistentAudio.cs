using UnityEngine;

public class BGMManager : MonoBehaviour
{
    public static BGMManager instance; // Singleton instance
    private AudioSource bgmAudioSource;

    private void Awake()
    {
        // Ensure there's only one instance of the BGMManager
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        instance = this;
        DontDestroyOnLoad(gameObject); // Persist across scenes
        bgmAudioSource = GetComponent<AudioSource>();
    }

    public void SetVolume(float volume)
    {
        if (bgmAudioSource != null)
        {
            bgmAudioSource.volume = volume;
        }
    }

    public float GetVolume()
    {
        return bgmAudioSource != null ? bgmAudioSource.volume : 0f;
    }
}
