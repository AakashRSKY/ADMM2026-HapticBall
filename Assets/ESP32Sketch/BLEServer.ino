#include <NimBLEDevice.h>
#include <Wire.h>
#include <Adafruit_DRV2605.h>
#include <ESP32Servo.h>

// ======================================================
// Configuration
// ======================================================

#define DEVICE_NAME "HapticBallESP32"
#define SERVICE_UUID        "12345678-1234-1234-1234-1234567890AB"
#define CHARACTERISTIC_UUID "87654321-4321-4321-4321-BA0987654321"

#define TCAADDR 0x70
#define ACTUATOR_COUNT 5

Adafruit_DRV2605 drv;
Servo hapticServo;

bool drv_ready[ACTUATOR_COUNT] = {false};
uint8_t current_mode[ACTUATOR_COUNT]; // Track modes to safely switch
uint8_t currentRTPValues[ACTUATOR_COUNT] = {0};
bool multiplexer_found = false;
const int SERVO_PIN = 18;

const int SERVO_HOME = 0;
const int SERVO_GRAB_ANGLE = 60;

int currentServoAngle = SERVO_HOME;
int targetServoAngle = SERVO_HOME;

unsigned long lastServoUpdate = 0;
const unsigned long servoStepDelay = 10;   // milliseconds

// ======================================================
// State Machine & Shared Variables
// ======================================================

volatile bool requestGrab = false;
volatile bool requestRelease = false;

volatile uint8_t musicAmplitudes[ACTUATOR_COUNT] = {0};
volatile unsigned long lastMusicPacketTime = 0;

enum HapticState { STATE_IDLE, STATE_CLICKING, STATE_MUSIC };
HapticState currentState = STATE_IDLE;

unsigned long clickStartTime = 0;
unsigned long currentClickDuration = 0;

// Configurable effect durations
const unsigned long GRAB_CLICK_DURATION = 150;   
const unsigned long RELEASE_CLICK_DURATION = 50; 

// ======================================================
// Multiplexer Helper
// ======================================================

void tcaselect(uint8_t i) {
    if (i > 7 || !multiplexer_found) return; 
    Wire.beginTransmission(TCAADDR);
    Wire.write(1 << i);
    Wire.endTransmission();
}

// ======================================================
// BLE Callbacks
// ======================================================

class ServerCallbacks : public NimBLEServerCallbacks {
    void onConnect(NimBLEServer* pServer, NimBLEConnInfo& connInfo) override {
        Serial.println("CLIENT CONNECTED");
    }
    void onDisconnect(NimBLEServer* pServer, NimBLEConnInfo& connInfo, int reason) override {
        Serial.println("CLIENT DISCONNECTED");
        NimBLEDevice::startAdvertising();
    }
};

class CharacteristicCallbacks : public NimBLECharacteristicCallbacks {
    void onWrite(NimBLECharacteristic* pCharacteristic, NimBLEConnInfo& connInfo) override {
        std::string value = pCharacteristic->getValue();
        if (value.empty()) return;

        uint8_t command = value[0];

        if (command == 0x01) {
            Serial.println("BLE: Grab Received");
            requestGrab = true;
        }
        else if (command == 0x02) {
            Serial.println("BLE: Release Received");
            requestRelease = true;
        }
        else if (command == 0xAA) {
            if (value.length() < (1 + ACTUATOR_COUNT)) return;
            lastMusicPacketTime = millis();
            for (int i = 0; i < ACTUATOR_COUNT; i++) {
                musicAmplitudes[i] = value[i + 1];
            }
        }
        else if (command == 0x03)
        {
            if (value.length() < 2)
                return;

            uint8_t servoState = value[1];

            if (servoState == 1)
            {
                Serial.println("Servo -> Grab");
                targetServoAngle = SERVO_GRAB_ANGLE;
            }
            else
            {
                Serial.println("Servo -> Home");
                targetServoAngle = SERVO_HOME;
            }
        }
    }
};

// ======================================================
// Setup
// ======================================================

void setup() {
    Serial.begin(115200);
    delay(1000);

    Wire.begin(8, 9); 
    Wire.setClock(400000); // Maximize I2C Speed

    Wire.beginTransmission(TCAADDR);
    if (Wire.endTransmission() == 0) {
        multiplexer_found = true;
    }

    if (multiplexer_found) {
        for (int i = 0; i < ACTUATOR_COUNT; i++) {
            tcaselect(i);
            if (drv.begin()) {
                drv.selectLibrary(1);
                drv.setMode(DRV2605_MODE_INTTRIG);
                current_mode[i] = DRV2605_MODE_INTTRIG;
                drv_ready[i] = true;
            }
        }
    } else {
        if (drv.begin()) {
            drv.selectLibrary(1);
            drv.setMode(DRV2605_MODE_INTTRIG);
            current_mode[0] = DRV2605_MODE_INTTRIG;
            drv_ready[0] = true;
        }
    }

    NimBLEDevice::init(DEVICE_NAME);
    NimBLEServer* pServer = NimBLEDevice::createServer();
    pServer->setCallbacks(new ServerCallbacks());
    
    NimBLEService* pService = pServer->createService(SERVICE_UUID);
    NimBLECharacteristic* pCharacteristic = pService->createCharacteristic(
        CHARACTERISTIC_UUID,
        NIMBLE_PROPERTY::READ | NIMBLE_PROPERTY::WRITE | NIMBLE_PROPERTY::WRITE_NR
    );
    pCharacteristic->setCallbacks(new CharacteristicCallbacks());
    pCharacteristic->setValue("Ready");
    
    pService->start();
    
    NimBLEAdvertising* advertising = NimBLEDevice::getAdvertising();
    advertising->setName(DEVICE_NAME);
    advertising->addServiceUUID(SERVICE_UUID);
    advertising->enableScanResponse(true);
    advertising->start();

    hapticServo.attach(SERVO_PIN);

    hapticServo.write(SERVO_HOME);

    currentServoAngle = SERVO_HOME;
    targetServoAngle = SERVO_HOME;

    Serial.println("=== FIRMWARE VERSION 7 (HYBRID SAFE-SWITCH) ===");
}

