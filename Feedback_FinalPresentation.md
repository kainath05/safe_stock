# Milestone 6: Final Presentation - Feedback

| Team name        | Safe Stock                         |
| ---------------- | ---------------------------------- |
| **Grade**        | 23.5/25                            |
| **Team members** | Kainath <br>Brayden <br>Amaan <br> |

## Comments

#### Demo:

- Have auto rules implemented
- buzzer turns on on the door state
- led turns red when motion detected
- fans turn on automatically on temperature above threshold
- push notifications on noise detected
- realtime db
  

<u>Debt:</u>

- Setting the Telemetry interval.
- Push notifications on noise detected.
  

<u>Disconnection handling</u>

- App doesn't provide proper informative error messages. -1

#### Code quality:





### Subsystems


#### Subsystem 1: Inventory Tracking & Security
- Door sensor
- Motion sensor
- _Buzzer_
- _LED_ 
  
####  Subsystem 2: Climate Control
- Temperature/humidity sensor
- _Fans_
- Noise sensor
  
#### Subsystem 3: Asset Tracking & Geofencing (Brayden's)
- GPS
- Accelerometer 
- _Buzzer_

### Users
User 1: Warehouse Manager
- Has access to all pages
  

User 2: Security Officer
- Assets
- Warehouse
- not climate
## Detailed breakdown

| **Evaluation Criteria**                                      | Grade | **total** |
| ------------------------------------------------------------ | ----- | --------- |
| Final Demo                                                   |       | **5%**    |
| Well prepared and organized                                  |  1    | 1         |
| Respecting the time limit                                    |  1    | 1         |
| App is functional (no major crashes)                         |  2    | 2         |
| Clear explanation of design choices                          |  1    | 1         |
| **Project Documentation**                                    |       | **5%**    |
| App Overview & future works                                  | 1 | 1         |
| App Setup -> missing a few steps on the connection strings. | 1.5 | 2         |
| UML diagram                                                  | 2 | 2         |
| **App Dev III - App implementation**                         |       | **15%**   |
| IoT Hub Communication                                        |  5    | 5         |
| App Advance Views                                            |  3   | 3         |
| App Robustness<br>App does not crash (Exceptions handled properly)<br>App checks for connectivity <br>App provides proper informative error messages. | 2 | 3         |
| Would-like-to-have features <br>Automated rules <br>Severity metrics <br>Alerts <br>Realtime database | 1 | 1         |
| User Roles (clear separation of views)                       | 1 | 1         |
| Code Quality & Comments                                      | 2 | 2      |
