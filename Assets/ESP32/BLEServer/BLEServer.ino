#include <NimBLEDevice.h>
#include <Wire.h>
#include <Adafruit_DRV2605.h>

Adafruit_DRV2605 drv;

// ======================================================
// Configuration
// ======================================================

#define DEVICE_NAME "HapticBallESP32"

#define SERVICE_UUID        "12345678-1234-1234-1234-1234567890AB"
#define CHARACTERISTIC_UUID "87654321-4321-4321-4321-BA0987654321"

// ======================================================
// Server Callbacks
// ======================================================

class ServerCallbacks : public NimBLEServerCallbacks
{
    void onConnect(NimBLEServer* pServer, NimBLEConnInfo& connInfo) override
    {
        Serial.println();
        Serial.println("=================================");
        Serial.println("CLIENT CONNECTED");
        Serial.print("Address: ");
        Serial.println(connInfo.getAddress().toString().c_str());
        Serial.println("=================================");
    }

    void onDisconnect(NimBLEServer* pServer,
                      NimBLEConnInfo& connInfo,
                      int reason) override
    {
        Serial.println();
        Serial.println("=================================");
        Serial.println("CLIENT DISCONNECTED");
        Serial.print("Reason: ");
        Serial.println(reason);
        Serial.println("Restarting advertising...");
        Serial.println("=================================");

        NimBLEDevice::startAdvertising();
    }
};

// ======================================================
// Characteristic Callbacks
// ======================================================

class CharacteristicCallbacks : public NimBLECharacteristicCallbacks
{
    void onWrite(NimBLECharacteristic* pCharacteristic,
                 NimBLEConnInfo& connInfo) override
    {
        std::string value = pCharacteristic->getValue();

        if (!value.empty())
        {
            // Play one haptic click whenever Unity writes to BLE
            drv.setWaveform(0, 47);   // Strong click
            drv.setWaveform(1, 0);    // End of sequence
            drv.go();
        }
    }
};

// ======================================================
// Globals
// ======================================================

NimBLEServer* pServer;
NimBLEService* pService;
NimBLECharacteristic* pCharacteristic;

// ======================================================
// Setup
// ======================================================

void setup()
{
    Serial.begin(115200);
    delay(1000);

    Serial.println();
    Serial.println("=================================");
    Serial.println("HapticBall BLE Server");
    Serial.println("=================================");

    Serial.println("Initializing DRV2605...");

    Wire.begin(8, 9);

    if (!drv.begin())
    {
        Serial.println("ERROR: DRV2605 not found!");

        while (1)
        {
            delay(100);
        }
    }

    drv.selectLibrary(1);
    drv.setMode(DRV2605_MODE_INTTRIG);

    Serial.println("DRV2605 Ready");

    // Initialize BLE
    NimBLEDevice::init(DEVICE_NAME);

    // Create server
    pServer = NimBLEDevice::createServer();
    pServer->setCallbacks(new ServerCallbacks());

    // Create service
    pService = pServer->createService(SERVICE_UUID);

    // Create characteristic
    pCharacteristic = pService->createCharacteristic(
        CHARACTERISTIC_UUID,
        NIMBLE_PROPERTY::READ |
        NIMBLE_PROPERTY::WRITE |
        NIMBLE_PROPERTY::WRITE_NR
    );

    pCharacteristic->setCallbacks(new CharacteristicCallbacks());

    pCharacteristic->setValue("Ready");

    // Start service
    pService->start();

    // Advertising
    NimBLEAdvertising* advertising = NimBLEDevice::getAdvertising();

    advertising->setName(DEVICE_NAME);
    advertising->addServiceUUID(SERVICE_UUID);
    advertising->enableScanResponse(true);

    bool ok = advertising->start();

    Serial.print("Advertising Started: ");
    Serial.println(ok ? "YES" : "NO");

    Serial.print("Device Name: ");
    Serial.println(DEVICE_NAME);

    Serial.print("Service UUID: ");
    Serial.println(SERVICE_UUID);

    Serial.print("Characteristic UUID: ");
    Serial.println(CHARACTERISTIC_UUID);

    Serial.println();
    Serial.println("Waiting for Quest connection...");
}

// ======================================================
// Loop
// ======================================================

void loop()
{
    delay(10);
}