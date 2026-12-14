# Mastcam-Z Mesh Visualization in Unity

Developed at the **Spatial Media Lab, University of Houston**.

## Overview

This project explores immersive visualization of 3D terrain meshes reconstructed from Mastcam-Z imagery acquired by NASA's Mars 2020 Perseverance rover. The meshes are generated using Christian Tate's Rover Photogrammetry Pipeline (RPP) and imported into Unity for interactive exploration in virtual reality (VR).

## Data Sources

- [Rover Photogrammetry Pipeline (RPP)](https://github.com/ctate7163/RPP) — reconstruction pipeline
- [Hugging Face RPP/RPV Dataset](https://huggingface.co/datasets/ctate7163/rpp-rpv/tree/main) — reconstructed GLB meshes
- [Rover Photogrammetry Viewer (RPV)](https://ctate7163.github.io/rpv/) — web-based visualization

The reconstructed meshes are provided in GLB (`.glb`) format.

## Unity Setup

**Unity version:** 2021.3.45f1

### Required Packages

| Package | Package ID | Purpose |
| --- | --- | --- |
| glTFast (5.2.0) | `com.unity.cloud.gltfast` | GLB and glTF import |
| XR Plug-in Management | `com.unity.xr.management` | XR platform configuration |
| XR Interaction Toolkit | `com.unity.xr.interaction.toolkit` | VR interaction and locomotion |
| OpenXR Plugin | `com.unity.xr.openxr` | OpenXR headset support |

### Installation

1. Open the project in Unity.
2. Navigate to **Window > Package Manager**.
3. Install the XR packages from the Unity Registry using versions compatible with Unity 2021.3.
4. For glTFast, select **+ > Add package by name** and enter `com.unity.cloud.gltfast` with version `5.2.0`.
5. Navigate to **Edit > Project Settings > XR Plug-in Management** and enable OpenXR for the target platform.

## Importing Meshes

1. Open the [mesh dataset](https://huggingface.co/datasets/ctate7163/rpp-rpv/tree/main).
2. Locate the desired reconstruction in the dataset's `viewer` subdirectories and download the `.glb` file.
3. Place the downloaded file in the Unity project's `Assets` directory.
4. Drag the imported model into the scene.
5. Verify the mesh scale, orientation, materials, and textures.

## Acknowledgments

- **Original Mastcam-Z imagery:** NASA/JPL-Caltech/ASU/MSSS.
- **3D mesh reconstructions:** Christian Tate — [Rover Photogrammetry Pipeline (RPP)](https://github.com/ctate7163/RPP).
