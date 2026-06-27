using UnityEngine;

public class AudioSphereManager : MonoBehaviour
{
    [Header("Materials")]
    [SerializeField] private Material idleMaterial;
    [SerializeField] private Material targetedMaterial;
    [SerializeField] private Material selectedMaterial;

    private MeshRenderer meshRenderer;

    private InteractionState currentState = InteractionState.Idle;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.material = idleMaterial;
    }

    private void ChangeState(InteractionState newState)
    {
        currentState = newState;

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
                break;

            case InteractionState.ForceFeedback:
                meshRenderer.material = selectedMaterial;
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

        transform.SetParent(grabPoint);
        transform.localPosition = Vector3.zero;
    }

    public void Release()
    {
        if (currentState != InteractionState.Grabbed)
            return;

        ChangeState(InteractionState.Selected);

        transform.SetParent(null);
    }
}