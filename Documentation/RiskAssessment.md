# Risk Assessment

## Overview

This document identifies technical and project risks associated with the development of the Haptic Ball Device and defines mitigation strategies.

| ID  | Risk                                                   | Probability | Impact | Mitigation Strategy                                                            |
| --- | ------------------------------------------------------ | ----------- | ------ | ------------------------------------------------------------------------------ |
| R1  | BLE communication instability                          | Medium      | High   | Develop and test BLE communication early                                       |
| R2  | Servo torque insufficient for force feedback           | Medium      | High   | Calculate required force and validate servo selection through prototyping      |
| R3  | Tendon/string slippage or failure                      | Medium      | High   | Test routing mechanisms and use durable materials                              |
| R4  | Unity and Quest integration issues                     | Medium      | High   | Begin Unity development before hardware arrives                                |
| R5  | Component delivery delays                              | High        | Medium | Complete software architecture and Unity prototype first                       |
| R6  | Battery capacity insufficient                          | Low         | Medium | Calculate expected power consumption and validate experimentally               |
| R7  | Force-feedback mechanism uncomfortable during use      | Medium      | Medium | Conduct ergonomic testing and adjust force levels                              |
| R8  | Limited project time for integration                   | High        | High   | Freeze system architecture early and complete software before hardware arrival |
| R9  | Mechanical wear of locking mechanism                   | Medium      | Medium | Design for repeated use and perform endurance testing                          |
| R10 | Audio-to-haptic mapping not perceived clearly by users | Medium      | Medium | Develop simple haptic patterns and perform user testing                        |

---

## Highest Priority Risks

The highest priority risks are:

* BLE communication reliability
* Servo performance and force generation
* Tendon/string mechanism reliability
* Component delivery delays
* Final system integration

These risks should be addressed as early as possible during development.

---

## Technical Risks

### Communication Risk

The BLE communication link between Unity and the ESP32-S3 is critical for system operation. Delays or connection instability could negatively affect interaction quality.

### Mechanical Risk

The tendon/string force-feedback mechanism is a key subsystem. Insufficient servo torque, tendon slippage, or excessive friction may reduce the effectiveness of the force-feedback sensation.

### Integration Risk

The project combines multiple domains including mixed reality, embedded systems, haptics, force feedback, and mechanical design. Integration issues may arise during final assembly and testing.

---

## Mitigation Strategy

To reduce project risk:

* Complete Unity development before hardware arrival.
* Prototype the force-feedback mechanism early.
* Test BLE communication independently from the mechanical subsystem.
* Validate servo performance before final integration.
* Maintain regular documentation and testing records throughout development.