# Black-Box Model

## System

Haptic Ball Device

## Purpose

Provide tangible interaction with virtual audio objects in a mixed reality environment.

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

### Material

* Ambient air for pneumatic inflation

---

## Outputs

### Information

* Tap event signal
* Device status information
* BLE feedback

### Energy

* Vibrotactile feedback
* Pneumatic feedback

### Material

* Air flow into membrane
* Air release during deflation

---

## External Systems

### User

Provides:

* Hand movement
* Grab action
* Release action
* Tap action

Receives:

* Haptic feedback

### Meta Quest 3 / Unity Application

Provides:

* Interaction commands
* Object state information

Receives:

* Tap events
* Device status

### Environment

Provides:

* Ambient air

Receives:

* Released air during deflation

![Black Box Model](Diagrams/BlackBoxModel.svg)