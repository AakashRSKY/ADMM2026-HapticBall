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

ESP32

### Reason

Integrated BLE communication, sufficient processing capability, and low cost.

---

## Decision 03

### Topic

Haptic Feedback Method

### Selected Option

Pneumatic membrane with vibrotactile actuator.

### Reason

Provides tangible object sensation and interaction feedback.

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
* Pneumatic feedback
* Vibrotactile feedback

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

Wireless operation and direct compatibility with ESP32.