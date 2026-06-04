# System Architecture

The Haptic Ball Device consists of four primary subsystems:

1. Mixed Reality Subsystem
2. Embedded Control Subsystem
3. Haptic Feedback Subsystem
4. Power Subsystem

The Mixed Reality Subsystem executes the Unity application on the Meta Quest 3 and manages user interaction with virtual audio objects.

The Embedded Control Subsystem is based on an ESP32 microcontroller and handles communication and actuator control.

The Haptic Feedback Subsystem generates pneumatic and vibrotactile feedback using an inflatable membrane, pneumatic pump, solenoid valve, and vibration motor.

The Power Subsystem supplies electrical energy to all embedded components using a rechargeable LiPo battery and charging circuitry.

![System Architecture](Diagrams/SystemArchitecture.svg)