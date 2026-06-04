# Interaction Table

## Overview

The interaction table describes the relationship between user actions, system events, software responses, and haptic feedback generation.

| User Action                     | Unity Event             | BLE Command                  | ESP32 Action          | Haptic Feedback             |
| ------------------------------- | ----------------------- | ---------------------------- | --------------------- | --------------------------- |
| Hand approaches sphere          | Sphere highlighted      | None                         | None                  | None                        |
| Grab sphere                     | Object selected         | GRAB                         | Activate pump         | Inflation starts            |
| Hold sphere                     | Object held             | HOLD (optional)              | Maintain pressure     | Continuous object sensation |
| Move sphere                     | Object position updated | None                         | Maintain state        | Membrane remains inflated   |
| Tap membrane                    | Tap detected            | TAP_EVENT                    | Trigger vibration     | Confirmation pulse          |
| Release sphere                  | Object released         | RELEASE                      | Stop pump, open valve | Deflation                   |
| Select audio parameter in AR UI | Parameter updated       | VIB_LOW / VIB_MED / VIB_HIGH | Activate motor        | Vibrotactile feedback       |
| System startup                  | Device connected        | STATUS                       | Initialization        | Short startup vibration     |

---

## Main Interaction Sequence

1. User targets a virtual audio sphere.
2. User performs a grab gesture.
3. Unity selects the object.
4. Unity sends a BLE command to the ESP32.
5. ESP32 inflates the membrane.
6. User manipulates the virtual object.
7. Optional tap interactions generate confirmation feedback.
8. User releases the object.
9. ESP32 deflates the membrane.
10. System returns to idle state.