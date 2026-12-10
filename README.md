# AR Interactive Learning System

![Unity](https://img.shields.io/badge/Unity-6.3-black?logo=unity)
![C#](https://img.shields.io/badge/Language-C%23-512BD4)
![AR Foundation](https://img.shields.io/badge/AR%20Foundation-6.3.5-blue)
![ARCore](https://img.shields.io/badge/Google-ARCore-4285F4?logo=google)
![Platform](https://img.shields.io/badge/Platform-Android-3DDC84?logo=android)

## Project Overview

The **AR Interactive Learning System** is a mobile augmented reality application developed using Unity 6, AR Foundation, and Google ARCore.

The project explores the integration of augmented reality into education by transforming conventional printed images into immersive 3D learning experiences. Users can scan supported reference images using an Android smartphone to visualize corresponding 3D animal models within their physical surroundings.

The application aims to demonstrate how immersive technologies can support visual learning and enhance the way users engage with educational content.

---

## Key Features

- Real-time image recognition and tracking
- Image-based 3D model visualization
- Support for multiple animal image targets
- Spatial placement of virtual models
- Mobile augmented reality using Google ARCore
- Integration of physical and digital learning environments
- Android application deployment

---

## Supported Animal Models

| Animal | Visualization |
|--------|---------------|
| Deer | 3D AR Model |
| Horse | 3D AR Model |
| Rabbit | 3D AR Model |
| Bear | 3D AR Model |
| Wolf | 3D AR Model |

---

## System Workflow

```mermaid
flowchart TD
    A[Launch AR Application] --> B[Activate Device Camera]
    B --> C[Scan Reference Image]
    C --> D{Image Recognized?}
    D -->|Yes| E[Identify Image Target]
    D -->|No| C
    E --> F[Instantiate Corresponding 3D Model]
    F --> G[Display Model in Augmented Reality]
    G --> H[Update Image Tracking]
```

---

## Technology Stack

| Technology | Version / Details |
|------------|-------------------|
| Game Engine | Unity 6000.3.2f1 |
| Programming Language | C# |
| AR Framework | AR Foundation 6.3.5 |
| AR SDK | Google ARCore 6.3.5 |
| Rendering Pipeline | Universal Render Pipeline 17.3.0 |
| Target Platform | Android |
| Version Control | Git and Git LFS |

---

## Project Structure

```text
AR-Interactive-Learning-System/
│
├── Assets/
│   ├── 3D Models/
│   ├── Scenes/
│   ├── Scripts/
│   ├── Settings/
│   └── XR/
│
├── Packages/
├── ProjectSettings/
├── .gitattributes
├── .gitignore
└── README.md
```

---

## Installation and Setup

### Prerequisites

- Unity Hub
- Unity Editor 6000.3.2f1
- Android Build Support
- Android SDK and NDK
- OpenJDK
- Git and Git LFS
- ARCore-compatible Android smartphone

### Clone the Repository

```bash
git lfs install
git clone https://github.com/jaybhaiji876/AR-Interactive-Learning-System.git
cd AR-Interactive-Learning-System
git lfs pull
```

### Open the Project

1. Launch Unity Hub.
2. Select Add Project from Disk.
3. Navigate to the cloned repository.
4. Open the project using Unity 6000.3.2f1.
5. Allow Unity to import the assets and resolve dependencies.
6. Open the AR scene from the Assets/Scenes directory.

### Build and Deploy

1. Open File > Build Profiles.
2. Select Android as the target platform.
3. Connect an ARCore-compatible Android device.
4. Enable USB debugging on the device.
5. Select Build and Run.
6. Launch the application and scan a supported reference image.

---

## Academic Context

This project was developed as part of undergraduate academic coursework at **Nirma University, Ahmedabad, India**.

It explores the intersection of:

- Human-Computer Interaction (HCI)
- Augmented Reality (AR)
- Immersive Learning
- Educational Technology
- Spatial Computing
- Mobile Application Development

The project demonstrates the practical application of augmented reality technologies in creating alternative approaches to visual learning.

---

## Learning Outcomes

- Development of mobile augmented reality applications
- Implementation of image tracking using AR Foundation
- Integration of Google ARCore with Unity
- Management of multiple image targets
- Integration of 3D models into augmented environments
- Android application building and deployment
- Practical exploration of immersive educational interfaces

---

## Future Scope

- Expansion into additional educational subjects
- Solar system and astronomical visualization
- Human anatomy visualization
- Interactive educational annotations
- Audio-based learning assistance
- Improved accessibility features
- Cross-platform deployment

---

## Developer

**Jay Sanjaybhai Patel**

B.Tech in Computer Science and Engineering  
Nirma University, Ahmedabad, India

Research and development interests:

- Human-Computer Interaction
- Augmented and Virtual Reality
- Game Design and Development
- Immersive Technologies
- Accessible Interactive Systems

[GitHub Profile](https://github.com/jaybhaiji876)

---

## Third-Party Assets and Licensing

Third-party 3D models, textures, and other external assets remain subject to their respective original licences.

Unity, AR Foundation, and Google ARCore are subject to their respective terms and conditions.

---

*Exploring the potential of augmented reality to bridge the gap between conventional education and immersive digital learning.*
