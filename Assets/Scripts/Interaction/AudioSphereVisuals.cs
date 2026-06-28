using UnityEngine;

public class AudioSphereVisuals : MonoBehaviour
{
    [Header("Orb Parts")]
    [SerializeField] private MeshRenderer coreRenderer;
    [SerializeField] private MeshRenderer shellRenderer;
    [SerializeField] private MeshRenderer glowRenderer;

    [Header("Rotation")]
    [SerializeField] private Transform shell;
    [SerializeField] private float baseRotationSpeed = 20f;

    private Material coreMaterial;
    private Material shellMaterial;
    private Material glowMaterial;

    private float currentRotationSpeed;

    private void Awake()
    {
        coreMaterial = coreRenderer.material;
        shellMaterial = shellRenderer.material;
        glowMaterial = glowRenderer.material;

        currentRotationSpeed = baseRotationSpeed;
    }

    private void Update()
    {
        if (shell != null)
        {
            shell.Rotate(
                0f,
                currentRotationSpeed * Time.deltaTime,
                0f,
                Space.Self);
        }
    }

    // -------------------------
    // VOLUME
    // -------------------------
    public void SetVolume(float value)
    {
        float intensity = Mathf.Lerp(1f, 4f, value);

        coreMaterial.SetColor("_EmissionColor",
            Color.yellow * intensity);
    }

    // -------------------------
    // BASS
    // -------------------------
    public void SetBass(float value)
    {
        float intensity = Mathf.Lerp(0.5f, 3f, value);

        glowMaterial.SetColor("_EmissionColor",
            Color.cyan * intensity);
    }

    // -------------------------
    // TREBLE
    // -------------------------
    public void SetTreble(float value)
    {
        float intensity = Mathf.Lerp(1f, 2.5f, value);

        shellMaterial.EnableKeyword("_EMISSION");

        shellMaterial.SetColor(
            "_EmissionColor",
            new Color(0.85f, 0.95f, 1f) * intensity);
    }

    // -------------------------
    // PITCH
    // -------------------------
    public void SetPitch(float value)
    {
        currentRotationSpeed =
            Mathf.Lerp(8f, 60f,
            Mathf.InverseLerp(0.5f, 2f, value));
    }

    public void Pulse(bool active)
    {
        // Intentionally empty.
        // Breathing animation has been removed.
    }
}