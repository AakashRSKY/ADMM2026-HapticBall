using UnityEngine;

public class AudioSourceData : MonoBehaviour
{
    [Header("Device Information")]
    public string deviceName = "Melody";

    [Header("Audio Settings")]
    [Range(0f,1f)] public float volume = 1f;
    [Range(0.5f, 1.5f)] public float pitch = 1f;
    [Range(-1f, 1f)] public float stereoPan = 0f;
    [Range(0f, 1f)] public float spatialBlend = 0f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioSphereVisuals visuals;

    [Header("Equalizer")]
    public bool bassEnabled;
    public bool midEnabled;
    public bool trebleEnabled;

    [Header("Playback")]
    public bool isMuted = false;
    public bool isSolo = false;
}