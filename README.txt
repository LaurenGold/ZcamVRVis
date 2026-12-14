# Mastcam-Z Mesh Visualization in Unity

## Overview

This project focuses on immersive visualization of 3D terrain meshes reconstructed from Mastcam-Z imagery acquired by NASA's Mars 2020 Perseverance rover.

The meshes are generated using Christian Tate's **Rover Photogrammetry Pipeline (RPP)** and imported into Unity for interactive exploration in virtual reality (VR).

## Data Sources

- **Reconstruction Pipeline:** [Rover Photogrammetry Pipeline (RPP)](https://github.com/ctate7163/RPP)
- **Mesh Dataset:** [Hugging Face – RPP/RPV](https://huggingface.co/datasets/ctate7163/rpp-rpv/tree/main)
- **Web-based Viewer:** [Rover Photogrammetry Viewer (RPV)](https://ctate7163.github.io/rpv/)

The reconstructed meshes are provided in GLB (`.glb`) format and can be downloaded from the `viewer` subdirectories within the Hugging Face dataset.

## Unity Setup

**Unity Version:** 2021.3.45f1

### Required Packages

| Package | Package ID | Purpose |
|---|---|---|
| glTFast | `com.unity.cloud.gltfast` | Import GLB and glTF models |
| XR Plug-in Management | `com.unity.xr.management` | Configure XR platforms |
| XR Interaction Toolkit | `com.unity.xr.interaction.toolkit` | VR interaction and locomotion |
| OpenXR Plugin | `com.unity.xr.openxr` | OpenXR-compatible headset support |

### Package Installation

1. Open the project in Unity.
2. Navigate to **Window → Package Manager**.
3. Select **Unity Registry** to locate and install the XR packages.
4. To install glTFast, click **+ → Add package by name**.
5. Enter `com.unity.cloud.gltfast` and specify version `5.2.0`.
6. Navigate to **Edit → Project Settings → XR Plug-in Management** and enable OpenXR for the target platform.

## Importing Meshes

1. Navigate to the Hugging Face dataset.
2. Select the desired sol and rover station.
3. Open the `viewer` directory.
4. Download the desired `.glb` file, such as a `*_station_mesh.glb` file.
5. Import the file into the Unity project's `Assets` directory.
6. Drag the imported model into the scene.

Preserve the original mesh scale and verify its orientation, materials, and textures after importing.

## Acknowledgments

- Christian Tate, Malin Space Science Systems — Rover Photogrammetry Pipeline and reconstructed datasets.
- NASA/JPL-Caltech/MSSS/ASU — Mastcam-Z imagery.

Developed at the **Spatial Media Lab, University of Houston**.