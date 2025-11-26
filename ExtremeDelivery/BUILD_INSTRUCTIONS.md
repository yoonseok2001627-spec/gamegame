# Extreme Delivery - Build Instructions

## Prerequisites
- Unity 2021.3 LTS or later.
- iOS or Android Build Support module installed.

## Setup Steps
1. **Create Project**: Open Unity Hub and create a new 2D Project.
2. **Import Files**: Copy the `Assets` folder from this output into your new Unity project's root directory.
3. **Auto-Build Scene**:
   - In Unity, go to the top menu bar.
   - Click `Antigravity > Build Prototype Scene`.
   - This will generate the Camera, Bike, Soft Body Jelly, and Ground automatically.
4. **Play**: Press the Play button.

## Controls
- **PC Editor**:
  - `A` / `D` or `Left` / `Right`: Tilt the bike.
  - `Mouse Click`: Accelerate.
- **Mobile**:
  - `Tilt Device`: Balance the bike.
  - `Touch Screen`: Accelerate.

## Troubleshooting
- **Pink Materials**: If materials are pink, the shaders might not be compatible with URP. This prototype uses the Built-in Render Pipeline standard shaders. If you are using URP, create a new Material and assign the `Universal Render Pipeline/Lit` shader.
- **Physics Instability**: If the bike jitters, increase the `Rigidbody2D` mass or adjust `Fixed Timestep` in Project Settings > Time to 0.01.
