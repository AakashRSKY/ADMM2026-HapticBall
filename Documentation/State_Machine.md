# State Machine

## Purpose

The state machine defines the operational behavior of the Haptic Ball Device during interaction with virtual audio spheres in the mixed reality environment.

The model describes the transitions between user interaction states, communication events, force-feedback generation, and vibrotactile feedback generation.

---

## State Overview

### IDLE

The system waits for user interaction. No virtual object is selected and the force-feedback mechanism is inactive.

### TARGETING

The user is approaching or aiming at a virtual audio sphere. The system detects a potential interaction target through hand tracking.

### OBJECT_SELECTED

A grab gesture has been detected and the virtual audio sphere has been selected within the Unity application. A corresponding BLE command is generated and transmitted to the ESP32-S3.

### ENGAGING_FORCE_FEEDBACK

The ESP32-S3 activates the force-feedback subsystem.

The servo-controlled locking mechanism engages the tendon routing system and begins restricting finger movement.

### OBJECT_HELD

The force-feedback mechanism is active and the user experiences the sensation of holding a virtual object.

During this state:

* Object manipulation is enabled
* Force-feedback resistance is maintained
* Vibrotactile feedback can be generated
* Audio-based haptic feedback can be generated
* Tap interactions can be detected

### TAP_EVENT

A tap interaction is detected. The system generates a confirmation vibration and optionally sends a tap event to the Unity application.

After completion, the system returns to the OBJECT_HELD state.

### RELEASING_FORCE_FEEDBACK

The object has been released.

The ESP32-S3 disengages the locking mechanism and restores unrestricted finger movement.

---

## State Transitions

| Current State            | Event                        | Next State               |
| ------------------------ | ---------------------------- | ------------------------ |
| IDLE                     | Hand enters interaction zone | TARGETING                |
| TARGETING                | Grab detected                | OBJECT_SELECTED          |
| OBJECT_SELECTED          | ENGAGE_FORCE command sent    | ENGAGING_FORCE_FEEDBACK  |
| ENGAGING_FORCE_FEEDBACK  | Locking mechanism engaged    | OBJECT_HELD              |
| OBJECT_HELD              | Tap detected                 | TAP_EVENT                |
| TAP_EVENT                | Feedback completed           | OBJECT_HELD              |
| OBJECT_HELD              | Release detected             | RELEASING_FORCE_FEEDBACK |
| RELEASING_FORCE_FEEDBACK | Locking mechanism released   | IDLE                     |

---

## Operational Sequence

1. User approaches a virtual audio sphere.
2. Sphere is detected by the Unity application.
3. User performs a grab gesture.
4. Unity sends an ENGAGE_FORCE command to the ESP32-S3.
5. The servo-controlled locking mechanism engages.
6. Finger movement becomes restricted.
7. Vibrotactile feedback is generated.
8. User manipulates the virtual object.
9. Optional tap interactions generate confirmation feedback.
10. User releases the object.
11. Unity sends a RELEASE_FORCE command.
12. The locking mechanism disengages.
13. The system returns to the IDLE state.

![State Machine](Diagrams/StateMachine.svg)