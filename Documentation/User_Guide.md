# Haptic Ball Device — User Guide

## 1. Introduction

The Haptic Ball Device is a mechatronic interaction system developed to provide a more natural way of interacting with virtual sound objects. The system combines hand tracking, a virtual environment, wireless embedded control, mechanical force feedback, and vibrotactile feedback.

The device was developed as part of the Applied Design Methodology in Mechatronics (ADMM) course at Hamburg University of Technology (TUHH) during the Summer Semester 2026, in collaboration with the ligeti zentrum. The project focused on making interaction with spatial audio more tangible by allowing users to physically grab, move, and manipulate virtual sound objects.

The final prototype integrates mechanical, electrical, and software components into a compact mechatronic interaction device. The system combines force feedback, vibrotactile feedback, and wireless communication with the Meta Quest 3.

This guide explains the device, its components, its operating principle, the normal operating procedure, testing procedures, troubleshooting, maintenance, limitations, and technical background.

---

# 2. Purpose of the Device

Spatial audio allows sounds to be perceived as originating from different positions in a three-dimensional environment. However, interaction with virtual sound objects has traditionally relied heavily on two-dimensional input devices such as a mouse or touchscreen.

This creates a mismatch between the three-dimensional virtual environment and the two-dimensional method used to control it. The user must translate physical movements into indirect input, which can make the interaction less intuitive.

The Haptic Ball Device was developed to address this problem by combining natural hand movement with physical feedback. The intended interaction allows users to:

* Grab virtual sound objects.
* Move virtual sound objects.
* Manipulate virtual sound objects.
* Receive physical resistance while interacting.
* Receive vibrotactile feedback during interaction.

The objective is to make interaction with virtual sound objects more direct, tangible, and immersive.

---

# 3. System Overview

The Haptic Ball Device consists of three main subsystems:

**Mechanical subsystem**

The mechanical subsystem provides physical force feedback through a cable-driven tensioning and locking mechanism mounted on the back of the hand. A spring-based retraction mechanism maintains constant cable tension and prevents slack. When a grasping action is detected, a servo-driven locking mechanism blocks the cables and generates a perceivable resisting force.

**Electrical subsystem**

The electrical subsystem provides central control for the device. An ESP32 microcontroller handles communication with the Meta Quest 3, controls the servo and vibration motor, and coordinates the embedded components. The power-management system provides stable operating voltages.

**Software subsystem**

The software subsystem connects the physical device to the virtual environment. Unity processes user interactions, updates virtual sound objects, and communicates wirelessly with the embedded controller.

A simplified system flow is:

**User → Meta Quest 3 → Unity → ESP32 → Actuators → Physical Feedback → User**

The final system was integrated so that these subsystems operate together as one mechatronic device.

---

# 4. System Architecture

The complete architecture consists of the following principal elements:

**Virtual side**

* Meta Quest 3
* Hand tracking
* Unity application
* Virtual sound objects
* Interaction logic

**Embedded side**

* ESP32 controller
* Bluetooth communication
* Servo motor
* Vibration motor
* Embedded electronics
* Power-management system

**Mechanical side**

* Haptic glove
* Finger attachments
* String/cable routing
* Spring-based retraction unit
* Locking mechanism
* Mechanical housing

The interfaces identified for the final system include Bluetooth communication, servo PWM control, power connections, battery supply, SPI Flash, and JTAG debugging.

The Meta Quest 3 provides the hand-tracking information, Unity manages the virtual environment and interaction logic, and the ESP32 acts as the central embedded control unit.

---

# 5. Hardware Components

## 5.1 Meta Quest 3

The Meta Quest 3 provides the virtual-reality environment and hand-tracking capability required for interaction.

During operation, the system uses the user's hand movement as an input to the virtual environment. The hand-tracking information is used to determine interactions with virtual sound objects.

The Meta Quest 3 is therefore the main interface through which the user sees and interacts with the virtual environment.

---

## 5.2 Haptic Glove

The haptic glove is the physical interface worn by the user.

The glove provides the mounting structure for the mechanical components and allows the mechanical feedback system to be positioned relative to the user's hand.

It serves as the interface between the user's hand and the cable-driven force-feedback mechanism.

---

## 5.3 Finger Attachments

Finger attachments connect the user's fingers to the mechanical cable system.

