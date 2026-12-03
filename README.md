# IronGuts Advanced VRC Mirrors

A collection of modular, performance-optimized mirror and camera prefabs for VRChat worlds, featuring full VRChat `PlayerData` persistence so user preferences carry over across sessions.

![Screenshot of the demo world showing the prefabs.](https://img.itch.zone/aW1nLzMyNTc2ODA4LnBuZw==/original/PqM9Lg.png)

## [**DEMO WORLD LINK**](https://vrchat.com/home/world/wrld_4e0f1bc6-0560-49b1-ae96-bbb33cae4336)

## [**DEMO VIDEO**](https://www.youtube.com/watch?v=39c9Dr18IhI)


## Included Prefabs

### 1. Mathematical Mirrors (360° Trigonometric Camera System)
A dynamic camera-based mirror system that lets players inspect their avatar from any angle, distance, or projection without manual camera setup.
* **Avatar-Aware Framing:** Automatically scales camera height, zoom distance, and far-clipping planes to match the local player's avatar eye height—updating in real time when switching avatars.
* **Seamless Perspective & Orthographic Modes:** Adjust Field of View (FOV) on the fly, or drop the FOV slider to `20°` or below to automatically switch into a true Orthographic projection.
* **Full 360° Control:** Adjust vertical height offset, pitch/viewing angle, and zoom percentage via interactive UI sliders with live text readouts.
* **Automatic Culling:** Dynamically tightens the camera's `farClipPlane` based on avatar height and zoom distance to minimize unnecessary world rendering.

### 2. Overworld Map
A configurable overhead map display that gives players a live view of the world—making it easy to locate friends across large or multi-level instances.
* **Customizable Bounds:** Easily frame the entire world or isolate specific zones and floors.

### 3. Zone-Aware Standard Mirror Prefab
A drag-and-drop, performance-optimized mirror setup designed for effortless integration into any world.
* **Quality Presets:** Allows users to toggle between multiple resolution and layer-mask presets (e.g., High, Medium, Low/Optimized, Cutout, and Custom) to match their hardware performance.
* **Zone-Based Positioning:** Automatically moves and activates the mirror across predefined zones based on local player detection, avoiding the overhead of running multiple active mirrors simultaneously.

## Built-In Persistence (`PlayerData`)
Every prefab in this package supports VRChat `PlayerData` persistence out of the box:
* **Cross-Session Saving:** Slider values, mirror quality modes, and view settings are automatically saved per user and restored on rejoin (`OnPlayerRestored`).
* **Multi-Instance Safe:** Persistence keys are dynamically generated from each control's full scene hierarchy path, allowing you to place multiple copies of the same prefab in a single world without key conflicts.
