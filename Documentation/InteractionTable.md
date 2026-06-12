# Interaction Table

## Overview

The interaction table describes the relationship between user actions, system events, software responses, and haptic feedback generation.

| User Action                     | Unity Event             | BLE Command                  | ESP32-S3 Action                | User Feedback                 |
| ------------------------------- | ----------------------- | ---------------------------- | ------------------------------ | ----------------------------- |
| Hand approaches sphere          | Sphere highlighted      | None                         | None                           | Visual indication             |
| Grab sphere                     | Object selected         | ENGAGE_FORCE                 | Engage servo locking mechanism | Force-feedback resistance     |
| Hold sphere                     | Object held             | None                         | Maintain locking state         | Continuous object sensation   |
| Move sphere                     | Object position updated | None                         | Maintain force-feedback state  | Resistance maintained         |
| Tap glove                       | Tap detected            | TAP_EVENT                    | Trigger haptic feedback        | Confirmation pulse            |
| Release sphere                  | Object released         | RELEASE_FORCE                | Release locking mechanism      | Free finger movement restored |
| Audio event detected            | Audio parameter updated | AUDIO_HAPTIC                 | Generate haptic pattern        | Music-related haptic feedback |
| Select audio parameter in AR UI | Parameter updated       | VIB_LOW / VIB_MED / VIB_HIGH | Activate LRA actuators         | Vibrotactile feedback         |
| System startup                  | Device connected        | STATUS                       | Initialization sequence        | Startup haptic notification   |

---

## Main Interaction Sequence

1. User targets a virtual audio sphere.
2. User performs a grab gesture.
3. Unity selects the object.
4. Unity sends an ENGAGE_FORCE command to the ESP32-S3.
5. ESP32-S3 activates the servo-controlled locking mechanism.
6. Finger movement becomes restricted.
7. Vibrotactile feedback confirms object acquisition.
8. User manipulates the virtual object.
9. Optional tap interactions generate confirmation feedback.
10. Audio-related haptic feedback may be generated while interacting.
11. User releases the object.
12. Unity sends a RELEASE_FORCE command.
13. ESP32-S3 releases the locking mechanism.
14. Finger movement returns to normal.
15. System returns to idle state.

---

## Interaction Philosophy

The user experiences two complementary forms of feedback:

### Force Feedback

Provides resistance that simulates the presence of a physical object in the user's hand by restricting finger movement through the tendon/string mechanism.

### Vibrotactile Feedback

Provides interaction confirmation, status information, and music-related haptic feedback through LRA actuators driven by the DRV2605L haptic drivers.