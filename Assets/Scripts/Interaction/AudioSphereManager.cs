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
    
    [Header("Managers")]
    [SerializeField] private AudioManager audioManager;

    private AudioSphereVisuals visuals;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private InteractionManager interactionManager;

    private bool returningHome;

    [Header("UI")]
    [SerializeField] private AudioControlPanelAnimator panelAnimator;

    private Transform grabPoint;

    [SerializeField] private float smoothTime = 0.15f;
    private Vector3 grabVelocity;

    private InteractionState currentState = InteractionState.Idle;

    private void Awake()
    {
        interactionManager = FindAnyObjectByType<InteractionManager>();
        visuals = GetComponent<AudioSphereVisuals>();
        ApplyMaterial(idleMaterial);
    }

    private void Start()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;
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

        if (returningHome)
        {
            transform.position = Vector3.SmoothDamp(
                transform.position,
                originalPosition,
                ref grabVelocity,
                smoothTime);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                originalRotation,
                Time.deltaTime * 8f);

            if (Vector3.Distance(transform.position, originalPosition) < 0.01f)
            {
                returningHome = false;
            }
        }
    }

    public void ReturnHome()
    {
        grabPoint = null;

        returningHome = true;

        ChangeState(InteractionState.Idle);

        if (panelAnimator != null)
        {
            panelAnimator.Hide();

            panelAnimator.transform.SetParent(null);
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
        interactionManager.SetCurrentSelectedOrb(this);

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
        interactionManager.SetCurrentGrabbedOrb(this);

        if (panelAnimator != null)
        {
            panelAnimator.Show();
            audioManager.SelectSource(sourceData);
            panelAnimator.transform.SetParent(transform);
            panelAnimator.transform.localPosition = new Vector3(-1.5f, 0.15f, 0f);
            panelAnimator.transform.localRotation = Quaternion.identity;
        }

        this.grabPoint = grabPoint;

        Debug.Log("GrabPoint = " + (grabPoint != null ? grabPoint.name : "NULL"));
    }

    public void Release()
    {
        if (currentState != InteractionState.Grabbed)
            return;

        ReturnHome();
    }

    public void Deselect()
    {
        if(currentState == InteractionState.Grabbed)
            ReturnHome();

        ChangeState(InteractionState.Idle);
    }
}