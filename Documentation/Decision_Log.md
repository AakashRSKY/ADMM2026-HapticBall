# Decision Log

## Decision 01

### Topic

Mixed Reality Platform

### Selected Option

Meta Quest 3

### Reason

Provides hand tracking, passthrough mixed reality, and Unity integration.

---

## Decision 02

### Topic

Microcontroller

### Selected Option

ESP32-S3

### Reason

Integrated BLE communication, sufficient processing capability, and support for wireless haptic control.

---

## Decision 03

### Topic

Initial Haptic Feedback Concept

### Selected Option

Pneumatic membrane with vibrotactile actuator.

### Reason

Originally selected to provide a tangible sensation of holding a virtual object through inflation of a membrane in the palm.

### Status

Superseded by Decision 07.

---

## Decision 04

### Topic

User Interaction Strategy

### Selected Option

Simple glove interactions with AR-based controls.

### Reason

Reduces hardware complexity and leverages Quest 3 hand tracking capabilities.

---

## Decision 05

### Topic

Glove Functions

### Selected Functions

* Grab
* Hold
* Release
* Tap
* Force-feedback resistance
* Vibrotactile feedback
* Audio-related haptic feedback

### Excluded Functions

* Shake gesture
* Rotate gesture
* Squeeze gesture
* Complex menu interactions

### Reason

Improves implementation feasibility and project robustness.

---

## Decision 06

### Topic

Communication Method

### Selected Option

Bluetooth Low Energy (BLE)

### Reason

Wireless operation and direct compatibility with ESP32-S3.

---

## Decision 07

### Topic

Physical Feedback Mechanism

### Previous Concept

Pneumatic membrane with air pump and solenoid valve.

### Selected Option

Servo-based tendon/string force-feedback mechanism.

### Reason

The force-feedback mechanism provides a simpler and more compact implementation while maintaining the original objective of simulating the sensation of holding a physical object.

Additional advantages include:

* Reduced mechanical complexity
* Faster response time
* Lower power consumption
* Improved portability
* Easier integration into a wearable glove
* More direct control of grasp resistance

### Impact on Project

The overall mixed reality interaction concept remains unchanged.

The following project elements remain unchanged:

* Virtual audio spheres
* Meta Quest 3 platform
* Unity application
* BLE communication
* Vibrotactile feedback system
* AR user interface

Only the physical feedback generation method was changed from pneumatic inflation to tendon/string force-feedback resistance.

---

## Decision 08

### Topic

Audio Feedback Strategy

### Selected Option

LRA-based vibrotactile feedback driven through DRV2605L haptic drivers.

### Reason

Allows generation of interaction feedback and music-related haptic feedback while remaining lightweight and wearable.

---

## Decision 09

### Topic

Control Distribution

### Selected Option

Hybrid interaction model.

### Reason

The glove is responsible for object interaction and haptic feedback, while advanced controls such as volume adjustment, equalizer settings, and preset selection are handled through AR interface elements.

This separation reduces glove complexity while maintaining rich functionality.