They allow movement of the fingers to interact with the tensioning system and provide the physical connection required for force-feedback generation.

Before operation, the finger attachments should be checked to ensure that they are properly positioned and securely attached.

---

## 5.4 Tension Strings

The device uses strings or cords as part of its cable-driven force-feedback mechanism.

The strings transfer movement through the mechanical system and are involved in generating resistance when the locking mechanism is engaged.

The string routing is part of the mechanical subsystem and should remain unobstructed during operation. The final prototype specifically identifies finger attachment, string routing, blocking mechanism, and spring-based retraction as key mechanical elements.

---

## 5.5 Spring-Based Retraction Mechanism

The spring-based retraction unit maintains tension in the cords.

Its purpose is to prevent slack and provide smooth, controlled cable guidance during interaction.

When the user moves the fingers, the retraction mechanism compensates for cable movement and maintains the required tension.

This mechanism is important for reliable operation because loose cables could interfere with the intended interaction and mechanical feedback.

---

## 5.6 Locking Mechanism

The locking mechanism is responsible for creating mechanical resistance.

When a grasping interaction is detected, the servo-driven mechanism blocks the cords. Once the cords are blocked, further movement is restricted and the user experiences a resisting force.

This mechanical resistance is the main source of force feedback in the prototype.

---

## 5.7 Servo Motor

The servo motor controls the mechanical locking mechanism.

The ESP32 sends the appropriate control signal to the servo. The servo then moves the blocking mechanism between its corresponding states.

The servo is therefore the actuator that converts an electrical control command into mechanical force-feedback behavior.

---

## 5.8 Vibration Motors

The vibration motor provides vibrotactile feedback.

Unlike the servo mechanism, which produces resistance through the mechanical system, the vibration motor provides a localized tactile sensation.

The ESP32 controls the vibration motor based on the interaction information received from the software system.

---

## 5.9 ESP32 Controller

The ESP32 is the central control unit of the device.

It is responsible for:

* Communication with the Meta Quest 3/software system.
* Control of the servo motor.
* Control of the vibration motor.
* Coordination of the embedded components.
* Interaction with the power-management system.

The ESP32 is therefore the main bridge between the virtual interaction and the physical hardware.

---

## 5.10 Electronics Housing

The electronics are integrated into the physical prototype housing.

The housing protects and supports the embedded components while keeping the complete system compact enough for wearable operation.

The final prototype was specifically developed as a compact mechatronic interaction device rather than a laboratory-only stationary system.

---

## 5.11 Power System

The power system supplies the electrical energy required by the embedded components and actuators.

The documented system architecture identifies a battery package, batteries, 3.3 V supply, 6 V supply, and an external charger as part of the electrical and power interfaces.

The power-management system is intended to provide stable operating voltages for reliable operation.

The exact charging time, battery capacity, runtime, and charging procedure are not specified in the available project documentation and should therefore be taken from the actual hardware configuration used with the prototype.

---

# 6. Software Components

The software subsystem is responsible for connecting the virtual interaction with the embedded hardware.

The key software responsibilities are:

* Processing user interaction.
* Updating virtual sound objects.
* Managing the virtual environment.
* Communicating with the embedded controller.
* Synchronizing virtual interaction and physical feedback.

Unity is the primary software environment described in the project documentation. It communicates wirelessly with the embedded controller and maintains the interaction between the virtual and physical systems.

The detailed Unity project structure, scene names, scripts, network configuration, and software installation steps are not specified in the available project material. Therefore, this guide describes the functional role of the software rather than inventing specific menu names or configuration values.

---

# 7. How the Device Works

The device operates as a continuous interaction loop.

First, the Meta Quest 3 tracks the user's hand. The virtual environment uses this hand movement as input.

Unity processes the interaction with virtual sound objects and determines how the virtual environment should respond.

Relevant information is then communicated to the ESP32.

The ESP32 controls the physical feedback mechanisms. The servo can activate the mechanical locking mechanism, while the vibration motor provides vibrotactile feedback.

The user then perceives the resulting physical feedback while continuing to interact with the virtual sound object.

The complete sequence is:

**Hand movement → Hand tracking → Virtual interaction → Wireless communication → ESP32 control → Physical feedback → User perception**

The system was integrated specifically to synchronize the virtual environment and physical haptic response.

