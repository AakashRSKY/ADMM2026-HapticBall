# Communication Architecture

## BLE Command Table

| Command       | Direction        | Description                       |
| ------------- | ---------------- | --------------------------------- |
| GRAB          | Unity → ESP32-S3 | Virtual object grabbed            |
| RELEASE       | Unity → ESP32-S3 | Virtual object released           |
| ENGAGE_FORCE  | Unity → ESP32-S3 | Activate force-feedback mechanism |
| RELEASE_FORCE | Unity → ESP32-S3 | Release force-feedback mechanism  |
| VIB_LOW       | Unity → ESP32-S3 | Low vibration feedback            |
| VIB_MED       | Unity → ESP32-S3 | Medium vibration feedback         |
| VIB_HIGH      | Unity → ESP32-S3 | Strong vibration feedback         |
| AUDIO_HAPTIC  | Unity → ESP32-S3 | Audio-based haptic feedback       |
| TAP           | ESP32-S3 → Unity | Tap interaction detected          |
| STATUS        | ESP32-S3 → Unity | Device status information         |

---

## Communication Sequence

1. User grabs a virtual audio sphere.
2. Unity detects the grab interaction.
3. Unity sends a GRAB command.
4. Unity sends an ENGAGE_FORCE command.
5. ESP32-S3 receives the commands.
6. The servo mechanism engages the tendon locking system.
7. Finger movement becomes restricted.
8. LRA actuators generate interaction feedback.
9. User experiences the sensation of holding a virtual object.
10. User releases the object.
11. Unity sends a RELEASE command.
12. Unity sends a RELEASE_FORCE command.
13. ESP32-S3 releases the locking mechanism.
14. Finger movement returns to normal.

---

## Communication Purpose

The communication architecture enables wireless interaction between the Meta Quest 3 mixed reality application and the wearable haptic glove.

Bluetooth Low Energy (BLE) is used to transmit interaction events, force-feedback commands, vibrotactile feedback commands, and device status information between Unity and the ESP32-S3 controller.

![Communication Architecture](Diagrams/CommunicationArchitecture.svg)