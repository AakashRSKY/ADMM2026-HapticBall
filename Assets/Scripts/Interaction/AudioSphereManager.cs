using UnityEngine;
using TMPro;

public class AudioSphereManager : MonoBehaviour
{
    [Header("Orb Renderers")]
    [SerializeField] private MeshRenderer coreRenderer;
    [SerializeField] private MeshRenderer shellRenderer;
    [SerializeField] private MeshRenderer glowRenderer;

    [SerializeField] private AudioSourceData sourceData;
    public AudioSourceData SourceData => sourceData;
    [SerializeField] private Transform panelAnchor;

    [SerializeField] private GameObject nameCanvas;
    [SerializeField] private TMP_Text nameLabel;
    
    [Header("Managers")]
    [SerializeField] private AudioManager audioManager;

    private AudioSphereVisuals visuals;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private InteractionManager interactionManager;

    private Vector3 originalScale;

    [Header("Scale")]
    [SerializeField] private float idleScaleMultiplier = 1f;
    [SerializeField] private float scaleSmoothSpeed = 8f;

    private bool returningHome;

    [Header("UI")]
    [SerializeField] private AudioControlPanelAnimator panelAnimator;

    private Transform grabPoint;

    [SerializeField] private float smoothTime = 0.15f;
    private Vector3 grabVelocity;

    private InteractionState currentState = InteractionState.Idle;

    private Rigidbody rb;

    private void Awake()
    {
        interactionManager = FindAnyObjectByType<InteractionManager>();
        visuals = GetComponent<AudioSphereVisuals>();
        ChangeState(InteractionState.Idle);

        if (rb != null)
            rb.useGravity = false; // orbs shouldn't fall under gravity
    }

    private void Start()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;

        originalScale = transform.localScale;

        transform.localScale = originalScale * idleScaleMultiplier;

        if (sourceData != null)
        {
            nameLabel.text = sourceData.deviceName;
        }
    }

    private void Update()
    {
        // Move while grabbed
        /* if (currentState == InteractionState.Grabbed && grabPoint != null)
        {
            transform.position = Vector3.SmoothDamp(
                transform.position,
                grabPoint.position,
                ref grabVelocity,
                smoothTime);
        }*/

        // Return home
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

        // Scale behaviour
        Vector3 targetScale = originalScale;
            /*currentState == InteractionState.Grabbed
            ? originalScale
            : originalScale * idleScaleMultiplier;*/

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.deltaTime * scaleSmoothSpeed);
    }

    public void ReturnHome()
    {
        grabPoint = null;
        returningHome = true;

        if (rb != null)
            rb.isKinematic = true;

        ChangeState(InteractionState.Idle);

        if (panelAnimator != null)
        {
            panelAnimator.Hide();

        }
    }

    // Wire this to "When Select" on the Interactable Unity Event Wrapper
    public void OnGrabbedISDK()
    {
        Grab(null); // grabPoint no longer needed for position; ISDK handles that now
    }

    // Wire this to "When Unselect" on the Interactable Unity Event Wrapper
    public void OnReleasedISDK()
    {
        Release();
    }

    private void ChangeState(InteractionState newState)
    {
        currentState = newState;

        if (visuals != null)
        {
            visuals.SetState(currentState);
        }

        Debug.Log($"State changed to {currentState}");
    }

    public void SetTargeted(bool targeted)
    {
        if (currentState == InteractionState.Grabbed)
            return;
        
        if (nameCanvas != null)
        nameCanvas.SetActive(targeted);

        ChangeState(targeted ?
            InteractionState.Targeted :
            InteractionState.Idle);
    }

    public bool IsGrabbed()
    {
        return currentState == InteractionState.Grabbed;
    }

    public void Grab(Transform grabPoint)
    {
        if (currentState == InteractionState.Grabbed)
            return;

        ChangeState(InteractionState.Grabbed);
        interactionManager.SetCurrentGrabbedOrb(this);
        audioManager.SelectSource(sourceData);

        if (panelAnimator != null)
        {
            panelAnimator.Show(panelAnchor);
        }

        if (nameCanvas != null)
        nameCanvas.SetActive(false);

        this.grabPoint = grabPoint;

        Debug.Log("GrabPoint = " + (grabPoint != null ? grabPoint.name : "NULL"));
    }

    public void Release()
    {
        if (currentState != InteractionState.Grabbed)
            return;
        
        if (nameCanvas != null)
        nameCanvas.SetActive(false);

        ReturnHome();
    }

    public void Deselect()
    {
        if(currentState == InteractionState.Grabbed)
            ReturnHome();

        ChangeState(InteractionState.Idle);
    }

    public void SetHomePosition(Vector3 position)
    {
        originalPosition = position;
    }
}