---

# 8. Before First Use

Before using the device for the first time, become familiar with the complete physical and virtual system.

Check that:

* The haptic glove is available.
* The finger attachments are present.
* The cords are properly routed.
* The spring-based retraction mechanism is intact.
* The locking mechanism moves correctly.
* The electronics housing is closed and secure.
* The battery system is available.
* The Meta Quest 3 is available.
* The Unity application is available.
* Wireless communication between the relevant systems is configured.

Because the project documentation does not provide a specific first-time setup checklist, the first inspection should be treated as a general system-integrity check rather than as a prescribed manufacturer procedure.

---

# 9. Preparing the Operating Environment

The device requires both the physical hardware and the virtual software environment.

Prepare the following:

1. Physical haptic device.
2. Meta Quest 3.
3. Battery/power system.
4. Embedded electronics.
5. Unity application.
6. Wireless communication between the virtual and embedded systems.

The system architecture specifically identifies wireless communication between the virtual environment and the ESP32, with the ESP32 serving as the central control interface.

Ensure that the operating area is clear enough for natural hand movement and that the user can safely move the hand without pulling unnecessarily on the cables.

---

# 10. Inspecting the Device

Before putting the device on, visually inspect the hardware.

Check the glove for damage and make sure all attachments are secure.

Inspect the cables and string routing for:

* Tangling.
* Excessive slack.
* Detachment.
* Visible damage.
* Obstructions.

Check that the spring-based retraction mechanism can operate freely.

Inspect the locking mechanism and ensure that there are no obvious mechanical obstructions.

Finally, check the electronics housing and battery connections for visible damage.

Do not use the device if a mechanical or electrical component is visibly damaged.

---

# 11. Putting on the Haptic Glove

Put the glove on so that it fits securely and comfortably around the hand.

The finger attachments must align with the intended fingers and should not interfere with normal finger movement.

The cable system should be routed so that the cords do not cross unnecessarily or become caught on clothing or surrounding objects.

The glove should remain secure during hand movement. It should not be loose enough to shift significantly during operation.

The available project documentation confirms the presence of the glove, finger attachments, and string routing, but does not specify a particular fastening system or fitting sequence. The exact attachment method therefore depends on the physical prototype.

---

# 12. Checking the Mechanical System

After putting on the glove, perform a basic mechanical check.

Move the fingers slowly through their normal range of movement.

The cables should remain guided by the spring-based retraction system.

You should not observe:

* Unexpected cable slack.
* Cable entanglement.
* Sudden mechanical blocking.
* Unusual resistance when the system is not intentionally providing feedback.
* Loose mechanical components.

The spring-based retraction mechanism is intended to maintain constant tension and provide smooth cable guidance.

---

# 13. Starting the Hardware

Turn on or connect the power system according to the configuration of the prototype.

The electrical system supplies the ESP32, servo, vibration motor, and associated embedded electronics.

Confirm that the ESP32 is operating before attempting to use the virtual environment.

The exact physical power switch, charging connector, startup indicator, and power-on sequence are not documented in the available project files. These should therefore be verified against the actual hardware implementation.

---

# 14. Starting the Meta Quest 3

Start the Meta Quest 3 and enter the environment required by the project.

The headset is required for hand tracking and interaction with the virtual sound objects.

Confirm that hand tracking is available before beginning the interaction.

The exact Meta Quest interface sequence is not defined in the project documentation, so the current headset software interface should be followed where necessary.

---

# 15. Starting the Unity Application

Start the Unity application containing the Haptic Ball Device virtual environment.

The Unity system should provide the virtual environment and sound objects required for the interaction.

Confirm that:

* The correct application is running.
* The intended scene/environment is loaded.
* Virtual sound objects are visible or otherwise available for interaction.
* The software is ready to communicate with the embedded controller.

Unity is responsible for processing interaction, updating virtual sound objects, and communicating with the embedded hardware.

---

# 16. Establishing Wireless Communication

The device relies on wireless communication between the virtual system and the ESP32.

The documented architecture identifies Bluetooth communication and Bluetooth data exchange as system interfaces.

Before interaction, ensure that the required wireless connection has been established.

A successful connection should allow interaction information to reach the ESP32 and physical actuator commands to be generated.

If the application is running but physical feedback does not occur, communication between the virtual and embedded systems should be one of the first things checked.

