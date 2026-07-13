using System.Collections;
using UnityEngine;
using UnityEngine.Android;

/// <summary>
/// Requests Android 12+ BLE runtime permissions using Unity's proper
/// PermissionCallbacks API, which waits for the actual user response
/// instead of guessing a fixed delay (the previous version's bug —
/// it checked HasUserAuthorizedPermission() only 0.5s after requesting,
/// long before the user could realistically respond to the VR dialog).
/// </summary>
public class BLEPermissionRequester : MonoBehaviour
{
    private const string BluetoothScan = "android.permission.BLUETOOTH_SCAN";
    private const string BluetoothConnect = "android.permission.BLUETOOTH_CONNECT";

    public bool AllPermissionsGranted { get; private set; }
    public bool RequestFinished { get; private set; }

    private int _pendingCount;
    private bool _anyDenied;

    public IEnumerator RequestPermissions()
    {
        RequestFinished = false;
        AllPermissionsGranted = false;

#if UNITY_ANDROID && !UNITY_EDITOR
        var toRequest = new System.Collections.Generic.List<string>();

        if (!Permission.HasUserAuthorizedPermission(BluetoothScan))
            toRequest.Add(BluetoothScan);

        if (!Permission.HasUserAuthorizedPermission(BluetoothConnect))
            toRequest.Add(BluetoothConnect);

        if (toRequest.Count == 0)
        {
            // Already granted from a previous run
            AllPermissionsGranted = true;
            RequestFinished = true;
            yield break;
        }

        _pendingCount = toRequest.Count;
        _anyDenied = false;

        var callbacks = new PermissionCallbacks();
        callbacks.PermissionGranted += (permissionName) =>
        {
            Debug.Log("[BLEPermissionRequester] Granted: " + permissionName);
            _pendingCount--;
        };
        callbacks.PermissionDenied += (permissionName) =>
        {
            Debug.LogWarning("[BLEPermissionRequester] Denied: " + permissionName);
            _anyDenied = true;
            _pendingCount--;
        };
        callbacks.PermissionDeniedAndDontAskAgain += (permissionName) =>
        {
            Debug.LogError("[BLEPermissionRequester] Denied permanently (Don't ask again): " + permissionName +
                            ". User must enable it manually in Settings > Apps > [Your App] > Permissions.");
            _anyDenied = true;
            _pendingCount--;
        };

        Permission.RequestUserPermissions(toRequest.ToArray(), callbacks);

        // Actually WAIT for the user to respond, instead of guessing a fixed delay.
        // Add a generous timeout so we don't hang forever if the dialog is somehow dismissed
        // without firing a callback (rare, but possible on some OEM/Android skins).
        float elapsed = 0f;
        const float timeout = 30f;

        while (_pendingCount > 0 && elapsed < timeout)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (elapsed >= timeout)
        {
            Debug.LogError("[BLEPermissionRequester] Timed out waiting for permission dialog response.");
        }

        AllPermissionsGranted = !_anyDenied &&
            Permission.HasUserAuthorizedPermission(BluetoothScan) &&
            Permission.HasUserAuthorizedPermission(BluetoothConnect);

        if (!AllPermissionsGranted)
        {
            Debug.LogError("[BLEPermissionRequester] BLUETOOTH_SCAN/CONNECT not granted. " +
                            "BLE will not function until the user grants these.");
        }
#else
        AllPermissionsGranted = true;
        yield return null;
#endif

        RequestFinished = true;
    }
}