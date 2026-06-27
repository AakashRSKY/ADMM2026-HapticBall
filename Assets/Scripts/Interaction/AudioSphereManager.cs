using UnityEngine;

public class AudioSphereManager : MonoBehaviour
{
    [Header("Materials")]
    [SerializeField] private Material idleMaterial;
    [SerializeField] private Material targetedMaterial;
    [SerializeField] private Material selectedMaterial;

    private MeshRenderer meshRenderer;

    private bool isSelected = false;
    private bool isGrabbed = false;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.material = idleMaterial;
    }

    public void SetTargeted(bool targeted)
    {
        if (isSelected)
        {
            return; // Do not change material if already selected
        }
        meshRenderer.material = targeted ? targetedMaterial : idleMaterial;
    }

    public void Select()
    {
        isSelected = true;
        meshRenderer.material = selectedMaterial;
        Debug.Log($"{gameObject.name} selected.");
    }

    public bool IsSelected()
    {
        return isSelected;
    }

    public void Grab(Transform grabPoint)
    {
        if (!isSelected)
            return;

        isGrabbed = true;

        transform.SetParent(grabPoint);
        transform.localPosition = Vector3.zero;
    }

    public void Release()
    {
        if (!isGrabbed)
            return;

        isGrabbed = false;

        transform.SetParent(null);
    }
}