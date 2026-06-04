# Communication Architecture

## BLE Command Table

| Command  | Direction     | Description           |
| -------- | ------------- | --------------------- |
| GRAB     | Unity → ESP32 | Object grabbed        |
| RELEASE  | Unity → ESP32 | Object released       |
| INFLATE  | Unity → ESP32 | Inflate membrane      |
| DEFLATE  | Unity → ESP32 | Deflate membrane      |
| VIB_LOW  | Unity → ESP32 | Low vibration         |
| VIB_MED  | Unity → ESP32 | Medium vibration      |
| VIB_HIGH | Unity → ESP32 | Strong vibration      |
| TAP      | ESP32 → Unity | Membrane tap detected |
| STATUS   | ESP32 → Unity | Device status         |

## Communication Sequence

1. User grabs virtual sphere
2. Unity detects grab
3. Unity sends GRAB command
4. ESP32 receives command
5. Pump activates
6. Membrane inflates
7. User feels virtual object
8. User releases object
9. Unity sends RELEASE
10. Valve opens
11. Membrane deflates

![Communication Architecture](Diagrams/CommunicationArchitecture.svg)