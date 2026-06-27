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

    public void SetTargeted(bool targeted)
    {
        if (currentState == InteractionState.Selected ||
            currentState == InteractionState.Grabbed)
        {
            return;
        }
        meshRenderer.material = targeted ? targetedMaterial : idleMaterial;
    }

    public void Select()
    {
        currentState = InteractionState.Selected;

        meshRenderer.material = selectedMaterial;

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

        currentState = InteractionState.Grabbed;

        transform.SetParent(grabPoint);
        transform.localPosition = Vector3.zero;
    }

    public void Release()
    {
        if (currentState != InteractionState.Grabbed)
            return;

        currentState = InteractionState.Selected;

        transform.SetParent(null);
    }
}