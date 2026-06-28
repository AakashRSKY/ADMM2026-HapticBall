using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    public static InteractionManager Instance;

    private AudioSphereManager selectedSphere;
    private AudioSphereManager currentGrabbedOrb;
    private AudioSphereManager currentSelectedOrb;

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

    public void SetCurrentGrabbedOrb(AudioSphereManager orb)
    {
        if (currentGrabbedOrb != null &&
            currentGrabbedOrb != orb)
        {
            currentGrabbedOrb.ReturnHome();
        }

        currentGrabbedOrb = orb;
    }

    public void SetCurrentSelectedOrb(AudioSphereManager orb)
    {
        if (currentSelectedOrb != null &&
            currentSelectedOrb != orb)
        {
            currentSelectedOrb.Deselect();
        }

        currentSelectedOrb = orb;
    }
}