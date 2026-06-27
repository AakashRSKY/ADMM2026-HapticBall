using UnityEngine;

public class AudioSphereManager : MonoBehaviour
{
    [Header("Materials")]
    [SerializeField] private Material idleMaterial;
    [SerializeField] private Material targetedMaterial;
    [SerializeField] private Material selectedMaterial;

    private MeshRenderer meshRenderer;
    private AudioSphereVisuals visuals;

    private Transform grabPoint;
    private float grabSpeed = 6f;

    private InteractionState currentState = InteractionState.Idle;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.material = idleMaterial;
        visuals = GetComponent<AudioSphereVisuals>();
    }

    private void Update()
    {
        if (currentState == InteractionState.Grabbed && grabPoint != null)
        {
            transform.position = Vector3.Lerp(
                transform.position,
                grabPoint.position,
                grabSpeed * Time.deltaTime);
        }
    }

    private void ChangeState(InteractionState newState)
    {
        currentState = newState;

        // Stop pulsing by default
        visuals.Pulse(false);

        switch (currentState)
        {
            case InteractionState.Idle:
                meshRenderer.material = idleMaterial;
                break;

            case InteractionState.Targeted:
                meshRenderer.material = targetedMaterial;
                break;

            case InteractionState.Selected:
                meshRenderer.material = selectedMaterial;
                break;

            case InteractionState.Grabbed:
                meshRenderer.material = selectedMaterial;
                visuals.Pulse(true);
                break;

            case InteractionState.ForceFeedback:
                meshRenderer.material = selectedMaterial;
                visuals.Pulse(true);
                break;

            case InteractionState.Releasing:
                meshRenderer.material = selectedMaterial;
                break;
        }

        Debug.Log($"State changed to {currentState}");
    }

    public void SetTargeted(bool targeted)
    {
        if (currentState == InteractionState.Selected ||
            currentState == InteractionState.Grabbed)
        {
            return;
        }

        if (targeted)
            ChangeState(InteractionState.Targeted);
        else
            ChangeState(InteractionState.Idle);
    }

    public void Select()
    {
        ChangeState(InteractionState.Selected);

        Debug.Log($"{gameObject.name} selected.");
    }

    public bool IsSelected()
    {
        return currentState == InteractionState.Selected ||
            currentState == InteractionState.Grabbed;
    }

    public void Grab(Transform grabPoint)
    {
        if (currentState != InteractionState.Selected)
            return;

        ChangeState(InteractionState.Grabbed);

        this.grabPoint = grabPoint;
    }

    public void Release()
    {
        if (currentState != InteractionState.Grabbed)
            return;

        ChangeState(InteractionState.Selected);
        grabPoint = null;

        transform.SetParent(null);
    }
}