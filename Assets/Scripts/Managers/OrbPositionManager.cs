using System.Collections.Generic;
using UnityEngine;

public class OrbPositionManager : MonoBehaviour
{
    [Header("Randomization")]
    [SerializeField] private bool randomizePositions = false;

    [Header("Spawn Area")]
    [SerializeField] private float minDistance = 1.5f;
    [SerializeField] private float maxDistance = 2.5f;

    [SerializeField] private float minAngle = -45f;
    [SerializeField] private float maxAngle = 45f;

    [SerializeField] private float randomAngleOffset = 6f;

    [SerializeField] private float minHeight = 1.2f;
    [SerializeField] private float maxHeight = 1.8f;

    public void RandomizeOrbPositions()
    {
        AudioSphereManager[] orbs = FindObjectsByType<AudioSphereManager>();

        int count = orbs.Length;

        // Create evenly spaced angle slots
        List<float> angleSlots = new List<float>();

        if (count == 1)
        {
            angleSlots.Add(0f);
        }
        else
        {
            float step = (maxAngle - minAngle) / (count - 1);

            for (int i = 0; i < count; i++)
            {
                angleSlots.Add(minAngle + step * i);
            }
        }

        // Shuffle slots
        for (int i = 0; i < angleSlots.Count; i++)
        {
            int randomIndex = Random.Range(i, angleSlots.Count);

            (angleSlots[i], angleSlots[randomIndex]) =
                (angleSlots[randomIndex], angleSlots[i]);
        }

        Transform cameraTransform = Camera.main.transform;

        for (int i = 0; i < count; i++)
        {
            float angle =
                angleSlots[i] +
                Random.Range(-randomAngleOffset, randomAngleOffset);

            float distance = Random.Range(minDistance, maxDistance);
            float height = Random.Range(minHeight, maxHeight);

            float radians = angle * Mathf.Deg2Rad;

            Vector3 direction =
                cameraTransform.forward * Mathf.Cos(radians) +
                cameraTransform.right * Mathf.Sin(radians);

            Vector3 position =
                cameraTransform.position +
                direction * distance;

            position.y = height;

            orbs[i].transform.position = position;
            Debug.Log($"{orbs[i].name} | ID={orbs[i].GetInstanceID()} | Pos={orbs[i].transform.position}");
            orbs[i].SetHomePosition(position);
        }
    }
}