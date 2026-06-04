# Risk Assessment

## Overview

This document identifies technical and project risks associated with the development of the Haptic Ball Device and defines mitigation strategies.

| ID | Risk                                 | Probability | Impact | Mitigation Strategy                                                            |
| -- | ------------------------------------ | ----------- | ------ | ------------------------------------------------------------------------------ |
| R1 | BLE communication instability        | Medium      | High   | Develop and test BLE communication early                                       |
| R2 | Pump inflation slower than expected  | Medium      | High   | Benchmark pump immediately after arrival                                       |
| R3 | Air leakage in membrane              | Medium      | Medium | Perform pressure and leak testing                                              |
| R4 | Unity and Quest integration issues   | Medium      | High   | Begin Unity development before hardware arrives                                |
| R5 | Component delivery delays            | High        | Medium | Complete software architecture and Unity prototype first                       |
| R6 | Battery capacity insufficient        | Low         | Medium | Calculate expected power consumption and validate experimentally               |
| R7 | Membrane uncomfortable during use    | Medium      | Medium | Conduct ergonomic testing and redesign if necessary                            |
| R8 | Limited project time for integration | High        | High   | Freeze system architecture early and complete software before hardware arrival |

## Highest Priority Risks

The highest priority risks are:

* BLE communication
* Pump performance
* Component delivery delays
* Final system integration

These risks should be addressed as early as possible during development.