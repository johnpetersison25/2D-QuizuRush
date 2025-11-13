using UnityEngine;
using UnityEngine.UI;

public class BGMVolumeControl : MonoBehaviour
{
    [SerializeField] private Slider bgmSlider; // Slider to control BGM volume

    private void Start()
    {
        // Initialize the slider value from the saved preferences or BGMManager
        float savedVolume = PlayerPrefs.GetFloat("BGMVolume", 1f);
        bgmSlider.value = savedVolume;

        if (BGMManager.instance != null)
        {
            BGMManager.instance.SetVolume(savedVolume);
        }

        // Add a listener to handle slider value changes
        bgmSlider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    private void OnSliderValueChanged(float value)
    {
        // Update the BGM volume via the BGMManager
        if (BGMManager.instance != null)
        {
            BGMManager.instance.SetVolume(value);
        }

        // Save the volume preference
        PlayerPrefs.SetFloat("BGMVolume", value);
    }
}
