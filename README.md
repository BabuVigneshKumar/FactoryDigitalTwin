# Factory Digital Twin – Unity

## 1. Project Overview

Factory Digital Twin is an interactive 3D facility monitoring application developed using Unity 6 and the Universal Render Pipeline (URP).

The application provides a virtual representation of a factory, allowing users to explore the facility, inspect individual zones, monitor operational metrics, access virtual CCTV viewpoints and view real-time weather information.

This project was developed as part of the Kloudspot Unity Developer technical assessment.

## 2. Technical Specifications

| Technology | Implementation |
|---|---|
| Game Engine | Unity 6 LTS |
| Render Pipeline | Universal Render Pipeline (URP) |
| Programming Language | C# |
| UI Framework | Unity UI (UGUI) |
| Text Rendering | TextMeshPro |
| Animation | Unity Timeline and Playable Director |
| Networking | UnityWebRequest |
| Weather API | Open-Meteo |
| Data Parsing | JSON / JsonUtility |
| Target Platform | Windows Desktop |

## 3. Implemented Features

### 3.1 Home / Overview View

- Default exterior view of the factory with the roof intact.
- Factory overview dashboard.
- Production, efficiency, power consumption and active alert indicators.
- Production progress visualization.
- Machine status donut chart.
- Zone output bar chart.

### 3.2 Interior / Roof-Lift View

- Animated roof opening and closing using Unity Timeline.
- Smooth transition between exterior and interior camera viewpoints.
- Automatic interior lighting activation.
- Interior facility information dashboard.
- Facility footfall, occupancy and temperature indicators.
- Reversible roof animation through the Home navigation button.

### 3.3 Zone / Station Views

The application supports four individual factory zones:

- Assembly Zone
- Packaging Zone
- Inspection Zone
- Storage Zone

Each zone provides a dedicated camera viewpoint, occupancy information, temperature, daily footfall and peak-hour information.

An interactive occupancy slider allows users to simulate occupancy changes and observe corresponding dashboard updates.

### 3.4 CCTV Camera Viewpoints

- Four virtual CCTV viewpoints.
- Smooth camera transitions between surveillance locations.
- Configurable camera pitch and yaw through the ZoneCameraAngle component.
- Unique camera identification.
- ON_CameraFeed_CLICK event for future external web integration.

### 3.5 Real-Time Weather Integration

Weather information is retrieved from the Open-Meteo API using UnityWebRequest.

The weather dashboard displays:

- Current temperature.
- Relative humidity.
- Weather conditions.
- Dynamic weather icons.
- Weather data timestamp.

Weather information is refreshed automatically every five minutes. Basic network error handling is implemented to manage unsuccessful API requests.

The demonstration location is configurable through the Unity Inspector.

## 4. Application Architecture

The application uses separate components for camera navigation, UI management, lighting, zone information, CCTV interaction and weather integration.

| Script | Responsibility |
|---|---|
| RoofAndCameraToggle.cs | Roof animation and smooth camera transitions |
| LightSwitch.cs | Interior lighting management |
| UIManager.cs | Dashboard visibility and panel switching |
| MachineStatusChart.cs | Machine status donut chart visualization |
| ZoneOutputChart.cs | Zone output bar chart visualization |
| ZonePanelController.cs | Zone information and occupancy updates |
| ZoneLineGraph.cs | Footfall and occupancy graph implementation |
| ZoneNavigation.cs | Zone selection and camera navigation |
| ZoneCameraAngle.cs | Configurable CCTV pitch and yaw |
| CCTVController.cs | CCTV selection and camera feed event |
| WeatherManager.cs | Weather API communication and UI updates |

## 5. Application Workflow

1. The application starts in the exterior Home View.
2. Selecting Interior opens the factory roof and activates interior lighting.
3. Selecting a zone moves the camera to its dedicated inspection viewpoint and displays zone-specific information.
4. Selecting a CCTV button moves the camera to the corresponding surveillance viewpoint and triggers the camera selection event.
5. Selecting Home restores the exterior viewpoint, closes the roof and disables interior lighting.
6. The weather dashboard remains available across different facility views.

## 6. Setup and Installation

### Prerequisites

- Unity 6 LTS.
- Universal Render Pipeline.
- TextMeshPro.
- Unity Timeline package.
- Internet connection for live weather information.

### Running in Unity Editor

1. Clone or download the project repository.
2. Open Unity Hub.
3. Add the downloaded project folder.
4. Open the project using the compatible Unity Editor version.
5. Allow Unity to import the required assets and packages.
6. Open the Digital Twin scene.
7. Enter Play Mode.

## 7. Weather API Configuration

Weather Provider: Open-Meteo

API Endpoint:

https://api.open-meteo.com/v1/forecast

Requested weather parameters:

- temperature_2m
- relative_humidity_2m
- weather_code

The demonstration uses Bangalore coordinates:

- Latitude: 12.97
- Longitude: 77.59

The location and refresh interval can be modified through the WeatherManager component in the Inspector.

## 8. Design and Development Approach

- Modular component-based architecture.
- Reusable camera transition system.
- Separation of UI, navigation, lighting and networking responsibilities.
- Inspector-based configuration for camera positions and weather parameters.
- Event-based CCTV selection.
- Reusable dashboard components.
- Coroutine-based asynchronous weather requests.
- Graph elements designed to be reused instead of recreated on every data update.

## 9. Known Limitations

- Factory production, occupancy, footfall and environmental sensor values use simulated demonstration data.
- Weather information is retrieved from a live external API.
- Zone footfall and occupancy graph functionality is partially implemented and requires further debugging.
- CCTV viewpoints represent virtual surveillance cameras rather than actual live video streams.
- The ON_CameraFeed_CLICK event is implemented within Unity, but external browser integration and live streaming are not connected.
- Weather availability depends on internet connectivity and API availability.

## 10. Future Enhancements

- Integration with real-time IoT sensor data.
- Live CCTV video streaming.
- WebGL deployment and JavaScript communication.
- Completion of historical footfall and occupancy analytics.
- Real-time machine monitoring.
- Dynamic alerts and notifications.
- Additional performance optimization for large-scale industrial environments.

## 11. Credits

- 3D factory model and UI design references: Provided as part of the Kloudspot technical assessment.
- UI icons: Lucide Icons — https://lucide.dev/
- Weather data: Open-Meteo — https://open-meteo.com/

Technical Assessment – Kloudspot

Developed using Unity, C#, URP, Timeline, Unity UI and REST API integration.
