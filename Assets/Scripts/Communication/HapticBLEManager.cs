using System;
using UnityEngine;
using Android.BLE;
using Android.BLE.Commands;

public class HapticBLEManager : MonoBehaviour
{
    public static HapticBLEManager Instance { get; private set; }

    [Header("BLE Identifiers")]
    [SerializeField] private string deviceName = "HapticBallESP32";
    [SerializeField] private string targetDeviceAddress = "90:E5:B1:AE:E6:59";
    [SerializeField] private string serviceUUID = "12345678-1234-1234-1234-1234567890AB";
    [SerializeField] private string characteristicUUID = "87654321-4321-4321-4321-BA0987654321";

    [Header("Streaming")]
    [SerializeField] private float sendInterval = 0.01f; // SLOWED DOWN to 100Hz to prevent BLE traffic jams

    [Header("State")]
    [SerializeField] private bool isConnected = false;
    [SerializeField] private bool isConnecting = false;
    
    public bool IsGrabbed { get; private set; } = false;

    public const int ActuatorCount = 5;
    private readonly byte[] _amplitudes = new byte[ActuatorCount];

    private string _connectedDeviceUuid;
    private ConnectToDevice _connectCommand;
    private float _sendTimer;
    private float _pauseStreamingUntil; 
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
        if (!isConnected) return;
        if (!IsGrabbed) return;

        // Give the DRV2605 chip time to play the one-shot clicks uninterrupted
        if (Time.time < _pauseStreamingUntil) return;

        _sendTimer += Time.deltaTime;
        if (_sendTimer >= sendInterval)
        {
            _sendTimer = 0f;
            SendCurrentAmplitudes();
        }
    }

    public void SetAllAmplitudes(float amplitude01)
    {
        byte byteVal = (byte)Mathf.Clamp(amplitude01 * 255f, 0f, 255f);
        for (int i = 0; i < ActuatorCount; i++)
        {
            _amplitudes[i] = byteVal;
        }
    }

    public void SendGrabPulse()
    {
        Debug.Log("UNITY SENDING GRAB");
        IsGrabbed = true; 
        
        if (!isConnected) return;
        _pauseStreamingUntil = Time.time + 0.25f; // INCREASED to guarantee the chip isn't interrupted

        byte[] packet = new byte[] { 0x01, 255 };
        WriteToCharacteristic write = new WriteToCharacteristic(_connectedDeviceUuid, serviceUUID, characteristicUUID, packet, true);
        BleManager.Instance.FlushQueue();
        BleManager.Instance.QueuePriorityCommand(write); // was: BleManager.Instance.QueueCommand(write);
        // BleManager.Instance.QueueCommand(write);
    }

    public void SendReleasePulse()
    {
        Debug.Log("UNITY SENDING RELEASE");
        IsGrabbed = false; 
        SetAllAmplitudes(0f); 
        
        if (!isConnected) return;
        _pauseStreamingUntil = Time.time + 0.25f; // INCREASED to guarantee the chip isn't interrupted

        byte[] packet = new byte[] { 0x02, 255 };
        WriteToCharacteristic write = new WriteToCharacteristic(_connectedDeviceUuid, serviceUUID, characteristicUUID, packet, true);
        BleManager.Instance.FlushQueue();
        BleManager.Instance.QueuePriorityCommand(write); // was: BleManager.Instance.QueueCommand(write);
        // BleManager.Instance.QueueCommand(write);
    }

    private void StartScan()
    {
        isConnecting = true;
        DiscoverDevices discover = new DiscoverDevices(OnDeviceFound, 10000);
        BleManager.Instance.QueueCommand(discover);
    }

    private void OnDeviceFound(string deviceUuid, string name)
    {
        if (isConnected || !isConnecting) return;
        if (deviceUuid.Equals(targetDeviceAddress, StringComparison.OrdinalIgnoreCase))
        {
            _connectedDeviceUuid = deviceUuid;
            _connectCommand = new ConnectToDevice(deviceUuid, OnConnected, OnDisconnected, null, null);
            BleManager.Instance.QueueCommand(_connectCommand);
        }
    }

    private void OnDisconnected(string device)
    {
        isConnected = false;
        Debug.Log($"DISCONNECTED : {device}");
    }

    private void OnConnected(string deviceUuid)
    {
        isConnected = true;
        isConnecting = false;
        Debug.Log($"[HapticBLE] CONNECTED TO ESP32 : {deviceUuid}");
    }

    //private float _lastAmplitudeSendTime = -999f;
    //private const float MIN_AMPLITUDE_SEND_GAP = 0.08f; // don't send more than ~12x/sec

    private void SendCurrentAmplitudes()
    {
        if (string.IsNullOrEmpty(_connectedDeviceUuid)) return;

        // Skip this tick if we sent too recently — lets the queue drain
        //if (Time.time - _lastAmplitudeSendTime < MIN_AMPLITUDE_SEND_GAP) return;
        //_lastAmplitudeSendTime = Time.time;

        byte[] packet = new byte[ActuatorCount + 1];
        packet[0] = 0xAA;
        Array.Copy(_amplitudes, 0, packet, 1, ActuatorCount);

        WriteToCharacteristic write = new WriteToCharacteristic(
            _connectedDeviceUuid, serviceUUID, characteristicUUID, packet, true); // no response
        BleManager.Instance.QueueCommand(write);
    }

    public void Disconnect()
    {
        _connectCommand?.Disconnect();
        isConnected = false;
    }
}