---

# 17. Confirming Hand Tracking

Move the hand slowly within the Meta Quest 3 environment.

Check whether the virtual system correctly follows the hand.

Try several basic movements:

* Open the hand.
* Close the hand.
* Move the hand forward.
* Move the hand backward.
* Move the hand sideways.

The exact tracked gesture set depends on the implementation of the Unity application. The documented system requirement is that the Meta Quest 3 provides hand movement information for interaction.

---

# 18. First Interaction

Once the hand tracking and communication systems are functioning, begin with a simple interaction.

Locate a virtual sound object and move the hand toward it.

Perform the intended grasping action.

During a successful interaction, the software should recognize the interaction and the physical system should provide the corresponding haptic response.

Start slowly during the first test so that the mechanical behavior can be observed without unnecessary loading of the mechanism.

---

# 19. Interacting With Virtual Sound Objects

The main purpose of the device is to make virtual sound objects physically manipulable.

The intended interaction includes:

* Locating a virtual sound object.
* Moving the hand toward the object.
* Grasping the object.
* Moving the object through the virtual environment.
* Manipulating the object.
* Releasing the object.

The project specifically identifies intuitive grabbing, moving, and manipulating of virtual sound objects as the principal interaction objective.

The exact behavior of each virtual sound object depends on the Unity implementation.

---

# 20. Force Feedback

Force feedback is produced by the mechanical subsystem.

When the required grasping action is detected, the servo activates the locking mechanism.

The locking mechanism blocks the cables, which limits further movement and produces a perceivable resisting force.

The force-feedback process is therefore:

**Grasp detection → Servo movement → Cable locking → Mechanical resistance**

The purpose of this mechanism is to provide the user with a physical sensation corresponding to the virtual interaction.

Force feedback should feel intentional and controlled. Unexpected or excessively abrupt resistance should be treated as a possible mechanical or control problem.

---

# 21. Vibrotactile Feedback

Vibrotactile feedback is produced by the vibration motor.

The vibration motor is controlled by the ESP32 and provides a tactile sensation through vibration.

Vibrotactile feedback complements the force feedback and the visual and audio information provided by the virtual environment.

The prototype therefore combines more than one form of physical feedback rather than relying only on mechanical resistance.

---

# 22. Normal Operation

During normal operation, the user should be able to move naturally while interacting with the virtual sound objects.

The system operates continuously through the following sequence:

1. The Meta Quest 3 tracks hand movement.
2. Unity processes the interaction.
3. The virtual environment is updated.
4. Relevant interaction data is communicated to the ESP32.
5. The ESP32 controls the physical actuators.
6. Force feedback is generated when required.
7. Vibrotactile feedback is generated when required.
8. The user responds to the physical feedback.
9. The interaction continues.

This represents the intended integrated operation of the mechanical, electrical, and software subsystems.

---

# 23. Ending an Interaction

When an interaction with a virtual sound object is complete, release the object using the intended Unity interaction.

Allow the mechanical system to return to its normal state.

Do not deliberately pull or stretch the cables after the interaction has ended.

Allow the spring-based retraction mechanism to maintain cable tension and return the system to its resting configuration.

---

# 24. Shutdown Procedure

A safe shutdown should be performed in the following general order:

1. End the current virtual interaction.
2. Exit or stop the Unity application.
3. Stop the wireless interaction.
4. Switch off the embedded hardware/power system.
5. Remove the glove carefully.
6. Inspect the mechanical system for any abnormal condition.
7. Store the device in a safe location.

The exact software shutdown command and physical power controls are not specified in the project documentation. The actual prototype's implemented controls should therefore be followed.

---

# 25. Troubleshooting

## Device does not respond

Check:

* Battery/power supply.
* ESP32 power.
* Wireless communication.
* Unity application.
* Meta Quest hand tracking.

The ESP32 is the central control unit, so a failure at the controller or communication layer can affect both mechanical and vibration feedback.

## Hand movement is not detected

Check that:

* The Meta Quest 3 is operating correctly.
* Hand tracking is active.
* The hand is within the tracked area.
* The Unity application is receiving the required input.

## Virtual object moves incorrectly

Check:

* Hand tracking.
* Unity interaction logic.
* Wireless communication.
* Virtual object interaction state.

## Force feedback does not occur

