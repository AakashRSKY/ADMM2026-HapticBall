using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private PanelUIManager panelUI;
    private AudioSourceData currentSource;
    private AudioSphereVisuals currentVisuals;

    [Header("Equalizer")]
    [SerializeField] private AudioMixer masterMixer;
    [SerializeField] private Button bassButton;
    [SerializeField] private Button midButton;
    [SerializeField] private Button trebleButton;
    private readonly Color eqOnColor = Color.cyan;
    private readonly Color eqOffColor = Color.white;

    private readonly Color eqOnTextColor = Color.white;
    private readonly Color eqOffTextColor = Color.black;

    private AudioSourceData[] allSources;
    [SerializeField] private Button muteButton;
    [SerializeField] private Button soloButton;

    /*private bool bassEnabled = false;
    private bool midEnabled = false;
    private bool trebleEnabled = false;*/
    
    [Header("Current Audio Settings")]
    [Range(0f, 1f)]
    public float volume = 1f;

    [Range(0.5f, 1.5f)]
    public float pitch = 1f;

    [Range(-1f, 1f)]
    public float stereoPan = 0f;

    [Range(0f, 1f)]
    public float spatialBlend = 0f;

    private void Start()
    {
        if (audioSource != null)
        {
            audioSource.volume = volume;
        }

        UpdateEQButton(bassButton, false);
        UpdateEQButton(midButton, false);
        UpdateEQButton(trebleButton, false);

        allSources = FindObjectsByType<AudioSourceData>(
            FindObjectsSortMode.None);
    }

    public void SelectSource(AudioSourceData source)
    {
        currentSource = source;
        currentVisuals = source.visuals;

        if (panelUI != null)
            panelUI.UpdatePanel(source);

        if (currentSource.audioSource != null)
        {
            currentSource.audioSource.volume = currentSource.volume;
            currentSource.audioSource.pitch = currentSource.pitch;
            currentSource.audioSource.panStereo = currentSource.stereoPan;
            currentSource.audioSource.spatialBlend = currentSource.spatialBlend;
        }      

        // Restore EQ state for this instrument
        masterMixer.SetFloat("BassGain", currentSource.bassEnabled ? 2.0f : 1.0f);
        masterMixer.SetFloat("MidGain", currentSource.midEnabled ? 2.0f : 1.0f);
        masterMixer.SetFloat("TrebleGain", currentSource.trebleEnabled ? 2.0f : 1.0f);

        // Update button appearance
        UpdateEQButton(bassButton, currentSource.bassEnabled);
        UpdateEQButton(midButton, currentSource.midEnabled);
        UpdateEQButton(trebleButton, currentSource.trebleEnabled);

        Debug.Log("Selected: " + currentSource.deviceName);
    }

    /*public void SelectSource(AudioSourceData source)
    {
        Debug.Log("ENTERED SelectSource");

        currentSource = source;

        Debug.Log(currentSource.deviceName);
    }*/

    public void SetVolume(float value)
    {
        Debug.Log("SetVolume called");

        if (currentSource == null)
        {
            Debug.LogError("CurrentSource is NULL");
            return;
        }

        Debug.Log("Current Source = " + currentSource.deviceName);
        currentSource.volume = value;

        if (currentSource.audioSource != null)
        {
            currentSource.audioSource.volume = value;
        }

        if (currentVisuals != null)
        {
            currentVisuals.SetVolume(value);
        }

        Debug.Log($"Volume = {value:F2}");
    }

    public void SetPitch(float value)
    {
        if (currentSource == null)
            return;

        currentSource.pitch = value;

        if (currentSource.audioSource != null)
        {
            currentSource.audioSource.pitch = value;
        }

        if (currentVisuals != null)
        {
            currentVisuals.SetPitch(value);
        }

        Debug.Log($"Pitch = {value:F2}");
    }

    public void SetStereoPan(float value)
    {
        if (currentSource == null)
            return;

        currentSource.stereoPan = value;

        if (currentSource.audioSource != null)
        {
            currentSource.audioSource.panStereo = value;
        }

        if (currentVisuals != null)
        {
            currentVisuals.SetStereoPan(value);
        }

        Debug.Log($"Stereo Pan = {value:F2}");
    }

    public void SetSpatialBlend(float value)
    {
        if (currentSource == null)
            return;

        currentSource.spatialBlend = value;

        if (currentVisuals != null)
        {
            currentVisuals.SetSpatialBlend(value);
        }

        if (currentSource.audioSource != null)
        {
            currentSource.audioSource.spatialBlend = value;
        }

        Debug.Log($"Spatial Blend = {value:F2}");
    }

    public void ToggleBass()
    {
        currentSource.bassEnabled = !currentSource.bassEnabled;
        masterMixer.SetFloat("BassGain", currentSource.bassEnabled ? 2.0f : 1.0f);

        UpdateEQButton(bassButton, currentSource.bassEnabled);

        Debug.Log($"Bass {(currentSource.bassEnabled ? "ON" : "OFF")}");
    }

    public void ToggleMid()
    {
        currentSource.midEnabled = !currentSource.midEnabled;
        masterMixer.SetFloat("MidGain", currentSource.midEnabled ? 2.0f : 1.0f);

        UpdateEQButton(midButton, currentSource.midEnabled);

        Debug.Log($"Mid {(currentSource.midEnabled ? "ON" : "OFF")}");
    }

    public void ToggleTreble()
    {
        currentSource.trebleEnabled = !currentSource.trebleEnabled;
        masterMixer.SetFloat("TrebleGain", currentSource.trebleEnabled ? 2.0f : 1.0f);

        UpdateEQButton(trebleButton, currentSource.trebleEnabled);

        Debug.Log($"Treble {(currentSource.trebleEnabled ? "ON" : "OFF")}");
    }

    private void UpdateEQButton(Button button, bool enabled)
    {
        Image image = button.GetComponent<Image>();
        TMPro.TMP_Text text = button.GetComponentInChildren<TMPro.TMP_Text>();

        if (image != null)
            image.color = enabled ? eqOnColor : eqOffColor;

        if (text != null)
            text.color = enabled ? eqOnTextColor : eqOffTextColor;
    }

    public void ToggleMute()
    {
        if (currentSource == null)
            return;

        currentSource.isMuted = !currentSource.isMuted;

        UpdateAudioStates();
    }

    public void ToggleSolo()
    {
        if (currentSource == null)
            return;

        currentSource.isSolo = !currentSource.isSolo;

        UpdateAudioStates();
    }

    private void UpdateAudioStates()
    {
        bool anySolo = false;

        // Check if any instrument is soloed
        foreach (AudioSourceData source in allSources)
        {
            if (source.isSolo)
            {
                anySolo = true;
                break;
            }
        }

        // Apply mute/solo logic
        foreach (AudioSourceData source in allSources)
        {
            if (source.audioSource == null)
                continue;

            bool shouldPlay = true;

            if (anySolo)
            {
                shouldPlay = source.isSolo;
            }

            if (source.isMuted)
            {
                shouldPlay = false;
            }

            source.audioSource.mute = !shouldPlay;
        }

        // Update button appearance
        if (currentSource != null)
        {
            UpdateEQButton(muteButton, currentSource.isMuted);
            UpdateEQButton(soloButton, currentSource.isSolo);
        }
    }
}