# Riri's Dream House 🏡👗

Computer Graphics course project (IBU) by **Rejhan Sherifi**, built in **Unity 6 (URP)**.

A luxury dream house generated entirely from C# editor scripts, with a fashion-show mini game:
a procedural doll (Riri), outfits, three runway shows (LA pool sunset, Red Carpet lobby, NY rooftop at night),
magazine covers, music, elevators, pool, garden and rooftop terrace.

## How to open

1. Install **Unity 6000.x** (project version: see `ProjectSettings/ProjectVersion.txt`) with URP.
2. Open the folder in Unity Hub (**Add → Add project from disk**).
3. Open `Assets/Scenes/DreamHouse.unity`.
4. In the menu bar run **Riri → Build Dream House** (regenerates all meshes and materials, which are not stored in the repo).
5. Press **Play**.

## Controls

| Key | Action |
|---|---|
| W A S D / mouse | Walk Riri |
| O | Open wardrobe (inside the closet) |
| C | Front camera view |
| V | First-person view |
| M | Back to menu |
| E / panel | Use the elevator |
| F1–F4 | Test teleports (closet, runway, lobby lift, closet lift) |

## Project structure

- `Assets/Editor/` – `DreamHouseBuilder` partial class (Rooms, Layout, Exterior, Decor, Pool, Shows) that builds the whole scene
- `Assets/Scripts/` – runtime: `FashionGame`, `RiriController`, `RiriDoll`, `AutoDoor`, `GarageDoor`, `Spinner`, `WaterFlow`
- `Assets/Textures/` – textures, Riri's faces and magazine covers
- `Docs/Riris_Dream_House_Hapat_Unity.pdf` – full step-by-step documentation (Albanian)
