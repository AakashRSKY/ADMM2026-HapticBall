using UnityEngine;

public class AudioOrbAnimator : MonoBehaviour
{
    [Header("Rings")]
    [SerializeField] private Transform ring1;
    [SerializeField] private Transform ring2;
    [SerializeField] private Transform ring3;

    [Header("Swirls")]
    [SerializeField] private Transform swirl1;
    [SerializeField] private Transform swirl2;
    [SerializeField] private Transform swirl3;

    [Header("Rotation Speeds")]
    [SerializeField] private float ring1Speed = 40f;
    [SerializeField] private float ring2Speed = -30f;
    [SerializeField] private float ring3Speed = 20f;

    [SerializeField] private float swirl1Speed = 18f;
    [SerializeField] private float swirl2Speed = -24f;
    [SerializeField] private float swirl3Speed = 12f;

    private void Update()
    {
        RotatePart(ring1, Vector3.up, ring1Speed);
        RotatePart(ring2, Vector3.right, ring2Speed);
        RotatePart(ring3, Vector3.forward, ring3Speed);

        RotatePart(swirl1, Vector3.up, swirl1Speed);
        RotatePart(swirl2, Vector3.up, swirl2Speed);
        RotatePart(swirl3, Vector3.up, swirl3Speed);
    }

    private void RotatePart(Transform part, Vector3 axis, float speed)
    {
        if (part == null)
            return;

        part.Rotate(axis, speed * Time.deltaTime, Space.Self);
    }
}