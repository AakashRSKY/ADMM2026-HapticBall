# System Architecture

The Haptic Ball Device consists of four primary subsystems:

1. Mixed Reality Subsystem
2. Embedded Control Subsystem
3. Force Feedback Subsystem
4. Power Subsystem

The Mixed Reality Subsystem executes the Unity application on the Meta Quest 3 and manages user interaction with virtual audio objects.

The Embedded Control Subsystem is based on an ESP32-S3 microcontroller and handles wireless communication, actuator control, and force-feedback management.

The Force Feedback Subsystem generates resistance through a servo-controlled tendon/string mechanism and generates vibrotactile feedback through multiple LRA actuators driven by DRV2605L haptic drivers.

The Power Subsystem supplies electrical energy to all embedded components using a rechargeable LiPo battery and charging circuitry.

The overall system enables users to interact with virtual audio spheres while experiencing both force-feedback resistance and vibrotactile feedback.

![System Architecture](Diagrams/SystemArchitecture.svg)