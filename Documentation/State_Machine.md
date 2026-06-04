# State Machine

## Purpose

The state machine defines the operational behavior of the Haptic Ball Device during interaction with virtual audio spheres in the mixed reality environment.

The model describes the transitions between user interaction states, communication events, and haptic feedback generation.

## State Overview

### IDLE

The system waits for user interaction. No virtual object is selected and the pneumatic membrane remains deflated.

### TARGETING

The user is approaching or aiming at a virtual audio sphere. The system detects a potential interaction target through hand tracking.

### OBJECT_SELECTED

A grab gesture has been detected and the virtual audio sphere has been selected within the Unity application. A corresponding BLE command is generated and transmitted to the ESP32.

### INFLATING

The ESP32 activates the pneumatic subsystem. The pump inflates the membrane while the valve remains closed.

### OBJECT_HELD

The membrane is inflated and the user experiences the sensation of holding a virtual object. During this state:

* Object manipulation is enabled
* Vibrotactile feedback can be generated
* Tap interactions can be detected
* Membrane pressure is maintained

### TAP_EVENT

A tap interaction is detected on the membrane. The system generates a confirmation vibration and optionally sends a tap event to the Unity application. After completion the system returns to the OBJECT_HELD state.

### DEFLATING

The object has been released. The ESP32 deactivates the pump and opens the valve to release air from the membrane.

---

## State Transitions

| Current State   | Event                        | Next State      |
| --------------- | ---------------------------- | --------------- |
| IDLE            | Hand enters interaction zone | TARGETING       |
| TARGETING       | Grab detected                | OBJECT_SELECTED |
| OBJECT_SELECTED | BLE GRAB command sent        | INFLATING       |
| INFLATING       | Inflation complete           | OBJECT_HELD     |
| OBJECT_HELD     | Tap detected                 | TAP_EVENT       |
| TAP_EVENT       | Feedback completed           | OBJECT_HELD     |
| OBJECT_HELD     | Release detected             | DEFLATING       |
| DEFLATING       | Deflation complete           | IDLE            |

---

## Operational Sequence

1. User approaches a virtual audio sphere.
2. Sphere is detected by the Unity application.
3. User performs a grab gesture.
4. Unity sends a BLE command to the ESP32.
5. ESP32 activates the pneumatic subsystem.
6. Membrane inflates and provides haptic feedback.
7. User manipulates the virtual object.
8. Optional tap interactions generate confirmation feedback.
9. User releases the object.
10. Membrane deflates and the system returns to the idle state.

![State Machine](Diagrams/StateMachine.svg)