Check:

* ESP32 operation.
* Communication.
* Servo motor operation.
* Mechanical locking mechanism.
* Cable routing.

## Vibration feedback does not occur

Check:

* Power supply.
* ESP32.
* Communication.
* Vibration motor.
* Control signals.

## Cables become loose

Check the spring-based retraction mechanism and cable routing.

The retraction unit is specifically intended to maintain cable tension and prevent slack.

## Mechanical resistance occurs unexpectedly

Stop the interaction and inspect:

* Cable routing.
* Locking mechanism.
* Servo position.
* Mechanical obstructions.

Do not continue operating the device if the mechanism appears mechanically stuck.

---

# 26. Diagnostic Tests

The project's verification process included several dedicated tests:

* Communication Test
* Servo Motor Test
* Vibration Motor Test
* Interface Test
* Functional Test

These tests were used to verify that the individual components and their interfaces worked correctly before evaluating the complete system.

The following sections describe the purpose of each test.

---

# 27. Communication Test

## Purpose

The communication test verifies that the virtual and embedded parts of the system can exchange the required information.

## Expected behavior

The Meta Quest 3/Unity side should be able to communicate with the ESP32, and the ESP32 should be able to respond by controlling the appropriate embedded components.

## Test sequence

1. Start the required embedded hardware.
2. Start the software environment.
3. Establish wireless communication.
4. Trigger a known interaction or test command.
5. Observe whether the ESP32 responds.
6. Confirm the relevant actuator behavior.

## Pass condition

Communication is considered successful when the command reaches the embedded system and produces the expected response.

Communication was explicitly included as one of the verification activities for the final system.

---

# 28. Servo Motor Test

## Purpose

The servo motor test verifies that the servo can respond correctly to control commands.

## Test sequence

1. Power the embedded system.
2. Send the appropriate servo command.
3. Observe servo movement.
4. Check the associated locking mechanism.
5. Confirm that the mechanism changes state as intended.

## Pass condition

The servo should respond correctly and operate the locking mechanism without unexpected mechanical behavior.

The servo is part of the central actuator system controlled by the ESP32.

---

# 29. Vibration Motor Test

## Purpose

The vibration motor test verifies that the vibration actuator responds correctly to control commands.

## Test sequence

1. Power the device.
2. Send the appropriate vibration command.
3. Observe the vibration response.
4. Confirm that the motor operates reliably.

## Pass condition

The vibration motor should respond consistently to the control command.

The vibration motor was explicitly included as an independent verification test.

---

# 30. Interface Test

## Purpose

The interface test verifies the connections between the individual subsystems.

Important interfaces include:

* Meta Quest 3 ↔ Software
* Software ↔ ESP32
* ESP32 ↔ Servo
* ESP32 ↔ Vibration Motor
* Power system ↔ Embedded electronics
* Mechanical mechanism ↔ Servo

The final system architecture explicitly identifies communication, power, PWM, Bluetooth, debugging, and embedded interfaces.

## Pass condition

All relevant subsystem interfaces operate correctly without communication, synchronization, or control errors.

---

# 31. Functional Test

## Purpose

The functional test evaluates the complete system rather than an individual component.

## Test sequence

1. Start the complete system.
2. Establish communication.
3. Confirm hand tracking.
4. Interact with a virtual sound object.
5. Trigger the intended grasp interaction.
6. Observe force feedback.
7. Observe vibrotactile feedback.
8. Continue manipulating the virtual object.
9. Release the object.
10. Confirm that the system returns to its normal state.

## Pass condition

The complete device should perform the intended interaction without failure.

Functional testing formed part of the final verification process.

---

# 32. Safety Instructions

The Haptic Ball Device contains moving mechanical parts, electrical components, battery-powered hardware, and wearable elements. The following precautions should be followed during operation.

Do not use the device when visible damage is present.

Do not operate the device if cables are tangled or mechanically obstructed.

Do not deliberately pull the cables beyond their intended operating range.

Do not force the locking mechanism manually while the system is operating.

Keep the device away from liquids.

Inspect the battery and power connections before use.

Stop operation immediately if there is:

* Unexpected mechanical resistance.
* Uncontrolled servo movement.
* Damaged wiring.
* Smoke or burning smell.
* Excessive heating.
* Abnormal vibration.
* Mechanical failure.

