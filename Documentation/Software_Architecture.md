# Software Architecture

## Overview

The software architecture consists of two primary software systems:

1. Unity Application running on Meta Quest 3
2. ESP32-S3 Embedded Firmware

The Unity application manages user interaction, virtual audio objects, mixed reality visualization, audio processing, and command generation.

The ESP32-S3 firmware manages wireless communication, force-feedback control, and vibrotactile feedback generation.

---

## Unity Components

### HandTrackingManager

Processes hand tracking data from Meta Quest 3.

### InteractionManager

Detects object selection, grab, release, and tap interactions.

### AudioSphereManager

Manages creation and manipulation of virtual audio spheres.

### HapticCommandGenerator

Generates force-feedback and haptic commands based on user interactions.

### BLEManager

Handles Bluetooth Low Energy communication with the ESP32-S3.

### UIManager

Controls AR user interface elements.

### StateMachineManager

Manages interaction state transitions.

---

## ESP32-S3 Components

### BLEHandler

Receives and processes BLE messages from Unity.

### MainController

Coordinates overall system behavior.

### ForceFeedbackController

Manages activation and release of the force-feedback mechanism.

### ServoController

Controls the servo motor used for tendon locking and force-feedback generation.

### HapticController

Controls the DRV2605L haptic drivers and LRA actuators.

### AudioHapticController

Converts audio-related information into vibrotactile feedback patterns.

### BatteryMonitor

Monitors battery status and power consumption.

---

## Hardware Interface

The ESP32-S3 interfaces directly with:

* Servo motor
* Tendon/string locking mechanism
* DRV2605L haptic drivers
* LRA actuators
* Battery system

These components generate the force-feedback resistance and vibrotactile feedback experienced by the user.

---

## Software Responsibilities

### Unity Application

Responsible for:

* Hand tracking
* Virtual object interaction
* Audio sphere management
* AR user interface
* State management
* BLE command generation

### ESP32-S3 Firmware

Responsible for:

* BLE communication
* Force-feedback control
* Servo control
* Vibrotactile feedback generation
* Audio-based haptic feedback
* Battery monitoring

![Software Architecture](Diagrams/SoftwareArchitecture.svg)