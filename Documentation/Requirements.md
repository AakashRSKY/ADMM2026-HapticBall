# Requirements Specification

## Functional Requirements

### FR-01 Object Detection

The system shall detect when a user grabs a virtual audio sphere within the mixed reality environment.

### FR-02 Object Manipulation

The system shall allow the user to move a virtual audio sphere while it is being held.

### FR-03 Pneumatic Feedback Activation

The system shall inflate the palm membrane when a virtual audio sphere is grabbed.

### FR-04 Pneumatic Feedback Maintenance

The system shall maintain inflation while the object remains held.

### FR-05 Pneumatic Feedback Release

The system shall deflate the membrane when the object is released.

### FR-06 Vibrotactile Feedback

The system shall generate vibration feedback for interaction events.

### FR-07 Tap Interaction

The system shall detect tap interactions on the membrane and transmit them to the mixed reality application.

### FR-08 Wireless Communication

The system shall communicate wirelessly between the ESP32 and the mixed reality application using Bluetooth Low Energy (BLE).

### FR-09 Power Supply

The system shall operate from a portable battery.

### FR-10 Real-Time Operation

The system shall provide haptic feedback during interaction with minimal noticeable delay.

---

## Non-Functional Requirements

### NFR-01 Budget

Total hardware cost shall remain below 500 €.

### NFR-02 Portability

The device shall be wearable on one hand.

### NFR-03 Safety

The pneumatic system shall operate within safe pressure limits.

### NFR-04 Comfort

The glove shall allow natural hand movement.

### NFR-05 Reliability

The device shall operate continuously during a demonstration session.

### NFR-06 Wireless Operation

The system shall not require wired communication during operation.

### NFR-07 Maintainability

The system architecture shall allow future hardware and software modifications.

---

## System Inputs

* User hand movement
* Grab action
* Release action
* Tap action
* Battery energy
* BLE commands

---

## System Outputs

* Inflatable membrane feedback
* Vibrotactile feedback
* Virtual object manipulation
* Status information

---

## Success Criteria

1. User can grab a virtual audio sphere.
2. Membrane inflates during grab.
3. Membrane deflates after release.
4. Vibration feedback is generated successfully.
5. BLE communication remains stable.
6. System operates within budget.
7. Demonstration can be completed successfully using Meta Quest 3.