The project documentation focuses primarily on the prototype's engineering and functional behavior rather than providing a certified product-safety specification. Therefore, these instructions should be treated as practical operating precautions rather than as a formal safety certification.

---

# 33. Emergency Stop Procedure

If unexpected behavior occurs:

1. Stop moving the hand.
2. End the virtual interaction if possible.
3. Switch off the device power.
4. Disconnect the power source if necessary.
5. Remove the glove carefully.
6. Inspect the mechanical and electrical components.
7. Do not restart the system until the cause of the problem has been identified.

The device should not be forced back into operation after a mechanical or electrical abnormality.

---

# 34. Mechanical Inspection

Regularly inspect:

* Finger attachments.
* String routing.
* Spring-based retraction unit.
* Locking mechanism.
* Servo linkage.
* Mechanical housing.
* Glove mounting points.

Look for:

* Loose components.
* Damaged cords.
* Unexpected wear.
* Misalignment.
* Mechanical obstructions.
* Excessive slack.

The mechanical subsystem depends on smooth cable movement and constant tension, so mechanical condition directly affects the quality of force feedback.

---

# 35. Electrical Inspection

Inspect:

* ESP32 connections.
* Servo connections.
* Vibration motor connections.
* Battery connections.
* Power-management connections.
* Charging connections.
* Visible wiring.
* Electronics housing.

Do not use the device if electrical connections are damaged or loose.

The electrical system is responsible for communication, actuator control, and power management, making electrical integrity essential for overall operation.

---

# 36. Maintenance

The device should be maintained as a prototype mechatronic system.

After repeated use:

* Inspect the mechanical components.
* Check cable routing.
* Confirm spring operation.
* Inspect the locking mechanism.
* Check electrical connections.
* Check the battery system.
* Confirm that the wireless communication still functions correctly.
* Repeat the relevant diagnostic tests.

Because the prototype was designed with modularity in mind, the system provides a basis for future improvements and modifications.

---

# 37. Cleaning

Clean the wearable surfaces using methods appropriate for the actual glove and mechanical materials.

Do not allow liquid to enter:

* ESP32 electronics.
* Battery components.
* Servo motor.
* Vibration motor.
* Electrical connectors.

Disconnect power before carrying out any cleaning around the electronics.

The project documentation does not specify a material-specific cleaning procedure, so aggressive chemicals, immersion, or liquid cleaning of the electronics should be avoided.

---

# 38. Storage

When the device is not being used:

1. Switch off the electrical system.
2. Disconnect the power source where appropriate.
3. Store the cables without unnecessary sharp bends or tangling.
4. Keep the glove and mechanical components protected from excessive pressure.
5. Store the electronic components in a dry environment.
6. Keep the Meta Quest 3 and haptic hardware together where practical to avoid losing individual components.

The device should be stored in a configuration that does not continuously load the cables or locking mechanism.

---

# 39. System Limitations

The current prototype demonstrates the feasibility of tangible interaction with virtual sound objects, but it is not the final version of the intended system.

The project identifies several aspects of the prototype as important system characteristics and future development areas, including:

* Force feedback.
* Vibrotactile feedback.
* Wireless communication.
* Portable design.
* Intuitive spatial-audio interaction.

The documented project also identifies future development toward a more immersive three-dimensional audio system.

The prototype should therefore be understood as a functional research and development system rather than as a finished commercial product.

---

# 40. Future Development

The project is intended to continue in a subsequent ADMM iteration.

The stated next step is the development of a **3D Audio System** that makes the Haptic Ball Device more immersive to use.

Further development can build on the current modular architecture and the integration of mechanical, electrical, and software components.

The existing prototype provides a foundation for additional interaction scenarios and future improvements.

---

# 41. Quick Start

For experienced users, the complete startup process can be summarized as follows:

1. Inspect the haptic glove and mechanical components.
2. Put on the glove.
3. Attach the finger interfaces.
4. Check cable routing and spring tension.
5. Power the embedded system.
6. Start the Meta Quest 3.
7. Start the Unity application.
8. Establish wireless communication.
9. Confirm hand tracking.
10. Select or locate a virtual sound object.
11. Perform the intended grasp interaction.
12. Confirm force and/or vibrotactile feedback.
13. Manipulate the virtual object.
14. Release the object.
15. Shut down the system after use.

