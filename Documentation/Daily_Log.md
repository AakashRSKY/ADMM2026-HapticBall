# Daily Log

## 2026-06-04

### Time Spent

Approx. 6 hours

### Activities Completed

* Installed Unity
* Installed Visual Studio Community
* Installed VS Code
* Installed Arduino IDE
* Installed Git
* Installed Blender
* Created GitHub repository
* Configured Git
* Created project folder structure
* Created Project Overview
* Created Requirements Specification
* Created Black-Box Model
* Created Functional Decomposition
* Created System Architecture
* Created Communication Architecture
* Created State Machine
* Created Software Architecture
* Created Interaction Table
* Created Risk Assessment
* Created Decision Log

### Decisions Made

* ESP32 selected as sole controller
* Advanced controls moved to AR interface
* Glove limited to grab, hold, release, tap and haptic feedback

### Issues Encountered

* Meta developer portal access issue
* Initial Git configuration required user identity setup

### Next Steps

* Create Unity MR project

## 2026-06-12

### Time Spent

Approx. 2-3 hours

### Activities Completed

* Reviewed existing project architecture
* Evaluated feasibility of pneumatic feedback concept
* Replaced pneumatic membrane concept with tendon/string force-feedback concept
* Updated Project Overview
* Updated Requirements Specification
* Updated Black-Box Model
* Updated Functional Decomposition
* Updated System Architecture
* Updated Communication Architecture
* Updated State Machine
* Updated Software Architecture
* Updated Interaction Table
* Updated Risk Assessment
* Updated Decision Log
* Updated associated draw.io diagrams
* Performed documentation consistency review

### Key Design Decisions

* Pneumatic feedback subsystem removed
* Servo-based tendon/string force-feedback mechanism selected
* ESP32-S3 selected as primary controller
* DRV2605L + LRA architecture selected for haptic feedback
* Audio-sphere interaction concept retained
* AR control interface retained

### Issues Encountered

* Original architecture depended heavily on pneumatic components
* Multiple documents required synchronization after concept change
* System architecture required redesign to reflect force-feedback mechanism

### Outcome

Successfully migrated the entire project from a pneumatic-feedback architecture to a tendon/string force-feedback architecture while preserving the original mixed reality interaction concept.

### Next Steps

* Final repository consistency check
* Update remaining diagrams if required
* Create Unity project
* Begin Week 2 software implementation