using UnityEngine;

public class AudioSphereManager : MonoBehaviour
{
    [Header("Materials")]
    [SerializeField] private Material idleMaterial;
    [SerializeField] private Material targetedMaterial;
    [SerializeField] private Material selectedMaterial;

    [Header("Orb Renderers")]
    [SerializeField] private MeshRenderer coreRenderer;
    [SerializeField] private MeshRenderer shellRenderer;
    [SerializeField] private MeshRenderer glowRenderer;

    private AudioSphereVisuals visuals;

    private Transform grabPoint;
    private float grabSpeed = 6f;

    private InteractionState currentState = InteractionState.Idle;

    private void Awake()
    {
        visuals = GetComponent<AudioSphereVisuals>();

        ApplyMaterial(idleMaterial);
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

    private void ApplyMaterial(Material material)
    {
        Debug.Log("ApplyMaterial called");

        if (coreRenderer == null)
        {
            Debug.LogError("Core Renderer is NULL!");
            return;
        }

        Debug.Log("Applying material: " + material.name);

        coreRenderer.material = material;
    }

    private void ChangeState(InteractionState newState)
    {
        currentState = newState;

        visuals.Pulse(false);

        switch (currentState)
        {
            case InteractionState.Idle:
                ApplyMaterial(idleMaterial);
                break;

            case InteractionState.Targeted:
                ApplyMaterial(targetedMaterial);
                break;

            case InteractionState.Selected:
                ApplyMaterial(selectedMaterial);
                break;

            case InteractionState.Grabbed:
                ApplyMaterial(selectedMaterial);
                visuals.Pulse(true);
                break;

            case InteractionState.ForceFeedback:
                ApplyMaterial(selectedMaterial);
                visuals.Pulse(true);
                break;

            case InteractionState.Releasing:
                ApplyMaterial(selectedMaterial);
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