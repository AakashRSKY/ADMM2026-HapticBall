using System;
using System.Text;
using UnityEngine;
using Android.BLE;
using Android.BLE.Commands;

/// <summary>
/// Streams continuous haptic amplitude values from Unity (Quest) to an ESP32-S3
/// over BLE.
/// </summary>
public class HapticBLEManager : MonoBehaviour
{
    public static HapticBLEManager Instance { get; private set; }

    [Header("BLE Identifiers")]
    [SerializeField] private string deviceName = "HapticBallESP32";
    [SerializeField] private string targetDeviceAddress = "90:E5:B1:AE:E6:59";

    [SerializeField] private string serviceUUID =
        "12345678-1234-1234-1234-1234567890AB";

    [SerializeField] private string characteristicUUID =
        "87654321-4321-4321-4321-BA0987654321";

    [Header("Streaming")]
    [SerializeField] private float sendInterval = 0.02f;

    [Header("State")]
    [SerializeField] private bool isConnected = false;
    [SerializeField] private bool isConnecting = false;

    public const int ActuatorCount = 5;

    private readonly byte[] _amplitudes = new byte[ActuatorCount];

    private string _connectedDeviceUuid;
    private ConnectToDevice _connectCommand;
    private float _sendTimer;

    private BLEPermissionRequester _permissionRequester;

    public bool IsConnected => isConnected;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        StartCoroutine(RequestPermissionsThenInit());
    }

    private System.Collections.IEnumerator RequestPermissionsThenInit()
    {
        _permissionRequester = GetComponent<BLEPermissionRequester>();

        if (_permissionRequester == null)
            _permissionRequester = gameObject.AddComponent<BLEPermissionRequester>();

        yield return StartCoroutine(_permissionRequester.RequestPermissions());

        if (!_permissionRequester.AllPermissionsGranted)
        {
            Debug.LogError("[HapticBLE] Bluetooth permissions denied.");
            yield break;
        }

        BleManager manager = BleManager.Instance;

        AndroidUIThreadDispatcher.RunOnUiThread(() =>
        {
            manager.Initialize();
            StartScan();
        });
    }

    private void Update()
    {
        /*if (isConnected)
        {
            float value = (Mathf.Sin(Time.time * 2f) + 1f) * 0.5f;

            SetAllAmplitudes(new float[]
            {
                value,
                value,
                value,
                value,
                value
            });
        }

        if (!isConnected)
            return;

        _sendTimer += Time.deltaTime;

        if (_sendTimer >= sendInterval)
        {
            _sendTimer = 0f;
            SendCurrentAmplitudes();
        }*/
    }

    // ===========================================================
    // Public API
    // ===========================================================

    public void SetActuatorAmplitude(int actuatorIndex, float amplitude01)
    {
        if (actuatorIndex < 0 || actuatorIndex >= ActuatorCount)
            return;

        _amplitudes[actuatorIndex] =
            (byte)Mathf.Clamp(amplitude01 * 255f, 0f, 255f);
    }

    public void SetAllAmplitudes(float[] amplitudes01)
    {
        int count = Mathf.Min(amplitudes01.Length, ActuatorCount);

        for (int i = 0; i < count; i++)
        {
            _amplitudes[i] =
                (byte)Mathf.Clamp(amplitudes01[i] * 255f, 0f, 255f);
        }
    }

    // ===========================================================
    // BLE
    // ===========================================================

    private void StartScan()
    {
        isConnecting = true;

        Debug.Log("[HapticBLE] Starting BLE scan...");

        DiscoverDevices discover =
            new DiscoverDevices(OnDeviceFound, 10000);

        BleManager.Instance.QueueCommand(discover);
    }

    private void OnDeviceFound(string deviceUuid, string name)
    {
        Debug.Log("====================================");
        Debug.Log($"FOUND DEVICE");
        Debug.Log($"Name    : '{name}'");
        Debug.Log($"Address : '{deviceUuid}'");
        Debug.Log("====================================");

        if (isConnected || !isConnecting)
            return;

        if (deviceUuid.Equals(targetDeviceAddress, StringComparison.OrdinalIgnoreCase))
        {
            Debug.Log("########################################");
            Debug.Log("###### ESP32 FOUND - CONNECTING ########");
            Debug.Log("########################################");

            _connectedDeviceUuid = deviceUuid;

            _connectCommand = new ConnectToDevice(
                deviceUuid,
                OnConnected,
                OnDisconnected,
                OnServiceDiscovered,
                OnCharacteristicDiscovered
            );

            BleManager.Instance.QueueCommand(_connectCommand);
        }
    }

    private void OnDisconnected(string device)
    {
        Debug.Log($"DISCONNECTED : {device}");
    }

    private void OnServiceDiscovered(string device, string service)
    {
        Debug.Log($"SERVICE : {service}");
    }

    private void OnCharacteristicDiscovered(string device, string service, string characteristic)
    {
        Debug.Log($"CHARACTERISTIC : {characteristic}");
    }

    private void OnConnected(string deviceUuid)
    {
        isConnected = true;
        isConnecting = false;

        Debug.Log("====================================");
        Debug.Log("[HapticBLE] CONNECTED TO ESP32");
        Debug.Log($"Address : {deviceUuid}");
        Debug.Log("====================================");

        SendCurrentAmplitudes();
    }

    private void SendCurrentAmplitudes()
    {
        if (string.IsNullOrEmpty(_connectedDeviceUuid))
            return;

        byte[] packet = new byte[ActuatorCount + 1];

        packet[0] = 0xAA;

        Array.Copy(
            _amplitudes,
            0,
            packet,
            1,
            ActuatorCount);

        WriteToCharacteristic write =
            new WriteToCharacteristic(
                _connectedDeviceUuid,
                serviceUUID,
                characteristicUUID,
                packet,
                customGatt: true);

        BleManager.Instance.QueueCommand(write);
    }

    public void Disconnect()
    {
        _connectCommand?.Disconnect();

        isConnected = false;
    }

    public void SendGrabPulse()
    {
        if (!isConnected)
            return;

        byte[] packet = new byte[]
        {
            0x01,   // Grab command
            255     // Full strength
        };

        WriteToCharacteristic write =
            new WriteToCharacteristic(
                _connectedDeviceUuid,
                serviceUUID,
                characteristicUUID,
                packet,
                customGatt: true);

        Debug.Log("SEND GRAB");
        BleManager.Instance.QueueCommand(write);
    }

    public void SendReleasePulse()
    {
        if (!isConnected)
            return;

        byte[] packet = new byte[]
        {
            0x02,   // Release command
            255
        };

        WriteToCharacteristic write =
            new WriteToCharacteristic(
                _connectedDeviceUuid,
                serviceUUID,
                characteristicUUID,
                packet,
                customGatt: true);

        Debug.Log("SEND RELEASE");
        BleManager.Instance.QueueCommand(write);
    }
}