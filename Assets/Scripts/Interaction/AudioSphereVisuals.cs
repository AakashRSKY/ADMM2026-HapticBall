using UnityEngine;

public class AudioSphereVisuals : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] private Transform shell;
    [SerializeField] private float baseRotationSpeed = 20f;

    private AudioOrbAnimator orbAnimator;

    private float currentRotationSpeed;
    private float stateRotationMultiplier = 1f;

    private void Awake()
    {
        orbAnimator = GetComponent<AudioOrbAnimator>();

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

    public void SetState(InteractionState state)
    {
        switch (state)
        {
            case InteractionState.Idle:

                stateRotationMultiplier = 16f;

                if (orbAnimator != null)
                    orbAnimator.SetSpeedMultiplier(16f);

                break;

            case InteractionState.Targeted:

                stateRotationMultiplier = 5f;

                if (orbAnimator != null)
                    orbAnimator.SetSpeedMultiplier(5f);

                break;

            case InteractionState.Grabbed:

                stateRotationMultiplier = 0.45f;

                if (orbAnimator != null)
                    orbAnimator.SetSpeedMultiplier(0.45f);

                break;

            case InteractionState.ForceFeedback:

                if (orbAnimator != null)
                    orbAnimator.SetSpeedMultiplier(0.45f);

                break;

            case InteractionState.Releasing:

                if (orbAnimator != null)
                    orbAnimator.SetSpeedMultiplier(5f);

                break;
        }
    }

    public void Pulse(bool active)
    {
        // Reserved for future use.
    }
}