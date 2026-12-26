# Riri's Dream House

**Computer Graphics (Unity course project) · IBU · Fall semester 2026/2027 · Lecturer: Asst. Amra Abazi**
**Author:** Rejhan Sherifi (solo project) · Student ID: _add here_

| Link | |
|---|---|
| Live WebGL version | https://rejhaann7.github.io/cg-unity-sherifi/ |
| Demo video (2–3 min) | _coming soon_ |
| Release v1.0 (Windows build) | https://github.com/rejhaann7/cg-unity-sherifi/releases/tag/v1.0 |

> **Note for the lecturer:** the project was submitted on 25 Dec 2026 (commit of 14 Dec). After the deadline I added the custom shaders, the Blender model, the skybox, the Animator character, the particles, physics, ray-cast picking, probes and this README. All of those commits have their real dates in the history.

## Description

Riri's Dream House is a luxury pink dream house in Malibu, with the ocean on one side and mountains on the other. It is built entirely from C# editor scripts: one menu command (**Riri → Build Dream House**) generates every room, every piece of furniture, the garden, the pool and the lighting. Inside the house lives **Riri**, a doll character with a skinned body, her own skeleton and an Animator state machine. The player walks Riri through the house, opens the walk-in closet, picks one of six outfits and then plays a fashion-show mini game on three runways: an LA pool show at sunset, a red-carpet show in the lobby and a New York rooftop show at night. The audience votes, and Riri either wins (confetti, falling gift boxes, cheering, a "winner" magazine cover) or loses (sad animation and a "loser" cover). The goal was to put every lecture topic (transformations, modelling, textures, shading, rendering, animation and interaction) into one small game that is fun to explore.

## Screenshots

![Riri walking the LA runway](Docs/screenshots/catwalk.gif)

