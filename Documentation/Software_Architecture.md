# Software Architecture

## Overview

The software architecture consists of two primary software systems:

1. Unity Application running on Meta Quest 3
2. ESP32 Embedded Firmware

The Unity application manages user interaction, virtual audio objects, mixed reality visualization, and command generation.

The ESP32 firmware manages communication and actuator control for the haptic feedback system.

---

## Unity Components

### HandTrackingManager

Processes hand tracking data from Meta Quest 3.

### InteractionManager

Detects object selection, grab, release, and tap interactions.

### AudioSphereManager

Manages creation and manipulation of virtual audio spheres.

### HapticCommandGenerator

Generates haptic commands based on user interactions.

### BLEManager

Handles Bluetooth Low Energy communication with the ESP32.

### UIManager

Controls AR user interface elements.

### StateMachineManager

Manages interaction state transitions.

---

## ESP32 Components

### BLEHandler

Receives and processes BLE messages from Unity.

### MainController

Coordinates overall system behavior.

### PumpController

Controls pneumatic inflation.

### ValveController

Controls membrane deflation.

### VibrationController

Generates vibrotactile feedback patterns.

### BatteryMonitor

Monitors battery status and power consumption.

---

## Hardware Interface

The ESP32 interfaces directly with:

* Pneumatic pump
* Solenoid valve
* Vibration motor
* Battery system

These components generate the physical feedback experienced by the user.

![Software Architecture](Diagrams/SoftwareArchitecture.svg)