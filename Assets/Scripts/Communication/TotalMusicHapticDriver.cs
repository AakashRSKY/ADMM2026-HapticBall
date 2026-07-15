/*using UnityEngine; // This script is the RMS method

public class TotalMusicHapticDriver : MonoBehaviour
{
    [Header("Audio Analysis")]
    public float sensitivity = 5.0f;   // Increased default sensitivity
    public float threshold = 0.01f;    // Lowered threshold
    public float smoothing = 15f;      
    
    private float[] _samples = new float[256];
    private float _currentAmplitude = 0f;
    private float _logTimer = 0f; // Used to prevent log spam
    
    private void Update()
    {
        if (HapticBLEManager.Instance == null || 
            !HapticBLEManager.Instance.IsConnected || 
            !HapticBLEManager.Instance.IsGrabbed)
        {
            _currentAmplitude = 0f;
            return;
        }
        
        AudioListener.GetOutputData(_samples, 0); 
        
        // Use PEAK detection instead of Average
        float peak = 0f;
        for (int i = 0; i < _samples.Length; i++)
        {
            float val = Mathf.Abs(_samples[i]);
            if (val > peak) peak = val;
        }
        
        float targetAmplitude = 0f;
        if (peak > threshold)
        {
            targetAmplitude = Mathf.Clamp01(peak * sensitivity);
        }
        
        _currentAmplitude = Mathf.Lerp(_currentAmplitude, targetAmplitude, Time.deltaTime * smoothing);
        
        // Send this amplitude to ALL 5 fingers
        HapticBLEManager.Instance.SetAllAmplitudes(_currentAmplitude);

        // --- DEBUG LOGGING ---
        // Prints once per second to Logcat so we can verify it is actually hearing music!
        _logTimer += Time.deltaTime;
        if (_logTimer > 1.0f)
        {
            _logTimer = 0f;
            Debug.Log($"[HAPTIC AUDIO DEBUG] Raw Peak: {peak:F4} | Sent to Motor: {_currentAmplitude:F2}");
        }
    }
}*/



using UnityEngine; // This script is the spectrum-based method

public class TotalMusicHapticDriver : MonoBehaviour
{
    [Header("Audio Analysis")]
    [SerializeField] private float sensitivity = 8.0f;
    [SerializeField] private float smoothing = 12.0f;

    private const int FFT_SIZE = 512;

    private readonly float[] spectrum = new float[FFT_SIZE];

    private float currentAmplitude;

    private void Update()
    {
        if (HapticBLEManager.Instance == null ||
            !HapticBLEManager.Instance.IsConnected ||
            !HapticBLEManager.Instance.IsGrabbed)
        {
            currentAmplitude = 0f;
            return;
        }

        AudioListener.GetSpectrumData(
            spectrum,
            0,
            FFTWindow.BlackmanHarris);

        // Approx. first 20 bins = bass region (roughly 20-250 Hz)
        float bassEnergy = 0f;

        for (int i = 1; i < 20; i++)
        {
            bassEnergy += spectrum[i];
        }

        // Compress the dynamic range so quieter bass is still felt
        float targetAmplitude =
            Mathf.Sqrt(bassEnergy * sensitivity);

        targetAmplitude = Mathf.Clamp01(targetAmplitude);

        currentAmplitude = Mathf.Lerp(
            currentAmplitude,
            targetAmplitude,
            Time.deltaTime * smoothing);

        HapticBLEManager.Instance.SetAllAmplitudes(currentAmplitude);
    }
}