// ======================================================
// Main Hardware Controller Loop
// ======================================================

void loop() {
    unsigned long currentMillis = millis();

    // Smooth servo movement
    if (currentMillis - lastServoUpdate >= servoStepDelay)
    {
        lastServoUpdate = currentMillis;

        if (currentServoAngle < targetServoAngle)
        {
            currentServoAngle++;
            hapticServo.write(currentServoAngle);
        }
        else if (currentServoAngle > targetServoAngle)
        {
            currentServoAngle--;
            hapticServo.write(currentServoAngle);
        }
    }

    // -----------------------------------------------------
    // PRIORITY 1: Check for Grab / Release Triggers
    // -----------------------------------------------------
    if (requestGrab || requestRelease) {
        bool isGrab = requestGrab;
        requestGrab = false;
        requestRelease = false;

        currentClickDuration = isGrab ? GRAB_CLICK_DURATION : RELEASE_CLICK_DURATION;
        uint8_t effect = isGrab ? 47 : 10;
        
        Serial.println(isGrab ? "EXECUTING CRISP GRAB" : "EXECUTING CRISP RELEASE");

        for (int i = 0; i < ACTUATOR_COUNT; i++) {
            if (!drv_ready[i]) continue;
            tcaselect(i);
            
            // --- CRITICAL SAFE SWITCHING LOGIC ---
            if (current_mode[i] != DRV2605_MODE_INTTRIG) {
                drv.setRealtimeValue(0); 
                drv.stop(); // Force GO bit to 0 to prevent chip crash
                drv.setMode(DRV2605_MODE_INTTRIG);
                current_mode[i] = DRV2605_MODE_INTTRIG;
            }

            drv.setWaveform(0, effect);
            drv.setWaveform(1, 0);
            drv.go();
        }

        currentState = STATE_CLICKING;
        clickStartTime = currentMillis;
    }

    // -----------------------------------------------------
    // PRIORITY 2: Handle Clicking State
    // -----------------------------------------------------
    if (currentState == STATE_CLICKING) {
        if (currentMillis - clickStartTime >= currentClickDuration) {
            currentState = STATE_IDLE; 
        } else {
            delay(2);
            return; // Completely ignore music until the click finishes!
        }
    }

    // -----------------------------------------------------
    // PRIORITY 3: Handle True Real-Time Music Rhythm
    // -----------------------------------------------------
    if (currentState != STATE_CLICKING) {
        
        // Increased timeout to 400ms to stop stuttering/pulsing!
        if (currentMillis - lastMusicPacketTime > 400) {
            for (int i = 0; i < ACTUATOR_COUNT; i++) {
                if (currentRTPValues[i] != 0) { 
                    if (drv_ready[i]) {
                        tcaselect(i);
                        drv.setRealtimeValue(0);
                    }
                    currentRTPValues[i] = 0;
                }
            }
        } 
        else {
            for (int i = 0; i < ACTUATOR_COUNT; i++) {
                if (!drv_ready[i]) continue;

               // uint8_t targetIntensity = map(musicAmplitudes[i], 0, 255, 0, 127);
               // if (targetIntensity < 10) targetIntensity = 0;

                int boosted = musicAmplitudes[i] * 2;

                if (boosted > 255)
                    boosted = 255;

                float normalized = boosted / 255.0f;
                normalized = sqrt(normalized);

                uint8_t targetIntensity = normalized * 127.0f;

                if (targetIntensity < 3)
                    targetIntensity = 0;

                if (targetIntensity > 0)
                    targetIntensity = max(targetIntensity, (uint8_t)25);

                // Only update if volume changed, OR if we need to switch modes
                if (abs(currentRTPValues[i] - targetIntensity) > 2 || current_mode[i] != DRV2605_MODE_REALTIME) {
                    tcaselect(i);
                    
                    // --- CRITICAL SAFE SWITCHING LOGIC ---
                    if (current_mode[i] != DRV2605_MODE_REALTIME) {
                        drv.stop(); // Clear GO bit from leftover clicks to prevent crash
                        drv.setMode(DRV2605_MODE_REALTIME);
                        current_mode[i] = DRV2605_MODE_REALTIME;
                    }

                    drv.setRealtimeValue(targetIntensity);
                    currentRTPValues[i] = targetIntensity;
                }
            }
        }
    }

    delay(2); 
}