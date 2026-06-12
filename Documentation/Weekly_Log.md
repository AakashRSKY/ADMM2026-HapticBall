# Weekly Log

## Week 1 – System Design and Project Setup

### Objectives

* Establish development environment
* Define system requirements
* Create architecture documentation
* Finalize interaction concept

### Completed

* Development environment configured
* GitHub repository created
* Project documentation structure established
* Requirements specification completed
* Black-box model completed
* Functional decomposition completed
* System architecture completed
* Communication architecture completed
* State machine completed
* Software architecture completed
* Interaction table completed

### Key Decisions

* Meta Quest 3 selected as MR platform
* ESP32 selected as controller
* Pneumatic membrane selected for tangible feedback
* AR interface selected for advanced controls

### Risks Identified

* BLE communication reliability
* Component delivery delays
* Pneumatic response time

### Progress Assessment

Week 1 objectives achieved successfully. Project is prepared for Unity development while awaiting hardware delivery.

### Plan for Week 2

* Create Unity MR project
* Enable hand tracking
* Implement virtual audio spheres
* Implement object grabbing and movement
* Prepare BLE communication framework

## Week 1 – System Design and Architecture Definition

### Objectives

* Establish development environment
* Define system requirements
* Develop system architecture
* Finalize interaction concept
* Select physical feedback mechanism

### Completed

* Development environment configured
* GitHub repository created
* Project structure established
* Requirements specification completed
* Black-box model completed
* Functional decomposition completed
* System architecture completed
* Communication architecture completed
* State machine completed
* Software architecture completed
* Interaction table completed
* Risk assessment completed
* Decision log completed

### Major Design Revision

The original pneumatic membrane concept was replaced by a servo-based tendon/string force-feedback mechanism.

Reasons:

* Reduced mechanical complexity
* Improved portability
* Lower power consumption
* Faster response
* Better suitability for wearable integration

The overall mixed reality audio-sphere interaction concept remained unchanged.

### Final Architecture

Mixed Reality Layer

* Meta Quest 3
* Unity

Communication Layer

* Bluetooth Low Energy

Embedded Layer

* ESP32-S3

Force Feedback Layer

* Servo Motor
* Tendon/String Mechanism
* Finger Locking System

Haptic Feedback Layer

* DRV2605L
* LRA Actuators

### Risks Identified

* BLE communication reliability
* Servo performance
* Tendon/string reliability
* Component delivery delays
* Final integration complexity

### Progress Assessment

Week 1 objectives successfully completed.

System architecture has been finalized and documentation has been updated to reflect the final force-feedback concept.

### Plan for Week 2

* Create Unity project
* Establish Unity software architecture
* Implement state machine logic
* Create virtual audio sphere prototype
* Implement simulated interaction system
* Develop AR UI mockups
* Prepare BLE communication framework
* Continue development without requiring Meta Quest 3 access