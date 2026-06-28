using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource roomSpeaker;
    private AudioSourceData currentSource;
    [SerializeField] private PanelUIManager panelUI;

    [Header("Current Audio Settings")]
    [Range(0f, 1f)]
    public float volume = 0.8f;

    [Range(0f, 1f)]
    public float bass = 0.5f;

    [Range(0f, 1f)]
    public float treble = 0.6f;

    [Range(0f, 1f)]
    public float spatialWidth = 0.7f;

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

        if (panelUI != null)
            panelUI.UpdatePanel(source);

        if (currentSource.audioSource != null)
        {
            currentSource.audioSource.volume = currentSource.volume;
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

        Debug.Log($"Volume = {value:F2}");
    }

    public void SetBass(float value)
    {
        bass = value;
        Debug.Log($"Bass = {value:F2}");
    }

    public void SetTreble(float value)
    {
        treble = value;
        Debug.Log($"Treble = {value:F2}");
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

        Debug.Log($"Pitch = {value:F2}");
    }
}