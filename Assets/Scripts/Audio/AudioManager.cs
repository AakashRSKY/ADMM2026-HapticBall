using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource roomSpeaker;
    [SerializeField] private PanelUIManager panelUI;
    private AudioSourceData currentSource;
    private AudioSphereVisuals currentVisuals;
    
    [Header("Current Audio Settings")]
    [Range(0f, 1f)]
    public float volume = 0.8f;

    [Range(0f, 1f)]
    public float bass = 0.5f;

    [Range(0f, 1f)]
    public float treble = 0.6f;

    [Range(0f, 1f)]
    public float pitch = 0.7f;

    private void Start()
    {
        if (roomSpeaker != null)
        {
            roomSpeaker.volume = volume;
        }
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
        }

        Debug.Log("Selected: " + currentSource.deviceName);
    }

    public void SetVolume(float value)
    {
        if (currentSource == null)
            return;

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

    public void SetBass(float value)
    {
        if (currentSource == null)
            return;

        currentSource.bass = value;

        if (currentVisuals != null)
        {
            currentVisuals.SetBass(value);
        }

        Debug.Log($"Bass = {value:F2}");
    }

    public void SetTreble(float value)
    {
        if (currentSource == null)
            return;

        currentSource.treble = value;

        if (currentVisuals != null)
        {
            currentVisuals.SetTreble(value);
        }

        Debug.Log($"Treble = {value:F2}");
    }

    public void SetPitch(float value)
    {
        if (currentSource == null)
            return;

        currentSource.pitch = value;

        if (currentVisuals != null)
        {
            currentVisuals.SetPitch(value);
        }

        if (currentSource.audioSource != null)
        {
            currentSource.audioSource.pitch = value;
        }

        Debug.Log($"Pitch = {value:F2}");
    }
}