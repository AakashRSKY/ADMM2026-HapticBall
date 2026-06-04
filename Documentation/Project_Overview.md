# ADMM 2026 – Haptic Ball Device - Group C

## Project Title

Development of a Wearable Haptic Interface for Interaction with Virtual Audio Objects in Mixed Reality

## Project Objective

The objective of this project is to design and develop a functional prototype of a wearable haptic glove that enables users to interact with virtual sound objects in a mixed reality environment. The system combines pneumatic and vibrotactile feedback to provide a tangible sensation when manipulating virtual audio spheres using a Meta Quest 3 headset.

The prototype aims to improve immersion and user interaction by introducing physical feedback during the manipulation of virtual sound objects.

---

## Problem Statement

Virtual reality and mixed reality systems primarily rely on visual and auditory feedback. While these modalities provide rich information, the lack of physical interaction limits immersion and user experience. Users can see and hear virtual objects but cannot physically feel them.

This project addresses this limitation by creating a wearable haptic interface capable of generating tactile sensations corresponding to virtual audio objects.

---

## Final Concept Description

The final concept consists of a fingerless wearable glove equipped with an inflatable membrane integrated into the palm area.

When a user grabs a virtual audio sphere within the mixed reality environment, the system inflates the membrane, creating the sensation of holding a physical object. A vibration actuator integrated into the membrane provides additional feedback related to interaction events and audio parameters.

The glove communicates wirelessly with the mixed reality application through Bluetooth Low Energy (BLE) using an ESP32 microcontroller.

Complex user interface interactions such as volume adjustment, equalizer control, and menu navigation are performed using the user's free hand within the mixed reality environment.

The glove is primarily responsible for:

* Grabbing virtual objects
* Holding virtual objects
* Releasing virtual objects
* Tap-based interaction
* Pneumatic feedback
* Vibrotactile feedback

---

## Hardware Components

### Main Components

* ESP32 DevKit V1
* Meta Quest 3
* Precision Microdrives vibration motor
* LiPo battery
* TP4056 charging module
* Mini pneumatic pump
* Mini solenoid valve
* Silicone tubing
* TPU inflatable membrane

### Optional Components

* MPU6050 IMU
* Pressure sensor
* OLED display
* Force sensing resistor (FSR)

---

## Software Components

* Unity
* Meta XR SDK
* Blender
* Arduino IDE
* Visual Studio Code
* Python
* Git / GitHub
* draw.io

---

## Communication Architecture

The Meta Quest 3 executes the mixed reality application developed in Unity.

Unity processes user interactions and transmits haptic commands via Bluetooth Low Energy (BLE) to the ESP32 microcontroller.

The ESP32 controls:

* Pneumatic pump
* Solenoid valve
* Vibration motor

The haptic glove provides physical feedback to the user through inflation and vibration.

---

## Expected Functions

### Pneumatic Feedback

* Inflate membrane during object grab
* Maintain pressure while holding object
* Deflate membrane upon release

### Vibrotactile Feedback

* Interaction confirmation
* Object status feedback
* Audio-related feedback

### Object Manipulation

* Grab virtual sound objects
* Move virtual sound objects
* Release virtual sound objects

---

## Project Constraints

* Budget below 500 €
* Development duration limited to academic project schedule
* Portable wearable design
* Wireless communication
* Real-time response

---

## Expected Outcome

A functional mixed reality prototype demonstrating tangible interaction with virtual audio objects through a wearable pneumatic and vibrotactile glove integrated with Meta Quest 3.
