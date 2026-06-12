# Requirements Specification

## Functional Requirements

### FR-01 Object Detection

The system shall detect when a user grabs a virtual audio sphere within the mixed reality environment.

### FR-02 Object Manipulation

The system shall allow the user to move a virtual audio sphere while it is being held.

### FR-03 Force Feedback Activation

The system shall activate the force-feedback mechanism when a virtual audio sphere is grabbed.

### FR-04 Force Feedback Maintenance

The system shall maintain force-feedback resistance while the object remains held.

### FR-05 Force Feedback Release

The system shall release the force-feedback mechanism when the object is released.

### FR-06 Vibrotactile Feedback

The system shall generate vibration feedback for interaction events.

### FR-07 Audio-Based Haptic Feedback

The system shall generate vibrotactile feedback based on audio characteristics from the environment.

### FR-08 Tap Interaction

The system shall detect tap interactions and transmit them to the mixed reality application.

### FR-09 Wireless Communication

The system shall communicate wirelessly between the ESP32-S3 and the mixed reality application using Bluetooth Low Energy (BLE).

### FR-10 Power Supply

The system shall operate from a portable battery.

### FR-11 Real-Time Operation

The system shall provide haptic and force-feedback responses with minimal noticeable delay.

### FR-12 Servo Control

The system shall control a servo-based locking mechanism used to generate force-feedback resistance.

---

## Non-Functional Requirements

### NFR-01 Budget

Total hardware cost shall remain below 500 €.

### NFR-02 Portability

The device shall be wearable on one hand.

### NFR-03 Safety

The force-feedback mechanism shall not apply forces that could cause discomfort or injury to the user.

### NFR-04 Comfort

The glove shall allow natural hand movement when force feedback is inactive.

### NFR-05 Reliability

The device shall operate continuously during a demonstration session.

### NFR-06 Wireless Operation

The system shall not require wired communication during operation.

### NFR-07 Maintainability

The system architecture shall allow future hardware and software modifications.

### NFR-08 Mechanical Durability

The tendon routing, locking mechanism, and finger attachment system shall withstand repeated interaction cycles.

---

## System Inputs

* User hand movement
* Grab action
* Release action
* Tap action
* Audio information
* Battery energy
* BLE commands

---

## System Outputs

* Force-feedback resistance
* Vibrotactile feedback
* Audio-based haptic feedback
* Virtual object manipulation
* Status information

---

## Success Criteria

1. User can grab a virtual audio sphere.
2. Force-feedback resistance activates during object grasping.
3. Force-feedback resistance releases after object release.
4. Vibrotactile feedback is generated successfully.
5. Audio-based haptic feedback is generated successfully.
6. BLE communication remains stable.
7. System operates within budget.
8. Demonstration can be completed successfully using Meta Quest 3.