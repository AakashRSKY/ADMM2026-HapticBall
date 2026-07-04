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

    [Header("Interaction States")]
    [SerializeField] private float idleRotationMultiplier = 1.0f;
    [SerializeField] private float targetedRotationMultiplier = 0.85f;
    [SerializeField] private float grabbedRotationMultiplier = 0.55f;

    private Material coreMaterial;
    private Material shellMaterial;
    private Material glowMaterial;

    private float currentRotationSpeed;
    private float stateRotationMultiplier = 1f;

    private InteractionState currentState = InteractionState.Idle;

    private void Awake()
    {
        coreMaterial = coreRenderer.material;
        shellMaterial = shellRenderer.material;
        glowMaterial = glowRenderer.material;

        currentRotationSpeed = baseRotationSpeed;

        SetState(InteractionState.Idle);
    }

    private void Update()
    {
        if (shell != null)
        {
            shell.Rotate(
                0f,
                currentRotationSpeed * stateRotationMultiplier * Time.deltaTime,
                0f,
                Space.Self);
        }
    }

    // =====================================================
    // INTERACTION STATE
    // =====================================================

    public void SetState(InteractionState state)
    {
        currentState = state;

        switch (state)
        {
            case InteractionState.Idle:

                stateRotationMultiplier = idleRotationMultiplier;

                break;

            case InteractionState.Targeted:

                stateRotationMultiplier = targetedRotationMultiplier;

                break;

            case InteractionState.Grabbed:

                stateRotationMultiplier = grabbedRotationMultiplier;

                break;

            case InteractionState.ForceFeedback:

                stateRotationMultiplier = grabbedRotationMultiplier;

                break;

            case InteractionState.Releasing:

                stateRotationMultiplier = targetedRotationMultiplier;

                break;
        }
    }

    // =====================================================
    // AUDIO PARAMETERS
    // =====================================================

    // Volume -> Core Brightness
    public void SetVolume(float value)
    {
        float intensity = Mathf.Lerp(1f, 4f, value);

        coreMaterial.EnableKeyword("_EMISSION");
        coreMaterial.SetColor(
            "_EmissionColor",
            Color.yellow * intensity);
    }

    // Bass -> Glow Strength
    public void SetBass(float value)
    {
        float intensity = Mathf.Lerp(0.5f, 3f, value);

        glowMaterial.EnableKeyword("_EMISSION");
        glowMaterial.SetColor(
            "_EmissionColor",
            Color.cyan * intensity);
    }

    // Treble -> Shell Emission
    public void SetTreble(float value)
    {
        float intensity = Mathf.Lerp(1f, 2.5f, value);

        shellMaterial.EnableKeyword("_EMISSION");
        shellMaterial.SetColor(
            "_EmissionColor",
            new Color(0.85f, 0.95f, 1f) * intensity);
    }

    // Pitch -> Rotation Speed
    public void SetPitch(float value)
    {
        currentRotationSpeed = Mathf.Lerp(
            8f,
            60f,
            Mathf.InverseLerp(0.5f, 2f, value));
    }

    // Legacy method kept so nothing else breaks
    public void Pulse(bool active)
    {
        // Intentionally empty.
    }
}