using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    public static InteractionManager Instance;

    private AudioSphereManager selectedSphere;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Debug.Log("InteractionManager initialized.");
    }

    public void SelectSphere(AudioSphereManager sphere)
    {
        if (selectedSphere == sphere)
            return;

        selectedSphere = sphere;
        selectedSphere.Select();
    }

    public AudioSphereManager GetSelectedSphere()
    {
        return selectedSphere;
    }
}