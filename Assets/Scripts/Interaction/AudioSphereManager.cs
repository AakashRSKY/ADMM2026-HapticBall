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
    [SerializeField] private AudioSourceData sourceData;
    [SerializeField] private AudioManager audioManager;

    private AudioSphereVisuals visuals;

    [Header("UI")]
    [SerializeField] private AudioControlPanelAnimator panelAnimator;

    private Transform grabPoint;

    [SerializeField] private float smoothTime = 0.15f;
    private Vector3 grabVelocity;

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
            Debug.Log(Vector3.Distance(transform.position, grabPoint.position));

            transform.position = Vector3.SmoothDamp(
                transform.position,
                grabPoint.position,
                ref grabVelocity,
                smoothTime);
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
        if (panelAnimator != null)
        {
            panelAnimator.Show();
            audioManager.SelectSource(sourceData);
        }

        this.grabPoint = grabPoint;

        Debug.Log("GrabPoint = " + (grabPoint != null ? grabPoint.name : "NULL"));
    }

    public void Release()
    {
        if (currentState != InteractionState.Grabbed)
            return;

        ChangeState(InteractionState.Selected);

        if (panelAnimator != null)
        {
            panelAnimator.Hide();
        }

        grabPoint = null;

        transform.SetParent(null);
    }
}