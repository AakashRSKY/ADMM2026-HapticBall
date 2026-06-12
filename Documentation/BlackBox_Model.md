# Black-Box Model

## System

Haptic Ball Device

## Purpose

Provide tangible interaction with virtual audio objects in a mixed reality environment through force-feedback resistance and vibrotactile feedback.

---

## Inputs

### Energy

* Electrical energy from battery

### Information

* Grab command
* Release command
* Tap command
* BLE commands from Unity
* User hand motion
* Audio information

---

## Outputs

### Information

* Tap event signal
* Device status information
* BLE feedback

### Energy

* Force-feedback resistance
* Vibrotactile feedback
* Audio-related haptic feedback

---

## External Systems

### User

Provides:

* Hand movement
* Grab action
* Release action
* Tap action

Receives:

* Force-feedback resistance
* Vibrotactile feedback

### Meta Quest 3 / Unity Application

Provides:

* Interaction commands
* Object state information
* Audio information

Receives:

* Tap events
* Device status

### Environment

Provides:

* Audio content

Receives:

* No direct interaction

![Black Box Model](Diagrams/BlackBoxModel.svg)