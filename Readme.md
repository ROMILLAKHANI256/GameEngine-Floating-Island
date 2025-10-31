# Assignment 6: Rendering a 3D Scene with Phong Lighting, Camera, and User Input

## Overview
This project is a simple **OpenGL 3D rendering setup using C# with OpenTK**.  
It renders a 3D scene including:  

- **Multiple cubes floating in the air**  
- **Three pyramids (mountains) side by side**  
- **A dynamic floor plane** with sinusoidal movement  
- **Phong lighting** with ambient, diffuse, and specular components  
- **User-controlled camera and light movement**  

---

## Libraries Used
- **System.Drawing**  
- **[OpenTK](https://opentk.net/)** – C# wrapper for OpenGL, OpenAL, and OpenCL (cross-platform).  
  Install via **NuGet** in Visual Studio 2022.
- **Vector3, Matrix4, Quaternion** for 3D math and transformations  
- Shader management for rendering with **vertex and fragment shaders**  
- Texture loading and mapping  

---

## Features
- **3D Cube Geometry with Textures** – Rotating and floating cubes.  
- **3D Pyramid Geometry (Mountains)** – Scaled pyramids with dynamic bobbing effect.  
- **Floor Plane** – Moves up and down smoothly to simulate terrain.  
- **Perspective Projection & View Matrix** – Proper 3D depth and camera perspective.  
- **Depth Testing** – Correct face ordering for overlapping objects.  
- **Transformations**
  - Rotation: cubes rotate automatically around the Y-axis  
  - Translation: cubes and pyramids positioned dynamically  
  - Scaling: pyramids scaled to appear mountain-like  
- **Lighting**
  - Phong shading: ambient, diffuse, specular
  - Movable point light controlled via arrow keys  
  - Toggleable light on/off with `E` key  

---

## Operations Implemented

### Vector Operations
- Addition: `v1 + v2`  
- Subtraction: `v1 - v2`  
- Dot Product: `Vector3.Dot(v1, v2)`  
- Cross Product: `Vector3.Cross(v1, v2)`  

### Matrix Operations
- Identity Matrix: `Matrix4.Identity`  
- Scaling: `Matrix4.CreateScale()`  
- Rotation: `Matrix4.CreateRotationX()` / `Matrix4.CreateRotationY()`  
- Translation: `Matrix4.CreateTranslation()`  
- Combining transformations: `scale * rotation * translation`  

---

## Controls

- **Camera**
  - `W`, `A`, `S`, `D` – Move forward, left, back, right  
  - Mouse movement – Rotate camera view  
  - Scroll – Zoom in/out  
  - `Tab` – Lock/unlock cursor  

- **Light**
  - Arrow Keys – Move light position (X/Z)  
  - `E` – Toggle light on/off  

- **Program**
  - `Escape` – Exit application  

---

## How to Run

### Prerequisites
- [.NET 7 or .NET 8 SDK](https://dotnet.microsoft.com/en-us/download)  
- Visual Studio 2022 (**.NET desktop development** workload)  
- Git (optional, for cloning)  

---

### Using Visual Studio 2022
1. Clone the repository using `git clone` or download the ZIP.  
2. Open the project:
   - File → Open → Project/Solution → select `Game.sln`  
3. Run the program:
   - Press `F5` (Debug mode) or `Ctrl+F5` (Run without debugging)  

- A window should appear with:
  - **Floating cubes**  
  - **Three side-by-side mountains (pyramids)**  
  - **Dynamic floor plane**  
  - **Interactive camera and light control**  