---

# 42. Troubleshooting Quick Reference

| Problem                             | Possible Cause              | First Check                             |
| ----------------------------------- | --------------------------- | --------------------------------------- |
| Device does not start               | Power problem               | Battery and power connections           |
| Hand is not tracked                 | Meta Quest tracking problem | Hand tracking and headset state         |
| Virtual object does not respond     | Unity interaction issue     | Unity application and interaction state |
| No wireless response                | Communication problem       | Bluetooth/wireless connection           |
| No force feedback                   | Servo/mechanical problem    | ESP32, servo, cable lock                |
| No vibration                        | Vibration actuator problem  | ESP32, wiring, vibration motor          |
| Cable is loose                      | Retraction problem          | Spring mechanism and routing            |
| Unexpected resistance               | Mechanical/control problem  | Locking mechanism and servo             |
| Complete system behaves incorrectly | Integration problem         | Communication and subsystem interfaces  |

The project verification process specifically separated communication, servo, vibration, interface, and complete functional testing, making these logical starting points when diagnosing faults.

---

# 43. Technical Reference

## Main System Components

| Component                    | Function                                                          |
| ----------------------------- | ------------------------------------------------------------------ |
| Meta Quest 3                 | Hand tracking and virtual-reality interaction                     |
| Unity                        | Virtual environment, interaction logic and software communication |
| ESP32                        | Central embedded controller                                       |
| Servo motor                  | Actuation of mechanical locking mechanism                         |
| Vibration motor              | Vibrotactile feedback                                             |
| Cable/string system          | Mechanical force-feedback transmission                            |
| Spring-based retraction unit | Maintains cable tension                                           |
| Locking mechanism            | Creates mechanical resistance                                     |
| Battery system               | Portable power source                                             |
| Power-management system      | Provides stable operating voltages                                |

The roles above are derived from the documented system architecture and subsystem descriptions.

## Documented Interfaces

The final system architecture identifies:

* Bluetooth data.
* Bluetooth communication.
* PWM control for the servo.
* 3.3 V power.
* 6 V power.
* Battery package.
* Batteries.
* External charger.
* SPI Flash.
* JTAG debugging.
* Mechanical and physical interfaces.

Specific electrical ratings beyond the documented voltage labels, communication protocol parameters, pin assignments, servo pulse widths, battery capacity, current consumption, and software configuration values are not provided in the available project files.

---

# 44. Project Information

**Project:** Haptic Ball Device for Intuitive Interaction with Virtual Sound Objects

**Course:** Applied Design Methodology in Mechatronics (ADMM)

**Institution:** Hamburg University of Technology (TUHH)

**Institute:** Institute for Mechatronics in Mechanics

**Semester:** Summer Semester 2026

**Project Partner:** ligeti zentrum

**Lecturer:** Prof. Dr.-Ing. Thorsten A. Kern

**Supervisor:** Juliana Lüer, M.Sc.

**Project Team:**

* Jantje Wenterodt
* Alexander Böker
* Aakash Rajan
* Jaffar Ibrahim
* Silas Kasulke
* Kassy Thyra Fuß

The project was developed using a structured systems-engineering approach based on the V-model. Requirements engineering, concept development, parallel subsystem development, integration, verification, and validation were used throughout the project.

---

# 45. Revision History

| Version | Date                 | Description                                   |
| ------- | -------------------- | --------------------------------------------- |
| 1.0     | Summer Semester 2026 | Initial user guide for the Haptic Ball Device |
|         |                      |                                                |
|         |                      |                                                |

---

# Final Operating Principle

The Haptic Ball Device is intended to bridge the gap between virtual three-dimensional sound interaction and physical human movement.

The Meta Quest 3 provides hand tracking and the virtual interaction environment. Unity processes the interaction and updates the virtual sound objects. Wireless communication connects the virtual system to the ESP32. The ESP32 coordinates the physical actuators, including the servo and vibration motor. The mechanical subsystem converts servo movement into physical resistance, while the vibration motor provides vibrotactile feedback.

The resulting interaction loop allows the user to physically grab, move, and manipulate virtual sound objects while receiving corresponding physical feedback. The final prototype therefore demonstrates an integrated approach combining mechanical interaction, embedded electronics, software, and virtual reality into a single mechatronic system.