using System.Collections.Generic;
using UnityEngine;

public class OrbPositionManager : MonoBehaviour
{
    [Header("Randomization")]
    [SerializeField] private bool randomizePositions = false;

    [Header("Spawn Area")]

    // Distance from the user to the center of the spawn area
    [SerializeField] private float forwardDistance = 2.0f;

    // Size of the rectangular spawn area
    [SerializeField] private float areaWidth = 2.0f;
    [SerializeField] private float areaDepth = 2.0f;

    // Comfortable grabbing height
    [SerializeField] private float minHeight = 1.2f;
    [SerializeField] private float maxHeight = 1.6f;

    // Prevent overlapping
    [SerializeField] private float minimumSpacing = 0.45f;

    // Number of attempts to find a valid position
    [SerializeField] private int maxPlacementAttempts = 50;

    public void RandomizeOrbPositions()
    {
        AudioSphereManager[] orbs = FindObjectsByType<AudioSphereManager>();

        int count = orbs.Length;

        Transform cameraTransform = Camera.main.transform;

        // Center of the spawn area
        Vector3 spawnCenter =
            cameraTransform.position +
            cameraTransform.forward * forwardDistance;

        List<Vector3> usedPositions = new();

        foreach (AudioSphereManager orb in orbs)
        {
            Vector3 position = Vector3.zero;
            bool validPosition = false;

            for (int attempt = 0; attempt < maxPlacementAttempts; attempt++)
            {
                float x = Random.Range(-areaWidth / 2f, areaWidth / 2f);
                float z = Random.Range(0f, areaDepth);
                float y = Random.Range(minHeight, maxHeight);

                position =
                    spawnCenter +
                    cameraTransform.right * x +
                    cameraTransform.forward * z;

                position.y = y;

                validPosition = true;

                foreach (Vector3 used in usedPositions)
                {
                    if (Vector3.Distance(position, used) < minimumSpacing)
                    {
                        validPosition = false;
                        break;
                    }
                }

                if (validPosition)
                    break;
            }

            usedPositions.Add(position);

            orb.transform.position = position;
            orb.SetHomePosition(position);

            Debug.Log($"{orb.name} spawned at {position}");
        }
    }
}