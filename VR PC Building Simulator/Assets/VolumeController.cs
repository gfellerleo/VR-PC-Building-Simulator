using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class VolumeController : MonoBehaviour
{
    public AudioMixer audioMixer;  // Reference to the Audio Mixer
    public Slider volumeSlider;    // Reference to the UI Slider

    void Start()
    {
        // Ensure the slider starts at a reasonable value (e.g., 0 dB)
        float value;
        if (audioMixer.GetFloat("MasterVolume", out value))
        {
            volumeSlider.value = Mathf.Pow(10, value / 20);  // Convert dB to linear
        }

        // Add a listener to the slider to call SetVolume when the value changes
        volumeSlider.onValueChanged.AddListener(SetVolume);
    }

    public void SetVolume(float volume)
    {
        // Convert the slider value (0 to 1) to a logarithmic scale (dB)
        float dB = Mathf.Log10(volume) * 20;
        audioMixer.SetFloat("MasterVolume", dB);
    }
}
