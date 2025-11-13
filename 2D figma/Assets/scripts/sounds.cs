using UnityEngine;
using UnityEngine.UI;

public class SFXSlider : MonoBehaviour
{
    public Slider sfxSlider;           // Assign the slider in the Inspector
    public AudioSource[] sfxSources;  // Assign all SFX AudioSources in the Inspector

    private void Start()
    {
        // Set initial slider value and volume if PlayerPrefs exists
        if (PlayerPrefs.HasKey("SFXVolume"))
        {
            float savedVolume = PlayerPrefs.GetFloat("SFXVolume");
            sfxSlider.value = savedVolume;
            SetSFXVolume(savedVolume);
        }
        else
        {
            sfxSlider.value = 1f; // Default volume
        }

        // Add listener to slider
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    // Method to adjust the SFX volume
    public void SetSFXVolume(float volume)
    {
        foreach (AudioSource source in sfxSources)
        {
            source.volume = volume;
        }

        // Save volume to PlayerPrefs
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }
}