| | |
|---|---|
| ![Start menu](Docs/screenshots/01_menu.jpg) | ![Pick the show](Docs/screenshots/02_pick_show.jpg) |
| ![Red carpet with the glitter shader](Docs/screenshots/03_red_carpet_glitter.jpg) | ![Riri's wardrobe](Docs/screenshots/04_wardrobe.jpg) |
| ![The closet](Docs/screenshots/05_closet.jpg) | ![Photo pose (key 5)](Docs/screenshots/06_photo_pose.jpg) |
| ![LA Pool Party show at sunset](Docs/screenshots/07_la_runway.jpg) | ![Winning: Riri on the cover](Docs/screenshots/08_win_cover.jpg) |

Presentation slides: [`Docs/Riris_Dream_House_Presentation.pptx`](Docs/Riris_Dream_House_Presentation.pptx) ([PDF](Docs/Riris_Dream_House_Presentation.pdf))

## Controls

| Key / mouse | Action |
|---|---|
| W A S D + mouse | Walk Riri / look around (hold Shift to run) |
| Left click | Ray-cast pick: objects bounce, the name of the hit object is shown |
| 1 2 3 4 5 6 | Dance · Wave · Blow a kiss · Twirl · Photo pose · Sit |
| O | Open the wardrobe (inside the closet) |
| P | Map view (switches the camera to **orthographic** and back to perspective) |
| C | Front camera (full-body view of Riri) |
| V | First-person view |
| M | Back to the start menu |
| E / panel | Use the elevator |
| Menu buttons | Fashion Show, Explore the House, How to Play, Restart, Quit |

## Topic mapping (requirement → where → explanation)

### 3.1 Transformations
| Requirement | Where | Explanation |
|---|---|---|
| [M] Transform hierarchy | `Player` → `Model` → `hips` → `chest` → `shL` → `elL` (in `RiriDoll.cs`); also every room group in the scene | Riri's skeleton is a parent → child → grandchild chain. Rotating the shoulder (local space) also moves the elbow and hand in world space. |
| [M] Move / rotate / scale each frame with `Time.deltaTime` | `Spinner.cs` on `PerfumeRiri_Blender` (closet island) and the clothes carousels | The perfume turns (degrees per second × deltaTime), floats up and down and pulses in size every frame. Also `RiriController.cs` (walking speed × deltaTime). |
| [M] Quaternion rotations | `RiriController.cs` (`Quaternion.Slerp` + `LookRotation` to turn Riri), `AutoDoor.cs`, `GarageDoor.cs`, `FashionGame.cs` (cameras) | See the gimbal-lock note below. |
| [M] Perspective ↔ orthographic switch | `FashionGame.SetMapView()` – key **P** | The player camera becomes orthographic (size 9) and looks straight down like a floor plan; pressing P again restores perspective. |
| [M] Model → View → Projection paragraph | below | |
| [B] Vertex-displacement shader | `Assets/Shaders/RiriPoolWater.shader` (vertex stage) | Two sine waves move the water vertices up and down on the GPU. |

**Model → View → Projection in this scene.** Every mesh (for example the pool water) has its vertices in *object space*. The **Model** matrix (the object's Transform: position, rotation, scale, including all of its parents) moves them to *world space*, so the pool sits at its place in the garden. The **View** matrix is the inverse of the camera's transform: it moves the whole world so that the camera is at the origin looking down its forward axis (*view / camera space*). The **Projection** matrix then turns view space into *clip space*: with the perspective camera far objects get smaller (field of view, near and far clip planes), with the orthographic map camera (key P) sizes stay the same. After the division by w and the viewport transform the vertex lands on a pixel. In my HLSL shaders this chain is the line `TransformObjectToWorld` → `TransformWorldToHClip`.

**Why quaternions avoid gimbal lock.** With Euler angles a rotation is three rotations one after another (x, y, z). When the middle rotation reaches 90°, two of the axes line up and one degree of freedom is lost: this is gimbal lock, and interpolating Euler angles also gives strange paths. A quaternion stores one rotation as an axis and an angle in 4 numbers, so there is no order of axes that can line up. `Quaternion.Slerp` interpolates along the shortest arc between two orientations, so Riri and the cameras always turn smoothly.

### 3.2 Modelling
| Requirement | Where | Explanation |
|---|---|---|
| [M] Custom Blender model (+ .blend) | `Blender/RiriPerfume.blend`, exported to `Assets/BlenderModels/RiriPerfume.fbx` | A "Riri" perfume bottle: bevelled and tapered glass body, gold neck ring, faceted cap and gold ball (≈800 quads, smooth normals on round parts, flat on the facets). Built with Blender's Python API (script `Blender/make_perfume.py`). Placed on the closet island and the bathroom vanity. |
| [M] Procedural mesh (Mesh API) | `DreamHouseSurroundings.cs` (mountain ring with Perlin heights), `RiriDoll.BuildBody()` (skinned body from a signed-distance field with surface nets), `MB` / `Lathe` / `RoundedBoxMesh` helpers in the builder | Vertices, triangles, normals and UVs are filled in code and saved as meshes. |
| [M] Bézier curve (own implementation) | `BezierCurve.cs` (De Casteljau), used by `FashionGame` for the menu camera rail | The start-menu camera glides along a cubic Bézier curve around the house. |

### 3.3 Texture mapping
| Requirement | Where | Explanation |
|---|---|---|
| [M] Blender model UV-unwrapped and textured | `RiriPerfume.fbx` (Smart UV Project, one atlas) | All maps are painted into the same UV layout, no overlapping islands. |
| [M] PBR material with several maps | `Assets/BlenderModels/RiriPerfumeLit.mat` (URP Lit) | Albedo + normal map + metallic/smoothness map (R = metallic, A = smoothness): gold parts are metallic, glass and cap are not. |
| [M] Tiling/offset + animated UV | Floors and tiles (`FloorQuad(..., tile)`), pool caustics tiling 0.25; `WaterFlow.cs` scrolls the ocean UV; the pool shader scrolls two ripple normal maps | |
| [M] Procedural texture | `Textures/MalibuSky.png` (sky gradient + Perlin clouds), `RippleNormal.png`, `GlitterFlakes.png`, `FX_Dot.png`, all generated in C# | |
| [M] Skybox + filtering/mipmap note | `Materials/MalibuSkybox` (Skybox/Panoramic, 2048×1024 equirectangular) | See note below. |
| [B] Render Texture | `FashionGame.cs` (`coverCam.targetTexture = coverRT`) | A second camera renders Riri into a Render Texture that becomes the photo on the magazine cover. |

**Texture filtering and mipmaps.** Floor, wall and fabric textures use **trilinear filtering with mipmaps and anisotropic level 8**, because they are seen at very flat angles (long floors, the runway) where bilinear filtering without mipmaps shimmers and anisotropic filtering keeps them sharp. The procedural normal maps also have mipmaps so the ripples and glitter flakes do not flicker in the distance. The panoramic skybox has **mipmaps off and bilinear filtering**, because the sky is always shown at about the same size, and mipmaps can create a visible seam where the equirectangular image wraps around. Its U coordinate repeats and V is clamped.

### 3.4 Shading
| Requirement | Where | Explanation |
|---|---|---|
| [M] Two custom shaders (HLSL) | `Assets/Shaders/RiriPoolWater.shader` (on `PoolWater`), `Assets/Shaders/RiriGlitter.shader` (on `CatwalkTop` and `RedCarpet`) | Stylized water and a glitter / Fresnel rim fabric shader, both written by hand for URP. |
| [M] Own lighting model | both shaders | **Lambert** diffuse `max(0, N·L)` + **Blinn-Phong** specular `pow(max(0, N·H), shininess)` with `H = normalize(L + V)`, using the main light from `GetMainLight()` plus spherical-harmonics ambient. |
| [M] Normal mapping | water ripples and glitter flakes (tangent space → world space with a TBN matrix), Blender bottle (URP Lit `_BumpMap`) | |
| [M] Transparent / emissive material | pool water (alpha blending, more opaque at grazing angles by Fresnel), particle materials (additive glow), lamps and neon (emissive) | |

### 3.5 Rendering
| Requirement | Where | Explanation |
|---|---|---|
| [M] 3 light types + real-time shadows + bias | Directional `Sun`, point lights in the lamps, spot lights `Spotlights_Lobby`, LA stage, NY stage (`DreamHouseRequirements.cs`) | Shadow bias and normal bias are tuned in `TuneShadows()` to remove shadow acne without Peter-Panning. |
| [M] Mixed lighting / light probes + reflection probe | Sun in **Mixed** mode, `LightProbes_Lobby` (menu **Riri → Bake Light Probes**), `ReflectionProbe_Lobby`, `ReflectionProbe_Pool` | |
| [M] Linear colour space + post-processing | Project Settings → Player → Linear; global Volume with **SMAA** (camera), **Neutral tonemapping**, **bloom**, colour adjustments and vignette | |
| [M] Ray casting | `ClickPicker.cs` | `Physics.Raycast` from the player camera through the mouse (or the screen centre when the cursor is locked); picked objects bounce. |
| [M] Performance | Frustum culling (always on in Unity), a sensible far clip plane, shared materials and generated meshes saved once and reused | |

### 3.6 Animation and simulation
| Requirement | Where | Explanation |
|---|---|---|
| [M] Keyframe animation with easing | `Assets/Animations/Riri_*.anim` (Wave, Kiss, Twirl, PhotoPose, Dance …) | Keyframed rotation curves with eased (ClampedAuto) tangents; they open and can be edited in the Animation window. |
| [M] Skeletal character + Animator + blend | `Player` (11-bone skinned `Body`), `Assets/Animations/Riri.controller` | Locomotion **blend tree** Idle → Walk → Run on the `Speed` parameter, bool states Catwalk / Cheer / Sad / Pose, triggered one-shot moves (keys 1–6). |
| [M] Physics with collision events | `GiftBox.cs` (`OnCollisionEnter`, Rigidbodies falling after a win), `RoomTrigger.cs` (`OnTriggerEnter` on `ClosetTrigger`) | |
| [M] Particle system | `Effects/FX_Sparkles`, `FX_Confetti` (with world collision), `FX_ClosetGlitter` | |

### 3.7 Interaction and application
| Requirement | Where | Explanation |
|---|---|---|
| [M] Input System | `RiriController.cs`, `ClickPicker.cs`, `FashionGame.cs` (`Keyboard.current`, `Mouse.current`) | |
| [M] Start menu, controls panel, restart / quit | `FashionGame` menu: How to Play panel, Restart (`SceneManager.LoadScene`), Quit | |
| [M] Audio (credited) | `FashionGame.cs` | Music and sound effects are synthesized in code with `AudioClip.Create` (no external audio files). |

## How to run

1. Install **Unity 6000.6.7f1** (Universal Render Pipeline 17.6).
2. Unity Hub → **Add → Add project from disk** → this folder.
3. Open `Assets/Scenes/DreamHouse.unity`.
4. Menu **Riri → Build Dream House**. This generates all meshes and materials (`Assets/Models`, `Assets/Materials` are not stored in the repo because they are generated).
5. Optional: **Riri → Bake Light Probes**.
6. Press **Play**. To build: menu **Riri → Build Windows** / **Riri → Build WebGL** (script `Assets/Editor/DreamHouseBuildPlayer.cs`), then **Riri → Zip Windows Build** for the release zip.

Folders:
- `Assets/Editor/` – the `DreamHouseBuilder` partial class that builds the scene (Rooms, Layout, Exterior, Decor, Pool, Shows, Requirements, Surroundings, Shaders, Blender, RiriAnimator)
- `Assets/Scripts/` – runtime scripts (`FashionGame`, `RiriController`, `RiriDoll`, `ClickPicker`, `BezierCurve`, `GiftBox`, `RoomTrigger`, `Spinner`, `WaterFlow`, `AutoDoor`, `GarageDoor`)
- `Assets/Shaders/` – the two custom HLSL shaders
- `Assets/BlenderModels/` and `Blender/` – the Blender model, its maps and the .blend file
- `Docs/` – documentation

**Git LFS:** I tried to track the binaries (.png, .fbx, .blend, .exr, .unity) with Git LFS, but GitHub refused the upload because the account's LFS budget is used up. All files are below GitHub's 100 MB limit (the largest is the scene, about 68 MB), so they are committed normally.

## Team contribution

Solo project: Rejhan Sherifi designed the house, the rooms, the outfits, the game idea and the look of everything, made Riri's faces and the magazine covers, tested every version and directed all changes.

## Credits and licences

- **Code, meshes, textures, sounds:** generated by the project's own scripts; no external asset packs.
- **Riri's face images and magazine covers:** made by Rejhan Sherifi with ChatGPT image generation, then cropped and filtered in code.
- **Unity 6 / URP / Input System:** Unity Technologies (Unity Companion License).
- **Blender 5** (`bpy`), GPL – used to build and export the perfume model.

## AI-tool disclosure

- **Claude (Anthropic)** was used as a coding assistant throughout the project: it wrote most of the C# editor and runtime scripts, the two HLSL shaders and the Blender Python script, following my design decisions and feedback. I tested each version in Unity, asked for changes and studied the code so that I can explain it.
- **ChatGPT** was used to create Riri's face images and the magazine cover artwork.
