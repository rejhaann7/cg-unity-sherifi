// Riri's Dream House - version 8
// File 3 of 4: the layout from Riri's own floor plans (GROUND FLOOR.pdf and FIRST FLOOR.pdf).
// The plans are drawn with the back of the house at the top; here z = 0 is the front, z = 24 the back.
//
// GROUND FLOOR                                   FIRST FLOOR
//  x 0-9   z 12-24  kitchen                       x 0-9   z 15-24  big bathroom
//  x 0-9   z 0-12   living room                   x 0-9   z 0-15   bedroom
//  x 9-23  z 15-24  dining room                   x 9-23  z 15-24  glam room
//  x 9-23  z 0-15   lobby (two storeys)           x 9-23  z 0-15   lobby, double height
//  x 23-38 z 15-24  closet                        x 23-38 z 15-24  closet
//  x 23-38 z 5.5-15 library                       x 23-38 z 5.5-15 gym
//  x 23-28.5 z 0-5.5 tower with round stairs      x 23-28.5 z 0-5.5 tower
//  x 28.5-33.5 z 0-5.5 WC                         x 28.5-38 z 0-5.5 wardrobe for the gym
//  x 33.5-38 z -13-5.5 hall to the 3 garages
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public static partial class DreamHouseBuilder
{
    // =====================================================================
    // WINDOWS (real openings with glass, so daylight comes in)
    // =====================================================================
    static void DefineWindows()
    {
        wins.Clear(); skWalls.Clear();
        float g = 0.9f, gh = 2.2f, u = FloorY + 0.9f, uh = 2.0f, W = 1.3f;
        // front (z = 0)
        AddWin(true, 0, 4.5f, g, W, gh, -1);                     // (upstairs at x 4.5 there is now a door to the loggia balcony)
        foreach (float x in new[] { 11.5f, 20.5f }) { AddWin(true, LobbyZ0, x, g, W, gh, -1); AddWin(true, LobbyZ0, x, u, W, uh, -1); }
        // side walls of the lobby part that comes forward
        // (version 8 round 5: no windows on the right side of the lobby any more, the round tower stands there now)
        AddWin(false, 9, LobbyZ0 / 2f, u, W, uh, -1);
        // (over the front door there is now a French door to the balcony; the round tower has its own tall window)
        AddWin(true, 0, 31f, 1.5f, 0.9f, 1.2f, -1);                   // small WC window
        AddWin(true, 0, 31f, u, W, uh, -1); AddWin(true, 0, 35.5f, u, W, uh, -1);
        // left (x = 0)
        AddWin(false, 0, 2.8f, g, W, gh, -1);
        AddWin(false, 0, 15f, 1.1f, W, 1.8f, -1); AddWin(false, 0, 21f, 1.1f, W, 1.8f, -1);
        AddWin(false, 0, 2.5f, u, W, uh, -1); AddWin(false, 0, 12.5f, u, W, uh, -1);
        AddWin(false, 0, 18f, u, W, uh, -1); AddWin(false, 0, 21.5f, u, W, uh, -1);
        // back (z = 24)
        AddWin(true, 24, 4.5f, u, W, uh, 1);
        AddWin(true, 24, 13.75f, u, W, uh, 1); AddWin(true, 24, 18.25f, u, W, uh, 1);   // glam room (v8 round 6)
        AddWin(true, 24, 11.5f, g, W, gh, 1); AddWin(true, 24, 20.5f, g, W, gh, 1);
        foreach (float x in new[] { 26f, 30.5f, 35f }) { AddWin(true, 24, x, g, W, gh, 1); AddWin(true, 24, x, u, W, uh, 1); }
        // right (x = 38)
        AddWin(false, 38, 2.75f, g, W, gh, 1); AddWin(false, 38, 2.75f, u, W, uh, 1);
        foreach (float z in new[] { 8f, 12.5f, 19.5f }) { AddWin(false, 38, z, g, W, gh, 1); AddWin(false, 38, z, u, W, uh, 1); }
        // hall to the garages: four tall round-top windows on each side, like in the Barbie picture
        foreach (float z in new[] { -2.2f, -5.4f, -8.6f, -11.8f }) { AddWin(false, 33.5f, z, 0.7f, W, 2.0f, -1); AddWin(false, 38, z, 0.7f, W, 2.0f, 1); }
    }

    // =====================================================================
    // FLOORS
    // =====================================================================
    static void BuildFloors()
    {
        var g = Group("Floors");
        Box("Floor_House", g, 0, -0.1f, 0, 38, 0, 24, "Floor");
        // the ground has a hole where the pool is (version 8, round 4: the pool has real depth)
        foreach (var r in new[] { new Vector4(-20, -40, 64, HoleZ1), new Vector4(-20, HoleZ2, 64, 52), new Vector4(-20, HoleZ1, HoleX1, HoleZ2), new Vector4(HoleX2, HoleZ1, 64, HoleZ2) })
        {
            Box("Ground", g, r.x, -0.2f, r.y, r.z, -0.1f, r.w, "Grass");
            FloorQuad("GrassSurface", g, r.x, r.y, r.z, r.w, -0.099f, "GrassTex", 3f);
        }
        float y = 0.002f;
        FloorQuad("Living", g, 0, 0, 9, 12, y, "MarbleTex", 1.2f);
        FloorQuad("Kitchen", g, 0, 12, 9, 24, y, "MarbleTex", 0.8f);
        Box("Floor_LobbyFront", g, 9, -0.1f, LobbyZ0, 23, 0, 0, "Floor");
        FloorQuad("Lobby", g, 9, LobbyZ0, 23, 15, y, "MarbleTex", 1.5f);
        FloorQuad("Dining", g, 9, 15, 23, 24, y, "MarbleTex", 1.2f);
        FloorQuad("Library", g, 23, 5.5f, 38, 15, y, "CarpetTex", 2f);
        Box("Floor_TowerFront", g, 23, -0.1f, TowerC.z - 2.75f, 28.5f, 0, 0, "Floor");
        FloorQuad("Tower", g, 23, TowerC.z - 2.75f, 28.5f, TowerC.z + 2.75f, y, "MarbleTex", 1f);
        FloorQuad("LibraryAlcove", g, 23, TowerC.z + 2.75f, 28.5f, 5.5f, y, "CarpetTex", 2f);
        FloorQuad("WC", g, 28.5f, 0, 33.5f, 5.5f, y, "PinkMarbleTex", 0.6f);
        FloorQuad("HallCell", g, 33.5f, 0, 38, 5.5f, y, "MarbleTex", 1f);
        FloorQuad("Closet", g, 23, 15, 38, 24, y, "CarpetTex", 2f);
        // second floor slab (no slab over the lobby and inside the tower)
        float t = FloorY;
        Box("Slab_Left", upper, 0, t - 0.25f, 0, 9, t, 24, "Floor");
        Box("Slab_BackCentre", upper, 9, t - 0.25f, 15, 23, t, 24, "Floor");
        // opening for the white spiral stair in the closet (x 33.6-37.4, z 18.4-22.2), with a landing where the stair arrives
        Box("Slab_Right_Front", upper, 23, t - 0.25f, 5.5f, 38, t, 18.4f, "Floor");
        Box("Slab_Right_BackL", upper, 23, t - 0.25f, 18.4f, 33.6f, t, 24, "Floor");
        Box("Slab_Right_BackR", upper, 37.4f, t - 0.25f, 18.4f, 38, t, 24, "Floor");
        Box("Slab_Right_BackM", upper, 33.6f, t - 0.25f, 22.2f, 37.4f, t, 24, "Floor");
        Box("Slab_StairLanding", upper, 35.5f, t - 0.25f, 18.4f, 37.4f, t, 20.3f, "Floor");
        Box("Slab_Wardrobe", upper, 28.5f, t - 0.25f, 0, 38, t, 5.5f, "Floor");
        Box("Slab_GymAlcove", upper, 23, t - 0.25f, TowerC.z + 2.75f, 28.5f, t, 5.5f, "Floor");
        y = t + 0.002f;
        FloorQuad("Bedroom", upper, 0, 0, 9, 15, y, "CarpetTex", 2f);
        FloorQuad("BigBath", upper, 0, 15, 9, 24, y, "PinkMarbleTex", 0.8f);
        FloorQuad("Glam", upper, 9, 15, 23, 24, y, "PinkMarbleTex", 1f);
        FloorQuad("Closet2", upper, 23, 15, 38, 18.4f, y, "CarpetTex", 2f);
        FloorQuad("Closet2", upper, 23, 18.4f, 33.6f, 24, y, "CarpetTex", 2f);
        FloorQuad("Closet2", upper, 37.4f, 18.4f, 38, 24, y, "CarpetTex", 2f);
        FloorQuad("Closet2", upper, 33.6f, 22.2f, 37.4f, 24, y, "CarpetTex", 2f);
        FloorQuad("Closet2", upper, 35.5f, 18.4f, 37.4f, 20.3f, y, "CarpetTex", 2f);
        FloorQuad("Gym", upper, 23, 5.5f, 38, 15, y, "MarbleTex", 1f);
        FloorQuad("GymAlcove", upper, 23, TowerC.z + 2.75f, 28.5f, 5.5f, y, "MarbleTex", 1f);
        FloorQuad("Wardrobe", upper, 28.5f, 0, 38, 5.5f, y, "CarpetTex", 2f);
    }

    // =====================================================================
    // WALLS (doors where Riri drew them)
    // =====================================================================
    static void BuildWalls()
    {
        var g = Group("Walls");
        arch = false;
        // ----- exterior -----
        // the lobby front is at z = LobbyZ0 (4 m in front of the rest of the house), with two side walls
        doorH = 3.2f; WallY(g, "Ext_Front_Lobby", 9, LobbyZ0, 23, LobbyZ0, Ext, 0, FloorY, LobbyCX - 1.3f, LobbyCX + 1.3f);
        Wall(g, "Ext_LobbySide_L", 9, LobbyZ0, 9, 0, Ext, LobbyH);
        // upstairs: a round-top French door from the lobby balcony out to the balcony over the entrance
        arch = true; doorH = 2.6f;
        WallY(g, "Ext_Front_Lobby_Upper", 9, LobbyZ0, 23, LobbyZ0, Ext, FloorY, LobbyH, LobbyCX - 1f, LobbyCX + 1f);
        // and a French door from the bedroom out to the balcony on top of the loggia
        WallY(g, "Ext_Front_Left_Upper", 0, 0, 9, 0, Ext, FloorY, LobbyH, 3.5f, 5.5f);
        arch = false;
        ArchGlass(g, new Vector3(LobbyCX, FloorY + 2.6f, LobbyZ0), Vector3.back, 1f);
        ArchGlass(g, new Vector3(4.5f, FloorY + 2.6f, 0), Vector3.back, 1f);
        doorH = 2.4f; WallY(g, "Ext_Front_Left", 0, 0, 9, 0, Ext, 0, FloorY);
        WallY(g, "Ext_Front_WC", 28.5f, 0, 33.5f, 0, Ext, 0, FloorY);
        WallY(g, "Ext_Front_Wardrobe", 28.5f, 0, 38, 0, Ext, FloorY, LobbyH);
        doorH = 2.6f; Wall(g, "Ext_Left", 0, 0, 0, 24, Ext, LobbyH, 5f, 8f);       // French doors to the side patio
        Wall(g, "Ext_Back", 0, 24, 38, 24, Ext, LobbyH, 15f, 17f);                 // French doors to the pool
        doorH = 2.4f; Wall(g, "Ext_Right", 38, 0, 38, 24, Ext, LobbyH);
        // ----- ROUND tower (higher than the house). The straight walls stay on the sides that touch rooms,
        //       and the round wall goes all the way around; doors and the tall window are cut out of it.
        // version 8 round 5: the tower stands 4 m further forward (like the round tower of the Barbie house),
        // its square base is now x 23-28.5, z -4..1.5. Behind it the library and the gym get a little alcove.
        float tz1 = TowerC.z - 2.75f, tz2 = TowerC.z + 2.75f;
        arch = true; WallY(g, "Tower_LobbySide_Ground", 23, tz1, 23, tz2, Ext, 0, FloorY, TowerC.z - 1f, TowerC.z + 1f);
        arch = false; WallY(g, "Tower_LobbySide_Upper", 23, tz1, 23, tz2, Ext, FloorY, LobbyH, TowerC.z - 1f, TowerC.z + 1f);
        Wall(g, "Tower_WCSide", 28.5f, 0, 28.5f, tz2, Ext, LobbyH);   // only behind the tower, so the round tower stands free at the front
        Wall(g, "Tower_BackSide", 23, tz2, 28.5f, tz2, Ext, LobbyH);
        // v8 round 6: inside, the library and the gym keep their straight wall at z = 5.5 like before (no alcove)
        WallY(g, "Int_Library_TowerSide", 23, 5.5f, 28.5f, 5.5f, Int, 0, FloorY);
        WallY(upper, "Int_Gym_TowerSide", 23, 5.5f, 28.5f, 5.5f, Int, FloorY, LobbyH);
        WallY(g, "Int_Lobby_LibraryAlcove", 23, tz2, 23, 5.5f, Int, 0, FloorY);
        WallY(upper, "Int_Lobby_GymAlcove", 23, tz2, 23, 5.5f, Int, FloorY, LobbyH);
        WallY(g, "Int_WC_LibraryAlcove", 28.5f, tz2, 28.5f, 5.5f, Int, 0, FloorY);
        WallY(upper, "Int_Wardrobe_GymAlcove", 28.5f, tz2, 28.5f, 5.5f, Int, FloorY, LobbyH);
        RoundWall(g, "Tower_Round", TowerC, TowerRIn, TowerROut, 0, TowerH, new List<Vector4> {
            new Vector4(156f, 204f, -0.01f, 3.45f),                 // door from the lobby, ground floor
            new Vector4(156f, 204f, FloorY - 0.01f, FloorY + 2.45f), // door from the lobby balcony
            new Vector4(260f, 280f, 1.0f, 11.0f) },                  // tall window at the front
            "PinkWall", true);
        // ----- ground floor, inside: round arches between the main rooms -----
        arch = true; doorH = 2.4f;
        WallY(g, "Int_Living_Lobby", 9, 0, 9, 12, Int, 0, FloorY, 4.4f, 7.2f);
        WallY(g, "Int_Kitchen_Lobby", 9, 12, 9, 15, Int, 0, FloorY, 12.4f, 14.4f);
        WallY(g, "Int_Kitchen_Dining", 9, 15, 9, 24, Int, 0, FloorY, 18.6f, 20.6f);
        WallY(g, "Int_Lobby_Library", 23, 5.5f, 23, 15, Int, 0, FloorY, 8.8f, 11.6f);
        doorH = 2.5f; WallY(g, "Int_Lobby_Dining", 9, 15, 23, 15, Int, 0, FloorY, LobbyCX - 1.2f, LobbyCX + 1.2f);
        arch = false; doorH = 2.4f;
        WallY(g, "Int_Living_Kitchen", 0, 12, 9, 12, Int, 0, FloorY);
        WallY(g, "Int_Dining_Closet", 23, 15, 23, 24, Int, 0, FloorY);
        WallY(g, "Int_WC_Library", 28.5f, 5.5f, 33.5f, 5.5f, Int, 0, FloorY, 30.5f, 32.1f);
        WallY(g, "Int_Hall_Library", 33.5f, 5.5f, 38, 5.5f, Int, 0, FloorY, 34.8f, 36.6f);
        WallY(g, "Int_WC_Hall", 33.5f, 0, 33.5f, 5.5f, Int, 0, FloorY);
        WallY(g, "Int_Library_Closet", 23, 15, 38, 15, Int, 0, FloorY);   // no door: the closet downstairs is reached by the spiral
        // ----- first floor, inside -----
        WallY(upper, "Int_Bedroom_Lobby", 9, 0, 9, 15, Int, FloorY, LobbyH, 4f, 6f);
        WallY(upper, "Int_Bath_Glam", 9, 15, 9, 24, Int, FloorY, LobbyH, 18.1f, 20.1f);
        WallY(upper, "Int_Bedroom_Bath", 0, 15, 9, 15, Int, FloorY, LobbyH, 3.3f, 5.3f);
        arch = true; WallY(g, "Int_Lobby_Glam", 9, 15, 23, 15, Int, FloorY, LobbyH, LobbyCX - 1.2f, LobbyCX + 1.2f); arch = false;
        WallY(g, "Int_Lobby_Gym", 23, 5.5f, 23, 15, Int, FloorY, LobbyH, 8.9f, 10.9f);
        WallY(upper, "Int_Glam_Closet", 23, 15, 23, 24, Int, FloorY, LobbyH, 19f, 21f);
        WallY(upper, "Int_Gym_Closet", 23, 15, 38, 15, Int, FloorY, LobbyH);
        WallY(upper, "Int_Wardrobe_Gym", 28.5f, 5.5f, 38, 5.5f, Int, FloorY, LobbyH, 32.5f, 34.5f);
        doorH = 2.4f;

        var t = Group("Mouldings", g);
        float c = FloorY - 0.25f;
        Skirting(t, 0, 0, 9, 12, 0, c); Skirting(t, 0, 12, 9, 24, 0, c); Skirting(t, 9, LobbyZ0, 23, 15, 0, LobbyH);
        Skirting(t, 9, 15, 23, 24, 0, c); Skirting(t, 23, 5.5f, 38, 15, 0, c); Skirting(t, 23, 15, 38, 24, 0, c);
        Skirting(t, 28.5f, 0, 33.5f, 5.5f, 0, c); Skirting(t, 33.5f, 0, 38, 5.5f, 0, c, true);   // open to the hall: no white step across
        Skirting(t, 0, 0, 9, 15, FloorY, LobbyH); Skirting(t, 0, 15, 9, 24, FloorY, LobbyH); Skirting(t, 9, 15, 23, 24, FloorY, LobbyH);
        Skirting(t, 23, 15, 38, 24, FloorY, LobbyH); Skirting(t, 23, 5.5f, 38, 15, FloorY, LobbyH); Skirting(t, 28.5f, 0, 38, 5.5f, FloorY, LobbyH);
    }

    // =====================================================================
    // LOBBY: two curved stairs that meet in the MIDDLE at the top, on a landing parallel to the balcony
    // =====================================================================
    static void BuildLobby()
    {
        var g = Group("Lobby");
        float z0 = LobbyZ0;
        NoCol(Box("RedCarpet", g, LobbyCX - 0.8f, 0, z0 + 0.3f, LobbyCX + 0.8f, 0.014f, 14.8f, "Carpet"));
        NoCol(Box("CarpetEdge_L", g, LobbyCX - 0.85f, 0, z0 + 0.3f, LobbyCX - 0.8f, 0.016f, 14.8f, "Gold"));
        NoCol(Box("CarpetEdge_R", g, LobbyCX + 0.8f, 0, z0 + 0.3f, LobbyCX + 0.85f, 0.016f, 14.8f, "Gold"));

        // circle centre (16, 8.3). Left arm: bottom at 225 deg (front-left), top at 105 deg.
        // Right arm: bottom at -45 deg (front-right), top at 75 deg. At the top both arms point towards the middle.
        Vector3 c = new Vector3(LobbyCX, 0, 8.3f);
        CurvedStair(g, "Staircase_Left", c, 3.6f, 5.0f, 225f, 105f, 24);
        CurvedStair(g, "Staircase_Right", c, 3.6f, 5.0f, -45f, 75f, 24);

        var bal = Group("Balcony", g);
        float y = FloorY, t = 0.3f;
        // landing in the middle where the two stairs meet, joined to the back balcony
        Box("Landing", bal, LobbyCX - 1.1f, y - t, 11.7f, LobbyCX + 1.1f, y, 13.25f, "White");
        Box("Balcony_Back", bal, 9, y - t, 13.2f, 23, y, 15, "White");
        // version 8: wider balconies (2.4 m at the front, 2.2 m on the sides)
        float bf = z0 + 2.4f, bl = 11.2f, br = 20.8f;
        Box("Balcony_Front", bal, 9, y - t, z0, 23, y, bf, "White");
        Box("Balcony_Left", bal, 9, y - t, bf, bl, y, 13.2f, "White");
        Box("Balcony_Right", bal, br, y - t, bf, 23, y, 13.2f, "White");
        FloorQuad("Balcony_Marble", bal, 9, 13.2f, 23, 15, y + 0.002f, "MarbleTex", 1.5f);
        FloorQuad("Balcony_Marble", bal, 9, z0, 23, bf, y + 0.002f, "MarbleTex", 1.5f);
        FloorQuad("Balcony_Marble", bal, 9, bf, bl, 13.2f, y + 0.002f, "MarbleTex", 1.5f);
        FloorQuad("Balcony_Marble", bal, br, bf, 23, 13.2f, y + 0.002f, "MarbleTex", 1.5f);
        FloorQuad("Landing_Marble", bal, LobbyCX - 1.1f, 11.7f, LobbyCX + 1.1f, 13.2f, y + 0.002f, "MarbleTex", 1.5f);
        NoCol(Box("LandingCarpet", bal, LobbyCX - 0.8f, y, 11.75f, LobbyCX + 0.8f, y + 0.012f, 14.8f, "Carpet"));
        NoCol(Box("BalconyCarpet", bal, LobbyCX - 0.8f, y, z0 + 0.25f, LobbyCX + 0.8f, y + 0.012f, bf - 0.15f, "Carpet"));
        BalustradeX(bal, LobbyCX - 0.95f, LobbyCX + 0.95f, 11.75f, y);
        BalustradeX(bal, bl, LobbyCX - 1.1f, 13.2f, y);
        BalustradeX(bal, LobbyCX + 1.1f, br, 13.2f, y);
        BalustradeX(bal, bl, br, bf, y);
        BalustradeZ(bal, bf, 13.2f, bl, y);
        BalustradeZ(bal, bf, 13.2f, br, y);

        // pink stripes; holes = doors and windows (u1, u2, y1, y2)
        var st = Group("WallStripes", g);
        Stripes(st, false, 9.115f, 0.05f, 14.8f, new[] { 4.25f, 7.35f, 0f, 3.95f, 12.25f, 14.55f, 0f, 3.55f, 3.85f, 6.15f, 4.4f, 7.1f });
        float wz = z0 / 2f;
        Stripes(st, false, 9.19f, z0 + 0.3f, -0.05f, new[] { wz - 0.8f, wz + 0.8f, 5.25f, 8.25f });
        Stripes(st, false, 22.81f, z0 + 0.3f, 5.5f, new[] { TowerC.z - 1.15f, TowerC.z + 1.15f, 0f, 3.55f, TowerC.z - 1.15f, TowerC.z + 1.15f, 4.4f, 7.1f });
        Stripes(st, false, 22.885f, 5.7f, 14.8f, new[] { 8.65f, 11.75f, 0f, 3.95f, 8.75f, 11.05f, 4.4f, 7.1f });
        Stripes(st, true, z0 + 0.19f, 9.3f, 22.7f, new[] { 14.5f, 17.5f, 0f, 3.45f, 10.7f, 12.3f, 0.75f, 3.95f, 19.7f, 21.3f, 0.75f, 3.95f,
                                                        10.7f, 12.3f, 5.25f, 8.25f, 19.7f, 21.3f, 5.25f, 8.25f, 14.8f, 17.2f, 4.5f, 8.3f });
        Stripes(st, true, 14.885f, 9.2f, 22.8f, new[] { 14.65f, 17.35f, 0f, 3.9f, 14.65f, 17.35f, 4.4f, 8.3f });
        foreach (var px in new[] { 9.12f, 22.4f })
            foreach (var pz in new[] { z0 + 0.18f, 14.5f })
                RBox("Pilaster", g, px, 0, pz, px + 0.45f, LobbyH, pz + 0.4f, 0.05f, "Trim");

        var cu = Group("BalconyCurtains", g);
        NoCol(RBox("Curtain_L", cu, LobbyCX - 2.1f, y + 0.05f, 14.62f, LobbyCX - 1.35f, 8.55f, 14.82f, 0.08f, "HotPink"));
        NoCol(RBox("Curtain_R", cu, LobbyCX + 1.35f, y + 0.05f, 14.62f, LobbyCX + 2.1f, 8.55f, 14.82f, 0.08f, "HotPink"));
        NoCol(RBox("Valance", cu, LobbyCX - 2.2f, 8.3f, 14.58f, LobbyCX + 2.2f, 8.8f, 14.84f, 0.1f, "HotPink"));
        NoCol(Box("CurtainRod", cu, LobbyCX - 2.3f, 8.8f, 14.7f, LobbyCX + 2.3f, 8.86f, 14.76f, "Gold"));

        Frame(g, new Vector3(9.13f, 6.6f, 9.5f), Vector3.right, 1.3f, 1.6f);
        Frame(g, new Vector3(9.13f, 6.6f, 12.2f), Vector3.right, 1.3f, 1.6f);
        Frame(g, new Vector3(22.87f, 6.6f, 6.4f), Vector3.left, 1.3f, 1.6f);
        Frame(g, new Vector3(22.87f, 6.6f, 12.6f), Vector3.left, 1.3f, 1.6f);
        Frame(g, new Vector3(11.5f, 1.8f, 14.88f), Vector3.back, 1.1f, 1.3f);
        Frame(g, new Vector3(20.5f, 1.8f, 14.88f), Vector3.back, 1.1f, 1.3f);

        Chandelier(g, new Vector3(LobbyCX, LobbyH, 7.4f), 1.6f, 3.2f);
        Sofa(g, new Vector3(9.65f, 0, 9.6f), 90f, 1.8f, "HotPink", "SoftPink");
        Sofa(g, new Vector3(22.35f, 0, 6.2f), -90f, 1.8f, "HotPink", "SoftPink");
        Plant(g, new Vector3(9.7f, 0, z0 + 0.8f), 1.2f); Plant(g, new Vector3(22.3f, 0, z0 + 0.8f), 1.2f);
        Chandelier(g, new Vector3(LobbyCX, LobbyH, z0 + 2.6f), 1.2f, 2.4f);
        RoomLight(g, new Vector3(LobbyCX, 3f, 3f), 12f, 4f);
        RoomLight(g, new Vector3(LobbyCX, 3f, z0 + 1.5f), 10f, 3f);
    }

    // =====================================================================
    // GROUND FLOOR ROOMS
    // =====================================================================
    static void BuildLivingRoom()
    {
        var lr = Group("LivingRoom");
        float h = FloorY - 0.25f;
        CornerWall(lr, new Vector3(0, 0, 1.6f), new Vector3(1.6f, 0, 0), h);
        CornerWall(lr, new Vector3(0, 0, 10.4f), new Vector3(1.6f, 0, 12f), h);
        // white L-shaped sofa (v8 round 8: one clean sectional, see LivingSectional)
        LivingSectional(lr);
        var disc = new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) };
        Lathe("CoffeeTableTop", lr, "UnitDisc", disc, new Vector3(5.2f, 0.4f, 8.6f), new Vector3(0.8f, 0.05f, 0.8f), "Dark");
        for (int i = 0; i < 3; i++)
        {
            float a = i * 120f * Mathf.Deg2Rad;
            Vector3 top = new Vector3(5.2f + Mathf.Cos(a) * 0.5f, 0.4f, 8.6f + Mathf.Sin(a) * 0.5f);
            NoCol(Beam(lr, "TableLeg", top, top + new Vector3(Mathf.Cos(a) * 0.15f, -0.4f, Mathf.Sin(a) * 0.15f), 0.04f, "Gold"));
        }
        float[] rr = { 1.6f, 1.25f, 0.9f, 0.5f };
        for (int i = 0; i < rr.Length; i++)
            Lathe("Rug", lr, "UnitDisc", disc, new Vector3(3.2f, 0.004f + i * 0.002f, 3.4f), new Vector3(rr[i], 0.004f, rr[i]), i % 2 == 0 ? "SoftPink" : "Trim", false, 40);
        Armchair(lr, new Vector3(2.3f, 0, 2.6f), 45f, "HotPink");
        Armchair(lr, new Vector3(4.1f, 0, 4.3f), -135f, "HotPink");
        Lathe("SideTable", lr, "UnitDisc", disc, new Vector3(3.2f, 0.5f, 3.45f), new Vector3(0.3f, 0.04f, 0.3f), "Gold");
        NoCol(Cyl("SideTableLeg", lr, 3.2f, 0, 3.45f, 0.06f, 0.5f, "Gold"));
        Bookcase(lr, new Vector3(1.14f, 0, 10.86f), new Vector3(1, 0, -1));
        Plant(lr, new Vector3(1.3f, 0, 1.3f), 1.3f);
        Table(lr, 6.3f, 0.2f, 8.5f, 0.65f, 0.85f, "White", "Gold");
        for (int i = -1; i <= 1; i++)
        {
            NoCol(Cyl("Candlestick", lr, 7.4f + i * 0.25f, 0.85f, 0.42f, 0.05f, 0.3f - Mathf.Abs(i) * 0.08f, "Gold"));
            NoCol(Prim(PrimitiveType.Sphere, "Flame", lr, new Vector3(7.4f + i * 0.25f, 1.2f - Mathf.Abs(i) * 0.08f, 0.42f), new Vector3(0.03f, 0.06f, 0.03f), "Flame"));
        }
        Frame(lr, new Vector3(7.4f, 2.3f, 0.19f), Vector3.forward, 1.3f, 1.0f);
        Frame(lr, new Vector3(0.19f, 2.2f, 9.3f), Vector3.right, 1.0f, 1.2f);
        Chandelier(lr, new Vector3(4.5f, FloorY - 0.25f, 6.5f), 0.75f, 1.1f);
        RoomLight(lr, new Vector3(4.5f, 3.7f, 6f), 12f, 4f);
    }

    static void Bookcase(Transform p, Vector3 pos, Vector3 facing)
    {
        var bc = new GameObject("Bookcase").transform;
        bc.SetParent(p, false); bc.localPosition = pos; bc.localRotation = Quaternion.LookRotation(facing);
        RBox("Case", bc, -0.75f, 0, -0.38f, 0.75f, 2.4f, 0f, 0.03f, "White");
        Books(bc, -0.68f, 0.68f, -0.36f, 0.02f, 4, 0.25f, 0.52f);
    }

    // rows of books on shelves (local coordinates of p)
    static void Books(Transform p, float x1, float x2, float z1, float z2, int shelves, float y0, float step)
    {
        string[] book = { "HotPink", "Lilac", "Cloth2", "SoftPink", "Gold", "Cloth4", "Cream" };
        for (int s = 0; s < shelves; s++)
        {
            float y = y0 + s * step;
            NoCol(Box("Shelf", p, x1, y, z1, x2, y + 0.03f, z2, "Trim"));
            float x = x1 + 0.04f; int bi = s * 3;
            while (x < x2 - 0.12f)
            {
                float bw = 0.06f + (bi % 3) * 0.02f, bh = Mathf.Min(step - 0.08f, 0.28f + (bi % 4) * 0.04f);
                NoCol(Box("Book", p, x, y + 0.03f, z1 + 0.06f, x + bw, y + 0.03f + bh, z2 - 0.02f, book[bi % book.Length]));
                x += bw + 0.01f; bi++;
            }
        }
    }

    // tall bookcases against a wall along x (library)
    static void BookWall(Transform p, float x1, float x2, float zWall, float dirZ)
    {
        float d = 0.45f, H = 3.4f;
        float za = Mathf.Min(zWall, zWall + dirZ * d), zc = Mathf.Max(zWall, zWall + dirZ * d);
        RBox("BookWallBack", p, x1, 0, Mathf.Min(zWall, zWall + dirZ * 0.04f), x2, H, Mathf.Max(zWall, zWall + dirZ * 0.04f), 0.01f, "Cream", false);
        RBox("BookWallPlinth", p, x1, 0, za, x2, 0.12f, zc, 0.02f, "White", false);
        Blocker(p, x1, 0, za, x2, H, zc);
        var books = new GameObject("Books").transform;
        books.SetParent(p, false);
        books.localPosition = new Vector3(0, 0, zWall + dirZ * d);
        books.localRotation = Quaternion.LookRotation(new Vector3(0, 0, dirZ));
        // local: x along the wall (mirrored when dirZ < 0), z from -d (wall) to 0 (front)
        float lx1 = dirZ > 0 ? x1 : -x2, lx2 = dirZ > 0 ? x2 : -x1;
        Books(books, lx1 + 0.05f, lx2 - 0.05f, -d + 0.03f, -0.02f, 6, 0.3f, 0.5f);
        int units = Mathf.Max(1, Mathf.RoundToInt((x2 - x1) / 1.0f));
        for (int u = 0; u <= units; u++)
        {
            float x = lx1 + (lx2 - lx1) * u / units;
            NoCol(Box("Divider", books, x - 0.03f, 0, -d, x + 0.03f, H, 0.01f, "White"));
        }
        NoCol(Box("Cornice", books, lx1, H - 0.12f, -d, lx2, H, 0.03f, "Gold"));
    }

    static void BuildDining()
    {
        var d = Group("DiningRoom");
        Table(d, 12.5f, 18.7f, 19.5f, 20.3f, 0.78f, "White", "Gold");
        NoCol(Box("TableRunner", d, 12.8f, 0.781f, 19.3f, 19.2f, 0.786f, 19.7f, "HotPink"));
        for (int i = 0; i < 6; i++)
        {
            float x = 13.2f + i * 1.12f;
            Chair(d, new Vector3(x, 0, 18.05f), 0f, "HotPink");
            Chair(d, new Vector3(x, 0, 20.95f), 180f, "HotPink");
        }
        Chair(d, new Vector3(11.85f, 0, 19.5f), 90f, "Gold");
        Chair(d, new Vector3(20.15f, 0, 19.5f), -90f, "Gold");
        foreach (var cx in new[] { 14.3f, 17.7f })
            for (int i = -1; i <= 1; i++)
            {
                NoCol(Cyl("Candlestick", d, cx + i * 0.2f, 0.78f, 19.5f, 0.05f, 0.3f, "Gold"));
                NoCol(Prim(PrimitiveType.Sphere, "Flame", d, new Vector3(cx + i * 0.2f, 1.13f, 19.5f), new Vector3(0.03f, 0.06f, 0.03f), "Flame"));
            }
        RBox("Sideboard", d, 22.28f, 0, 16.5f, 22.9f, 0.9f, 22.5f, 0.04f, "SoftPink");
        OvalMirror(d, new Vector3(22.88f, 2.2f, 19.5f), Vector3.left, 1.3f, 1.6f);
        Plant(d, new Vector3(22.2f, 0, 23.2f));
        Chandelier(d, new Vector3(LobbyCX, FloorY - 0.25f, 19.5f), 0.85f, 1.3f);
        RoomLight(d, new Vector3(LobbyCX, 3.7f, 19.5f), 11f, 3f);
    }

    static void BuildLibraryWcHall()
    {
        // ----- library (version 8: cosy, with a fireplace, sofas, window seats and books on every wall) -----
        var lib = Group("Library");
        BookWall(lib, 23.25f, 37.75f, 14.9f, -1f);
        BookWall(lib, 23.25f, 28.4f, 5.68f, 1f);
        BookWall(lib, 28.7f, 30.3f, 5.61f, 1f); BookWall(lib, 32.3f, 34.6f, 5.61f, 1f); BookWall(lib, 36.8f, 37.75f, 5.61f, 1f);
        // books on the wall to the lobby too (a turned group: local x runs along z, local -z points to +x)
        var lw = Local(lib, "BooksLobbyWall", new Vector3(23f, 0, 0), -90f);
        BookWall(lw, 5.75f, 8.6f, -0.11f, -1f); BookWall(lw, 11.8f, 14.45f, -0.11f, -1f);
        Fireplace(lib, 37.83f, 10.25f);
        // window seats with pink cushions under the two windows
        foreach (var wzc in new[] { 8f, 12.5f })
        {
            RBox("WindowSeat", lib, 37.25f, 0, wzc - 0.75f, 37.83f, 0.45f, wzc + 0.75f, 0.04f, "White");
            RBox("SeatCushion", lib, 37.28f, 0.45f, wzc - 0.72f, 37.8f, 0.58f, wzc + 0.72f, 0.05f, "SoftPink", false);
            RBox("Pillow", lib, 37.55f, 0.55f, wzc - 0.65f, 37.78f, 0.9f, wzc - 0.25f, 0.08f, "HotPink", false);
            RBox("Pillow", lib, 37.55f, 0.55f, wzc + 0.25f, 37.78f, 0.9f, wzc + 0.65f, 0.08f, "Lilac", false);
        }
        // sitting area around the fire: big pink sofa, two armchairs, round coffee table, fluffy rug
        var disc = new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) };
        Lathe("Rug", lib, "UnitDisc", disc, new Vector3(35.0f, 0.004f, 10.25f), new Vector3(2.3f, 0.005f, 2.3f), "Lilac", false, 40);
        Sofa(lib, new Vector3(33.4f, 0, 10.25f), 90f, 2.9f, "HotPink", "SoftPink");
        RBox("Blanket", lib, 33.0f, 0.6f, 9.0f, 33.6f, 0.66f, 9.9f, 0.03f, "Cream", false);
        Armchair(lib, new Vector3(36.2f, 0, 7.75f), -17f, "SoftPink");
        Armchair(lib, new Vector3(36.2f, 0, 12.75f), -163f, "SoftPink");
        Lathe("CoffeeTable", lib, "UnitDisc", disc, new Vector3(35.0f, 0.42f, 10.25f), new Vector3(0.55f, 0.05f, 0.55f), "White");
        NoCol(Cyl("CoffeeTableLeg", lib, 35.0f, 0, 10.25f, 0.14f, 0.42f, "Gold"));
        NoCol(Cyl("Teacup", lib, 34.85f, 0.47f, 10.1f, 0.1f, 0.07f, "SoftPink"));
        NoCol(RBox("BookStack", lib, 35.0f, 0.47f, 10.3f, 35.25f, 0.55f, 10.48f, 0.01f, "HotPink", false));
        FloorLamp(lib, new Vector3(33.4f, 0, 8.2f));
        // reading corner by the books: white sofa, poufs and a lamp
        Sofa(lib, new Vector3(26.2f, 0, 13.55f), 180f, 2.6f, "White", "SoftPink");
        Lathe("Rug", lib, "UnitDisc", disc, new Vector3(26.2f, 0.004f, 12.0f), new Vector3(1.6f, 0.005f, 1.2f), "SoftPink", false, 40);
        Lathe("Pouf", lib, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(25.4f, 0, 11.6f), Vector3.one, "HotPink");
        Lathe("Pouf", lib, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(27.0f, 0, 11.6f), Vector3.one, "Lilac");
        FloorLamp(lib, new Vector3(28.0f, 0, 14.0f));
        // rolling ladder on the long book wall
        foreach (float lx in new[] { 30.6f, 31.2f }) NoCol(Beam(lib, "LadderRail", new Vector3(lx, 0, 13.9f), new Vector3(lx, 3.3f, 14.4f), 0.05f, "Gold"));
        for (int i = 1; i < 10; i++) NoCol(Beam(lib, "LadderRung", new Vector3(30.6f, i * 0.33f, 13.9f + i * 0.05f), new Vector3(31.2f, i * 0.33f, 13.9f + i * 0.05f), 0.035f, "Gold"));
        // desk with a chair, a lamp and a globe
        RBox("Desk", lib, 29.3f, 0.74f, 8.4f, 31.7f, 0.8f, 9.6f, 0.02f, "White");
        RBox("DeskDrawers", lib, 29.4f, 0, 8.5f, 30.1f, 0.74f, 9.5f, 0.02f, "White");
        NoCol(Cyl("DeskLeg", lib, 31.55f, 0, 8.55f, 0.06f, 0.74f, "Gold")); NoCol(Cyl("DeskLeg", lib, 31.55f, 0, 9.45f, 0.06f, 0.74f, "Gold"));
        Chair(lib, new Vector3(30.8f, 0, 10.2f), 180f, "HotPink");
        NoCol(Lathe("LampShade", lib, "Shade", new[] { new Vector2(0, 0), new Vector2(0.22f, 0), new Vector2(0.14f, 0.3f), new Vector2(0, 0.3f) }, new Vector3(31.3f, 1.2f, 8.7f), Vector3.one, "Bulb", false));
        NoCol(Cyl("LampStem", lib, 31.3f, 0.8f, 8.7f, 0.04f, 0.4f, "Gold"));
        NoCol(Prim(PrimitiveType.Sphere, "Globe", lib, new Vector3(29.8f, 1.05f, 8.8f), Vector3.one * 0.4f, "Water"));
        Plant(lib, new Vector3(23.7f, 0, 6.7f), 1.0f); Plant(lib, new Vector3(37.4f, 0, 14.2f), 1.1f);
        Chandelier(lib, new Vector3(30.5f, FloorY - 0.25f, 10.25f), 0.8f, 1.2f);
        RoomLight(lib, new Vector3(30.5f, 3.7f, 10.3f), 11f, 4f);

        // ----- WC: toilet, sink and mirror -----
        var wc = Group("WC");
        Lathe("ToiletBowl", wc, "ToiletBowl", new[] { new Vector2(0, 0), new Vector2(0.15f, 0), new Vector2(0.2f, 0.32f), new Vector2(0.24f, 0.4f), new Vector2(0.24f, 0.43f), new Vector2(0, 0.43f) }, new Vector3(32.85f, 0, 1.6f), new Vector3(1.3f, 1f, 1f), "White");
        RBox("ToiletTank", wc, 33.05f, 0.4f, 1.25f, 33.4f, 0.85f, 1.95f, 0.04f, "White");
        NoCol(Box("FlushButton", wc, 33.2f, 0.85f, 1.55f, 33.3f, 0.87f, 1.65f, "Gold"));
        Lathe("SinkPedestal", wc, "SinkPedestal", new[] { new Vector2(0, 0), new Vector2(0.16f, 0), new Vector2(0.1f, 0.1f), new Vector2(0.08f, 0.7f), new Vector2(0.28f, 0.8f), new Vector2(0.3f, 0.86f), new Vector2(0, 0.86f) }, new Vector3(29.05f, 0, 3.0f), Vector3.one, "White");
        NoCol(Cyl("Tap", wc, 28.82f, 0.86f, 3.0f, 0.05f, 0.25f, "Gold"));
        OvalMirror(wc, new Vector3(28.69f, 1.75f, 3.0f), Vector3.right, 0.8f, 1.1f);
        foreach (var sz in new[] { 2.3f, 3.7f }) NoCol(Prim(PrimitiveType.Sphere, "Sconce", wc, new Vector3(28.75f, 1.9f, sz), Vector3.one * 0.13f, "Bulb"));
        NoCol(Box("Tiles", wc, 28.68f, 0.16f, 0.2f, 28.7f, 1.2f, 5.4f, "SoftPink"));
        NoCol(Box("Tiles", wc, 33.37f, 0.16f, 0.2f, 33.4f, 1.2f, 5.4f, "SoftPink"));
        NoCol(Box("TileLine", wc, 28.68f, 1.2f, 0.2f, 28.71f, 1.25f, 5.4f, "Gold"));
        NoCol(Box("TileLine", wc, 33.36f, 1.2f, 0.2f, 33.4f, 1.25f, 5.4f, "Gold"));
        NoCol(Lathe("TowelRing", wc, "UnitDisc", new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) }, new Vector3(29.0f, 1.3f, 4.6f), new Vector3(0.12f, 0.02f, 0.12f), "Gold", false, 16));
        Plant(wc, new Vector3(33.0f, 0, 4.9f), 0.8f);
        // pink tiles on the front and back walls too, with a gold line
        NoCol(Box("Tiles", wc, 28.68f, 0.16f, 0.18f, 33.4f, 1.2f, 0.2f, "SoftPink"));
        NoCol(Box("TileLine", wc, 28.68f, 1.2f, 0.18f, 33.4f, 1.25f, 0.21f, "Gold"));
        foreach (var seg in new[] { new Vector2(28.68f, 30.36f), new Vector2(32.24f, 33.4f) })
        {
            NoCol(Box("Tiles", wc, seg.x, 0.16f, 5.38f, seg.y, 1.2f, 5.4f, "SoftPink"));
            NoCol(Box("TileLine", wc, seg.x, 1.2f, 5.37f, seg.y, 1.25f, 5.4f, "Gold"));
        }
        // shelf over the toilet with candles, perfume and a little plant; a painting above it
        RBox("WCShelf", wc, 33.12f, 1.55f, 0.9f, 33.4f, 1.6f, 2.3f, 0.01f, "White", false);
        NoCol(Box("WCShelfEdge", wc, 33.1f, 1.55f, 0.9f, 33.12f, 1.6f, 2.3f, "Gold"));
        for (int i = 0; i < 3; i++)
        {
            NoCol(Cyl("Candle", wc, 33.26f, 1.6f, 1.05f + i * 0.14f, 0.08f, 0.12f + i * 0.04f, "White"));
            NoCol(Prim(PrimitiveType.Sphere, "Flame", wc, new Vector3(33.26f, 1.75f + i * 0.04f, 1.05f + i * 0.14f), new Vector3(0.03f, 0.05f, 0.03f), "Flame"));
        }
        NoCol(Lathe("Perfume", wc, "Perfume", new[] { new Vector2(0, 0), new Vector2(0.05f, 0), new Vector2(0.05f, 0.1f), new Vector2(0.02f, 0.12f), new Vector2(0.02f, 0.16f), new Vector2(0, 0.16f) }, new Vector3(33.26f, 1.6f, 1.7f), Vector3.one, "HotPink", false, 12));
        NoCol(Lathe("Perfume", wc, "Perfume", new[] { new Vector2(0, 0), new Vector2(0.05f, 0), new Vector2(0.05f, 0.1f), new Vector2(0.02f, 0.12f), new Vector2(0.02f, 0.16f), new Vector2(0, 0.16f) }, new Vector3(33.26f, 1.6f, 1.85f), Vector3.one, "Lilac", false, 12));
        Plant(wc, new Vector3(33.26f, 1.6f, 2.12f), 0.3f);
        Frame(wc, new Vector3(33.39f, 2.45f, 1.6f), Vector3.left, 0.7f, 0.8f);
        // toilet paper, gold brush, pink bin
        NoCol(Beam(wc, "PaperHolder", new Vector3(33.4f, 0.72f, 2.45f), new Vector3(33.2f, 0.72f, 2.45f), 0.025f, "Gold"));
        NoCol(Lathe("PaperRoll", wc, "UnitDisc", new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) }, new Vector3(33.27f, 0.72f, 2.45f), new Vector3(0.06f, 0.11f, 0.06f), "White", false, 16)).transform.localRotation = Quaternion.Euler(0, 0, 90f);
        NoCol(Cyl("ToiletBrush", wc, 33.2f, 0, 0.55f, 0.12f, 0.38f, "Gold"));
        NoCol(Prim(PrimitiveType.Sphere, "BrushTop", wc, new Vector3(33.2f, 0.42f, 0.55f), Vector3.one * 0.07f, "Gold"));
        Cyl("Bin", wc, 28.95f, 0, 0.55f, 0.3f, 0.38f, "HotPink");
        NoCol(Cyl("BinLid", wc, 28.95f, 0.38f, 0.55f, 0.32f, 0.03f, "Gold"));
        // round pink rug in front of the sink, a soap pump and a little vase on the sink
        Lathe("WCRug", wc, "UnitDisc", new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) }, new Vector3(30.0f, 0.004f, 3.0f), new Vector3(0.6f, 0.006f, 0.6f), "HotPink", false, 40);
        NoCol(Cyl("SoapPump", wc, 29.2f, 0.86f, 3.25f, 0.07f, 0.14f, "Gold"));
        NoCol(Lathe("Vase", wc, "Vase", new[] { new Vector2(0, 0), new Vector2(0.04f, 0), new Vector2(0.06f, 0.08f), new Vector2(0.03f, 0.16f), new Vector2(0, 0.16f) }, new Vector3(29.15f, 0.86f, 2.75f), Vector3.one, "White", false, 12));
        for (int i = 0; i < 3; i++)
            NoCol(Prim(PrimitiveType.Sphere, "Rose", wc, new Vector3(29.15f + (i - 1) * 0.04f, 1.06f + (i % 2) * 0.03f, 2.75f), Vector3.one * 0.06f, "Flower1"));
        // hand towel under the gold ring, basket with rolled towels, pink pouf
        NoCol(RBox("HandTowel", wc, 28.7f, 0.85f, 4.45f, 28.76f, 1.28f, 4.75f, 0.02f, "SoftPink", false));
        Lathe("TowelBasket", wc, "WCBasket", new[] { new Vector2(0, 0), new Vector2(0.25f, 0), new Vector2(0.28f, 0.3f), new Vector2(0.25f, 0.3f), new Vector2(0.22f, 0.03f), new Vector2(0, 0.03f) }, new Vector3(29.15f, 0, 4.85f), Vector3.one, "Trunk", true, 20);
        for (int i = 0; i < 3; i++)
            NoCol(Beam(wc, "RolledTowel", new Vector3(29.0f + i * 0.13f, 0.3f, 4.72f), new Vector3(29.0f + i * 0.13f, 0.3f, 4.98f), 0.12f, i == 1 ? "White" : "SoftPink"));
        Lathe("WCPouf", wc, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(32.9f, 0, 3.7f), Vector3.one * 0.75f, "Lilac");
        Chandelier(wc, new Vector3(31f, FloorY - 0.25f, 2.7f), 0.4f, 0.9f);
        RoomLight(wc, new Vector3(31f, 3.5f, 2.7f), 6f, 3f);

        // ----- hall to the garages -----
        var hall = Group("HallCell");
        NoCol(Box("HallRunner", hall, 34.9f, 0, -12.8f, 36.5f, 0.014f, 5.4f, "Carpet"));
        Frame(hall, new Vector3(37.8f, 1.9f, 4.4f), Vector3.left, 0.9f, 1.1f);
        Plant(hall, new Vector3(34.0f, 0, 0.6f), 1.1f);
        RoomLight(hall, new Vector3(35.7f, 3.4f, 2.7f), 7f, 3f);
    }

    // CLOSET DOWNSTAIRS, like the Barbie closet: a long aisle with a pink carpet, shelves on both sides full of clothes,
    // a round ceiling (vault) with gold ribs, a big mirror at the end and the white spiral stair. No door: you come down the spiral.
    static void BuildGroundCloset()
    {
        var c = Group("Closet_Ground");
        ShelfUnits(c, 23.2f, 25.1f, 23.825f, -1f); ShelfUnits(c, 26.9f, 29.6f, 23.825f, -1f);
        ShelfUnits(c, 31.4f, 34.1f, 23.825f, -1f); ShelfUnits(c, 35.9f, 37.75f, 23.825f, -1f);
        ShelfUnits(c, 23.2f, 37.75f, 15.1f, 1f);
        NoCol(Box("Runner", c, 23.4f, 0, 18.8f, 34.2f, 0.014f, 20.2f, "Carpet"));
        NoCol(Box("RunnerEdge", c, 23.4f, 0, 18.74f, 34.2f, 0.016f, 18.8f, "Gold"));
        NoCol(Box("RunnerEdge", c, 23.4f, 0, 20.2f, 34.2f, 0.016f, 20.26f, "Gold"));
        Vault(c, 23.2f, 33.4f, 16.5f, 22.5f, 3.45f, 0.7f, "Cream", "Gold");
        // end of the aisle: big oval mirror between pink curtains, shoe towers on both sides
        OvalMirror(c, new Vector3(23.12f, 1.9f, 19.5f), Vector3.right, 1.3f, 2.4f);
        NoCol(RBox("Curtain", c, 23.1f, 0.02f, 17.9f, 23.35f, 3.4f, 18.5f, 0.08f, "HotPink"));
        NoCol(RBox("Curtain", c, 23.1f, 0.02f, 20.5f, 23.35f, 3.4f, 21.1f, 0.08f, "HotPink"));
        NoCol(RBox("Valance", c, 23.1f, 3.2f, 17.8f, 23.4f, 3.45f, 21.2f, 0.1f, "HotPink"));
        ShoeWall(c, 23.12f, 15.8f, 17.6f, 0f);
        ShoeWall(c, 23.12f, 21.4f, 23.1f, 0f);
        NoCol(RBox("WinCurtain", c, 37.55f, 0.02f, 18.0f, 37.8f, 3.6f, 18.7f, 0.08f, "SoftPink"));
        NoCol(RBox("WinCurtain", c, 37.55f, 0.02f, 20.3f, 37.8f, 3.6f, 21.0f, 0.08f, "SoftPink"));
        Lathe("Ottoman", c, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(24.7f, 0, 19.5f), new Vector3(1f, 1f, 1.4f), "HotPink");
        // round glass table in the middle with handbags and perfume
        DisplayTable(c, new Vector3(29.6f, 0, 19.5f));
        // gowns on mannequins and two free-standing rails full of dresses
        Mannequin(c, new Vector3(26.0f, 0, 17.2f), "HotPink");
        Mannequin(c, new Vector3(32.2f, 0, 17.2f), "Lilac");
        Mannequin(c, new Vector3(26.0f, 0, 21.8f), "Cloth2");
        Mannequin(c, new Vector3(32.2f, 0, 21.8f), "SoftPink");
        DressRail(c, 27.4f, 30.8f, 21.9f, 0f);
        // (v8, round 3: the rail at z 17.1 is now a turning clothes carousel, see DreamHouseDecor2.cs)
        Chandelier(c, new Vector3(26.5f, 4.15f, 19.5f), 0.6f, 1.0f);
        Chandelier(c, new Vector3(31.0f, 4.15f, 19.5f), 0.6f, 1.0f);
        RoomLight(c, new Vector3(29f, 3.6f, 19.5f), 12f, 4f);
        RoomLight(c, new Vector3(35.5f, 3.0f, 19.5f), 6f, 2f);
    }

    // a free-standing gold rail with dresses (along x)
    static void DressRail(Transform c, float x1, float x2, float z, float y)
    {
        string[] cloth = Rainbow;
        NoCol(Cyl("RailPost", c, x1, y, z, 0.06f, 1.8f, "Gold")); NoCol(Cyl("RailPost", c, x2, y, z, 0.06f, 1.8f, "Gold"));
        Box("Rail", c, x1, y + 1.76f, z - 0.03f, x2, y + 1.8f, z + 0.03f, "Gold");
        int n = Mathf.FloorToInt((x2 - x1 - 0.2f) / 0.22f);
        for (int k = 0; k < n; k++)
        {
            float x = x1 + 0.2f + k * 0.22f;
            NoCol(RBox("Dress", c, x - 0.07f, y + 0.45f + (k % 3) * 0.18f, z - 0.25f, x + 0.07f, y + 1.75f, z + 0.25f, 0.05f, cloth[k % cloth.Length], false));
        }
    }

    // round glass table with handbags and perfume
    static void DisplayTable(Transform c, Vector3 pos)
    {
        var disc = new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) };
        Lathe("TableBase", c, "TableBase", new[] { new Vector2(0, 0), new Vector2(0.4f, 0), new Vector2(0.15f, 0.15f), new Vector2(0.1f, 0.85f), new Vector2(0, 0.85f) }, pos, Vector3.one, "Gold");
        Lathe("TableTop", c, "UnitDisc", disc, pos + Vector3.up * 0.85f, new Vector3(0.8f, 0.04f, 0.8f), "Glass", false, 40);
        Handbag(c, pos + new Vector3(-0.35f, 0.89f, -0.1f), 20f, "HotPink");
        Handbag(c, pos + new Vector3(0.3f, 0.89f, 0.2f), -30f, "Lilac");
        Handbag(c, pos + new Vector3(0.05f, 0.89f, -0.45f), 80f, "White");
        NoCol(Lathe("Perfume", c, "Perfume", new[] { new Vector2(0, 0), new Vector2(0.05f, 0), new Vector2(0.05f, 0.1f), new Vector2(0.02f, 0.12f), new Vector2(0.02f, 0.16f), new Vector2(0, 0.16f) }, pos + new Vector3(0.1f, 0.89f, 0.45f), Vector3.one, "Flower1", false, 12));
    }

    static void Handbag(Transform p, Vector3 pos, float rotY, string mat)
    {
        var b = Local(p, "Handbag", pos, rotY);
        RBox("Bag", b, -0.17f, 0, -0.07f, 0.17f, 0.22f, 0.07f, 0.05f, mat, false);
        NoCol(Beam(b, "Handle", new Vector3(-0.1f, 0.22f, 0), new Vector3(0, 0.36f, 0), 0.025f, "Gold"));
        NoCol(Beam(b, "Handle", new Vector3(0, 0.36f, 0), new Vector3(0.1f, 0.22f, 0), 0.025f, "Gold"));
        NoCol(Box("Clasp", b, -0.03f, 0.15f, -0.08f, 0.03f, 0.19f, -0.07f, "Gold"));
    }

    // tall white shelf with shoes, against a wall along z at x (faces +x)
    static void ShoeWall(Transform p, float x, float z1, float z2, float y)
    {
        string[] col = { "HotPink", "Gold", "Cloth6", "Lilac", "Cloth5", "Cloth10", "White", "Cloth7", "Cloth9", "Cloth8" };
        RBox("ShoeShelfBack", p, x, y, z1, x + 0.06f, y + 2.6f, z2, 0.01f, "White", false);
        Blocker(p, x, y, z1, x + 0.42f, y + 2.6f, z2);
        NoCol(Box("ShoeShelfSide", p, x, y, z1, x + 0.42f, y + 2.6f, z1 + 0.04f, "White"));
        NoCol(Box("ShoeShelfSide", p, x, y, z2 - 0.04f, x + 0.42f, y + 2.6f, z2, "White"));
        for (int s = 0; s < 6; s++)
        {
            float sy = y + 0.15f + s * 0.42f;
            NoCol(Box("ShoeShelf", p, x, sy, z1, x + 0.42f, sy + 0.03f, z2, "White"));
            NoCol(Box("ShoeShelfEdge", p, x + 0.4f, sy, z1, x + 0.42f, sy + 0.03f, z2, "Gold"));
            int k = 0;
            for (float z = z1 + 0.12f; z + 0.22f < z2; z += 0.3f, k++)
            {
                string m = col[(k + s) % col.Length];
                foreach (float dz in new[] { 0f, 0.11f })
                {
                    NoCol(RBox("Shoe", p, x + 0.1f, sy + 0.03f, z + dz, x + 0.36f, sy + 0.1f, z + dz + 0.08f, 0.03f, m, false));
                    NoCol(Box("Heel", p, x + 0.1f, sy + 0.03f, z + dz + 0.03f, x + 0.12f, sy + 0.14f, z + dz + 0.05f, m));
                }
            }
        }
    }

    // round ceiling (barrel vault) over an aisle along x, with gold ribs
    static void Vault(Transform p, float x1, float x2, float z1, float z2, float ySpring, float rise, string mat, string rib)
    {
        var mb = new MB();
        int N = 16;
        System.Func<float, float> Y = t => ySpring + rise * Mathf.Sin(Mathf.PI * t);
        for (int i = 0; i < N; i++)
        {
            float t0 = (float)i / N, t1 = (float)(i + 1) / N;
            float za = Mathf.Lerp(z1, z2, t0), zb = Mathf.Lerp(z1, z2, t1);
            float zm = (za + zb) / 2f, cz = (z1 + z2) / 2f;
            mb.Quad(new Vector3(x1, Y(t0), za), new Vector3(x2, Y(t0), za), new Vector3(x2, Y(t1), zb), new Vector3(x1, Y(t1), zb), new Vector3(0, -1f, (cz - zm) * 0.5f));
        }
        string key = NextKey("Vault");
        MeshObj("Vault", p, SaveMesh(mb.ToMesh(key), key), mat, 0, Vector3.zero, Vector3.one, Quaternion.identity);
        for (float x = x1 + 0.1f; x <= x2; x += 2.0f)
            for (int i = 0; i < N; i++)
            {
                float t0 = (float)i / N, t1 = (float)(i + 1) / N;
                NoCol(Beam(p, "VaultRib", new Vector3(x, Y(t0) - 0.04f, Mathf.Lerp(z1, z2, t0)), new Vector3(x, Y(t1) - 0.04f, Mathf.Lerp(z1, z2, t1)), 0.08f, rib));
            }
        NoCol(Box("VaultEdge", p, x1, ySpring - 0.06f, z1 - 0.06f, x2, ySpring, z1 + 0.06f, rib));
        NoCol(Box("VaultEdge", p, x1, ySpring - 0.06f, z2 - 0.06f, x2, ySpring, z2 + 0.06f, rib));
    }

    static void Mannequin(Transform c, Vector3 pos, string mat)
    {
        Lathe("GownSkirt", c, "Gown", new[] { new Vector2(0, 0.05f), new Vector2(0.62f, 0.05f), new Vector2(0.55f, 0.35f), new Vector2(0.35f, 0.8f), new Vector2(0.16f, 1.05f), new Vector2(0, 1.07f) }, pos, Vector3.one, mat);
        NoCol(Lathe("GownTop", c, "GownTop", new[] { new Vector2(0, 0), new Vector2(0.15f, 0), new Vector2(0.18f, 0.25f), new Vector2(0.14f, 0.45f), new Vector2(0, 0.5f) }, pos + Vector3.up * 1.05f, Vector3.one, "SoftPink", false));
        NoCol(Cyl("MannequinNeck", c, pos.x, pos.y + 1.55f, pos.z, 0.05f, 0.25f, "Gold"));
    }

    // =====================================================================
    // FIRST FLOOR
    // =====================================================================
    static void Bed(Transform p, Vector3 pos, float rotY, float y)
    {
        // local: headboard at z = 0, bed towards +z, width along x
        var b = Local(p, "CanopyBed", pos, rotY);
        RBox("BedBase", b, -1.9f, 0, 0.1f, 1.9f, 0.45f, 3.4f, 0.06f, "White");
        RBox("Mattress", b, -1.8f, 0.45f, 0.15f, 1.8f, 0.75f, 3.3f, 0.1f, "SoftPink");
        RBox("Blanket", b, -1.85f, 0.62f, 1.3f, 1.85f, 0.8f, 3.35f, 0.07f, "HotPink", false);
        foreach (var px in new[] { -0.95f, 0.95f }) RBox("Pillow", b, px - 0.75f, 0.75f, 0.3f, px + 0.75f, 1.02f, 0.95f, 0.11f, "White", false);
        RBox("Headboard", b, -2.1f, 0, -0.05f, 2.1f, 2.0f, 0.13f, 0.12f, "HotPink");
        foreach (var px in new[] { -1.85f, 1.85f }) foreach (var pz in new[] { 0.15f, 3.35f })
            Cyl("CanopyPost", b, px, 0, pz, 0.1f, 2.6f, "Gold");
        NoCol(Box("CanopyTop", b, -1.95f, 2.6f, 0.05f, 1.95f, 2.68f, 3.45f, "Gold"));
        NoCol(RBox("Curtain_L", b, -2.0f, 0.9f, 2.5f, -1.88f, 2.6f, 3.45f, 0.04f, "SoftPink", false));
        NoCol(RBox("Curtain_R", b, 1.88f, 0.9f, 2.5f, 2.0f, 2.6f, 3.45f, 0.04f, "SoftPink", false));
        foreach (var nx in new[] { -2.55f, 2.55f })
        {
            RBox("Nightstand", b, nx - 0.4f, 0, 0.05f, nx + 0.4f, 0.6f, 0.75f, 0.04f, "White");
            NoCol(Cyl("LampBase", b, nx, 0.6f, 0.4f, 0.12f, 0.35f, "Gold"));
            NoCol(Lathe("LampShade", b, "Shade", new[] { new Vector2(0, 0), new Vector2(0.22f, 0), new Vector2(0.14f, 0.3f), new Vector2(0, 0.3f) }, new Vector3(nx, 0.95f, 0.4f), Vector3.one, "Bulb", false));
        }
        RBox("BedBench", b, -1.4f, 0, 3.6f, 1.4f, 0.48f, 4.2f, 0.08f, "HotPink");
    }

    static void Treadmill(Transform p, Vector3 pos, float rotY)
    {
        var t = Local(p, "Treadmill", pos, rotY);
        RBox("Base", t, -0.45f, 0, -1.0f, 0.45f, 0.2f, 1.0f, 0.04f, "White");
        NoCol(Box("Belt", t, -0.35f, 0.2f, -0.95f, 0.35f, 0.22f, 0.9f, "Dark"));
        foreach (var x in new[] { -0.42f, 0.42f })
        {
            NoCol(Beam(t, "Upright", new Vector3(x, 0.2f, 0.85f), new Vector3(x, 1.35f, 0.95f), 0.06f, "Steel"));
            NoCol(Beam(t, "Handle", new Vector3(x, 1.05f, 0.95f), new Vector3(x, 1.05f, 0.4f), 0.05f, "HotPink"));
        }
        RBox("Console", t, -0.4f, 1.25f, 0.85f, 0.4f, 1.5f, 1.05f, 0.04f, "HotPink", false);
        NoCol(Box("Screen", t, -0.25f, 1.3f, 0.84f, 0.25f, 1.45f, 0.85f, "Sky"));
    }

    static void BuildUpstairs()
    {
        float y = FloorY, ceil = LobbyH;
        // ----- bedroom (front left) -----
        var bed = Group("Bedroom", upper);
        Bed(bed, new Vector3(0.25f, y, 7.5f), 90f, y);
        Lathe("Rug", bed, "UnitDisc", new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) }, new Vector3(5.2f, y + 0.004f, 7.5f), new Vector3(2.2f, 0.005f, 2.2f), "Lilac", false, 40);
        RBox("Dresser", bed, 6.3f, y, 0.2f, 8.6f, y + 1.0f, 0.85f, 0.04f, "White");
        OvalMirror(bed, new Vector3(7.45f, y + 2.0f, 0.2f), Vector3.forward, 0.9f, 1.2f);
        Sofa(bed, new Vector3(7.2f, y, 14.35f), 180f, 2.6f, "HotPink", "SoftPink");
        Lathe("Pouf", bed, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(7.0f, y, 12.6f), Vector3.one, "SoftPink");
        Plant(bed, new Vector3(0.7f, y, 14.3f)); Plant(bed, new Vector3(8.4f, y, 2.0f), 0.9f);
        Chandelier(bed, new Vector3(4.5f, ceil - 0.1f, 7.5f), 0.7f, 1.1f);
        RoomLight(bed, new Vector3(4.5f, y + 3.7f, 7.5f), 12f, 4f);

        // ----- big bathroom (back left) -----
        var ba = Group("BigBathroom", upper);
        Box("TubPlatform", ba, 2.7f, y, 17.8f, 6.3f, y + 0.25f, 21.4f, "White");
        FloorQuad("TubPlatformTop", ba, 2.7f, 17.8f, 6.3f, 21.4f, y + 0.252f, "PinkMarbleTex", 0.8f);
        MeshObj("Bathtub", ba, LatheMesh("Tub", new[] { new Vector2(0, 0), new Vector2(0.9f, 0), new Vector2(1.0f, 0.05f), new Vector2(1.0f, 0.55f), new Vector2(1.05f, 0.6f), new Vector2(0.92f, 0.62f), new Vector2(0.88f, 0.2f), new Vector2(0, 0.2f) }, 40), "White", 1, new Vector3(4.5f, y + 0.25f, 19.6f), new Vector3(1.5f, 1f, 0.9f), Quaternion.identity);
        Lathe("TubWater", ba, "UnitDisc", new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) }, new Vector3(4.5f, y + 0.7f, 19.6f), new Vector3(1.3f, 0.01f, 0.78f), "Water", false, 40);
        NoCol(Cyl("TubFaucet", ba, 4.5f, y + 0.25f, 20.75f, 0.08f, 1.15f, "Gold"));
        NoCol(Beam(ba, "TubSpout", new Vector3(4.5f, y + 1.38f, 20.75f), new Vector3(4.5f, y + 1.3f, 20.25f), 0.06f, "Gold"));
        foreach (var cx in new[] { 2.9f, 6.1f }) foreach (var cz in new[] { 18.0f, 21.2f })
            {
                NoCol(Cyl("BathCandle", ba, cx, y + 0.25f, cz, 0.12f, 0.22f, "White"));
                NoCol(Prim(PrimitiveType.Sphere, "Flame", ba, new Vector3(cx, y + 0.53f, cz), new Vector3(0.05f, 0.09f, 0.05f), "Flame"));
            }
        RBox("Vanity", ba, 0.3f, y, 23.15f, 3.65f, y + 0.85f, 23.82f, 0.04f, "HotPink");
        RBox("VanityTop", ba, 0.25f, y + 0.85f, 23.1f, 3.7f, y + 0.92f, 23.84f, 0.02f, "White", false);
        foreach (var vx in new[] { 1.15f, 2.8f })
        {
            Lathe("Basin", ba, "Basin", new[] { new Vector2(0, 0), new Vector2(0.12f, 0), new Vector2(0.24f, 0.14f), new Vector2(0.21f, 0.15f), new Vector2(0, 0.05f) }, new Vector3(vx, y + 0.92f, 23.42f), Vector3.one, "White", false);
            NoCol(Cyl("Tap", ba, vx, y + 0.92f, 23.72f, 0.05f, 0.3f, "Gold"));
            OvalMirror(ba, new Vector3(vx, y + 2.1f, 23.82f), Vector3.back, 0.8f, 1.2f);
        }
        Box("ShowerFloor", ba, 6.9f, y, 21.9f, 8.88f, y + 0.05f, 23.8f, "White");
        Box("ShowerGlass_Front", ba, 6.9f, y, 21.87f, 8.3f, y + 2.3f, 21.93f, "Glass");
        Box("ShowerGlass_Side", ba, 6.87f, y, 21.9f, 6.93f, y + 2.3f, 23.8f, "Glass");
        NoCol(Cyl("RainHead", ba, 7.9f, y + 2.55f, 22.9f, 0.45f, 0.04f, "Gold"));
        NoCol(Beam(ba, "ShowerPipe", new Vector3(7.9f, y + 2.6f, 22.9f), new Vector3(7.9f, y + 2.6f, 23.82f), 0.04f, "Gold"));
        Lathe("ToiletBowl", ba, "ToiletBowl", new[] { new Vector2(0, 0), new Vector2(0.15f, 0), new Vector2(0.2f, 0.32f), new Vector2(0.24f, 0.4f), new Vector2(0.24f, 0.43f), new Vector2(0, 0.43f) }, new Vector3(8.35f, y, 16.0f), new Vector3(1.3f, 1f, 1f), "White");
        RBox("ToiletTank", ba, 8.55f, y + 0.4f, 15.65f, 8.9f, y + 0.85f, 16.35f, 0.04f, "White");
        NoCol(Box("Tiles", ba, 0.17f, y + 0.16f, 15.15f, 0.2f, y + 0.82f, 23.8f, "SoftPink"));
        NoCol(Box("Tiles", ba, 0.2f, y + 0.16f, 23.8f, 8.9f, y + 0.82f, 23.83f, "SoftPink"));
        NoCol(Box("TileLine", ba, 0.17f, y + 0.82f, 15.15f, 0.21f, y + 0.87f, 23.8f, "Gold"));
        NoCol(Box("TileLine", ba, 0.2f, y + 0.82f, 23.79f, 8.9f, y + 0.87f, 23.83f, "Gold"));
        NoCol(Box("TowelRack", ba, 8.86f, y + 0.5f, 21.0f, 8.9f, y + 1.4f, 21.8f, "Gold"));
        NoCol(RBox("Towel", ba, 8.74f, y + 0.75f, 21.05f, 8.86f, y + 1.38f, 21.75f, 0.03f, "SoftPink", false));
        Lathe("BathStool", ba, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(2.0f, y, 22.3f), Vector3.one * 0.8f, "SoftPink");
        Plant(ba, new Vector3(0.7f, y, 15.8f)); Plant(ba, new Vector3(8.4f, y, 17.4f), 0.8f);
        Chandelier(ba, new Vector3(4.5f, ceil - 0.1f, 19.6f), 0.7f, 1.2f);
        RoomLight(ba, new Vector3(4.5f, y + 3.7f, 19.5f), 10f, 4f);

        // ----- glam room (back centre) -----
        var gr = Group("GlamRoom", upper);
        foreach (var cx in new[] { 11.5f, LobbyCX, 20.5f })
        {
            RBox("Desk", gr, cx - 1.1f, y, 23.1f, cx + 1.1f, y + 0.78f, 23.82f, 0.03f, "White");
            NoCol(Box("DeskTrim", gr, cx - 1.1f, y + 0.72f, 23.08f, cx + 1.1f, y + 0.78f, 23.1f, "Gold"));
            HollywoodMirror(gr, cx, y + 1.2f, 23.82f, 1.3f, 1.5f);
            Chair(gr, new Vector3(cx, y, 22.4f), 0f, "HotPink");
        }
        // (version 8, round 4: the clothes rails are now two turning carousels, see DreamHouseDecor3.cs)
        // (version 8 round 5: the round sofa is replaced by a sofa group, see DreamHouseDecor3.cs)
        Chandelier(gr, new Vector3(LobbyCX, ceil - 0.1f, 19.4f), 0.8f, 1.2f);
        RoomLight(gr, new Vector3(LobbyCX, y + 3.7f, 19.5f), 12f, 4f);

        // ----- closet (back right): Barbie closet upstairs, with the opening of the white spiral stair -----
        var cl = Group("Closet_Upper", upper);
        var cs = Local(cl, "Shelves", new Vector3(0, y, 0), 0f);
        ShelfUnits(cs, 23.2f, 25.1f, 23.825f, -1f); ShelfUnits(cs, 26.9f, 29.6f, 23.825f, -1f);
        ShelfUnits(cs, 31.4f, 34.1f, 23.825f, -1f); ShelfUnits(cs, 35.9f, 37.75f, 23.825f, -1f);
        ShelfUnits(cs, 24.5f, 37.75f, 15.1f, 1f);
        Vault(cl, 23.2f, 33.4f, 16.5f, 22.5f, y + 3.45f, 0.9f, "Cream", "Gold");
        RBox("ClosetIsland", cl, 26.8f, y, 18.6f, 30.8f, y + 0.9f, 20.4f, 0.04f, "White");
        NoCol(Box("IslandGlass", cl, 26.75f, y + 0.9f, 18.55f, 30.85f, y + 0.95f, 20.45f, "Glass"));
        for (int k = 0; k < 4; k++) NoCol(Box("DrawerHandle", cl, 27.2f + k * 0.95f, y + 0.55f, 18.57f, 27.5f + k * 0.95f, y + 0.6f, 18.6f, "Gold"));
        Handbag(cl, new Vector3(27.6f, y + 0.95f, 19.5f), 10f, "HotPink");
        Handbag(cl, new Vector3(28.8f, y + 0.95f, 19.3f), -15f, "Lilac");
        Handbag(cl, new Vector3(30.0f, y + 0.95f, 19.6f), 30f, "White");
        OvalMirror(cl, new Vector3(23.12f, y + 1.3f, 16.9f), Vector3.right, 1.0f, 2.1f);
        ShoeWall(cl, 23.12f, 21.4f, 23.1f, y);
        Lathe("Pouf", cl, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(24.8f, y, 19.6f), Vector3.one, "HotPink");
        Mannequin(cl, new Vector3(32.4f, y, 22.0f), "HotPink");
        Mannequin(cl, new Vector3(25.2f, y, 17.0f), "Lilac");
        // (v8, round 3: the rail at z 22 is now a turning clothes carousel, see DreamHouseDecor2.cs)
        // white railing around the opening of the spiral stair (open only where the stair arrives on the landing)
        var rails = Group("SpiralOpeningRail", cl);
        BalustradeZ(rails, 18.4f, 22.2f, 33.6f, y);
        BalustradeX(rails, 33.6f, 37.4f, 22.2f, y);
        BalustradeZ(rails, 20.3f, 22.2f, 37.4f, y);
        BalustradeX(rails, 35.8f, 37.4f, 20.3f, y);
        BalustradeX(rails, 33.6f, 35.3f, 18.4f, y);
        Chandelier(cl, new Vector3(28.5f, ceil - 0.15f, 19.5f), 0.7f, 1.1f);
        RoomLight(cl, new Vector3(30.5f, y + 3.7f, 19.5f), 12f, 4f);

        // ----- gym (middle right) -----
        var gym = Group("Gym", upper);
        NoCol(Box("MirrorWall", gym, 24f, y + 0.3f, 14.86f, 37.5f, y + 2.7f, 14.89f, "Mirror"));
        NoCol(Box("MirrorFrame", gym, 23.9f, y + 2.7f, 14.85f, 37.6f, y + 2.78f, 14.9f, "Gold"));
        Treadmill(gym, new Vector3(26.5f, y, 12.4f), 0f);
        Treadmill(gym, new Vector3(28.4f, y, 12.4f), 0f);
        // exercise bike
        var bike = Local(gym, "Bike", new Vector3(31f, y, 12.6f), 0f);
        RBox("BikeBase", bike, -0.3f, 0, -0.6f, 0.3f, 0.1f, 0.6f, 0.04f, "White");
        NoCol(Beam(bike, "BikeFrame", new Vector3(0, 0.1f, -0.4f), new Vector3(0, 0.9f, -0.2f), 0.08f, "HotPink"));
        NoCol(Beam(bike, "BikeFront", new Vector3(0, 0.1f, 0.4f), new Vector3(0, 1.1f, 0.45f), 0.08f, "HotPink"));
        RBox("BikeSeat", bike, -0.15f, 0.9f, -0.35f, 0.15f, 0.98f, -0.05f, 0.03f, "Dark", false);
        NoCol(Box("BikeBar", bike, -0.3f, 1.1f, 0.4f, 0.3f, 1.15f, 0.5f, "Steel"));
        NoCol(Lathe("Flywheel", bike, "UnitDisc", new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) }, new Vector3(-0.05f, 0.45f, 0.25f), new Vector3(0.3f, 0.1f, 0.3f), "Steel", false, 20)).transform.localRotation = Quaternion.Euler(0, 0, 90f);
        // yoga mats, balls, dumbbells
        foreach (var mx in new[] { 34.2f, 35.6f }) NoCol(RBox("YogaMat", gym, mx, y, 8.6f, mx + 0.7f, y + 0.02f, 10.6f, 0.005f, "HotPink", false));
        NoCol(Prim(PrimitiveType.Sphere, "GymBall", gym, new Vector3(24.3f, y + 0.33f, 13.9f), Vector3.one * 0.65f, "SoftPink"));
        NoCol(Prim(PrimitiveType.Sphere, "GymBall", gym, new Vector3(36.9f, y + 0.33f, 13.8f), Vector3.one * 0.65f, "Lilac"));
        RBox("DumbbellRack", gym, 29.2f, y, 5.8f, 31.6f, y + 0.8f, 6.3f, 0.03f, "White");
        for (int i = 0; i < 6; i++)
        {
            float x = 29.45f + i * 0.38f;
            foreach (var hy in new[] { 0.45f, 0.82f })
            {
                NoCol(Beam(gym, "Dumbbell", new Vector3(x - 0.12f, y + hy, 6.05f), new Vector3(x + 0.12f, y + hy, 6.05f), 0.04f, "Steel"));
                NoCol(Prim(PrimitiveType.Sphere, "Weight", gym, new Vector3(x - 0.13f, y + hy, 6.05f), Vector3.one * 0.1f, "HotPink"));
                NoCol(Prim(PrimitiveType.Sphere, "Weight", gym, new Vector3(x + 0.13f, y + hy, 6.05f), Vector3.one * 0.1f, "HotPink"));
            }
        }
        Plant(gym, new Vector3(37.4f, y, 10.3f), 1.1f);
        RoomLight(gym, new Vector3(30f, y + 3.7f, 10f), 12f, 5f);
        RoomLight(gym, new Vector3(35f, y + 3.7f, 10f), 8f, 3f);

        // ----- wardrobe for the gym (front right) -----
        var wr = Group("GymWardrobe", upper);
        for (int i = 0; i < 9; i++)
        {
            float z = 0.35f + i * 0.52f;
            RBox("Locker", wr, 28.72f, y, z, 29.3f, y + 2.1f, z + 0.5f, 0.02f, i % 2 == 0 ? "SoftPink" : "HotPink");
            NoCol(Box("LockerHandle", wr, 29.3f, y + 1.0f, z + 0.38f, 29.33f, y + 1.25f, z + 0.42f, "Gold"));
            NoCol(Box("LockerVent", wr, 29.3f, y + 1.7f, z + 0.12f, 29.31f, y + 1.9f, z + 0.38f, "Trim"));
        }
        RBox("WardrobeBench", wr, 31.0f, y, 2.5f, 36.0f, y + 0.45f, 3.0f, 0.08f, "HotPink");
        RBox("ShoeRack", wr, 30.2f, y, 0.2f, 37.6f, y + 0.6f, 0.6f, 0.03f, "White");
        for (int k = 0; k < 14; k++)
            NoCol(RBox("Sneaker", wr, 30.35f + k * 0.52f, y + 0.6f, 0.25f, 30.7f + k * 0.52f, y + 0.72f, 0.55f, 0.04f, "Cloth" + (1 + k % 4), false));
        Plant(wr, new Vector3(37.3f, y, 0.9f), 0.9f);
        RoomLight(wr, new Vector3(33f, y + 3.7f, 2.7f), 8f, 3f);
    }

    // =====================================================================
    // SPIRAL STAIR (used twice): "steps" steps around a centre c, turning "sweep" degrees from angle a0,
    // every step FloorY / steps high (0.1875 m). Railing on the outside from step railFrom to railTo
    // (no railing at the first and last steps, because that is where you walk on and off).
    // =====================================================================
    static void SpiralStair(Transform sp, Vector3 c, float rIn, float rOut, float a0, float sweep, int steps, int railFrom, int railTo, string balMat, string railMat)
    {
        float rise = FloorY / steps, da = sweep / steps;
        float width = da * Mathf.Deg2Rad * rOut + 0.12f;
        Mesh stepMesh = RoundedBoxMesh(new Vector3(rOut - rIn + 0.05f, 0.08f, width), 0.03f);
        Mesh carpet = RoundedBoxMesh(new Vector3(rOut - rIn - 0.5f, 0.012f, width - 0.2f), 0.005f);
        Vector3 prev = Vector3.zero; bool hasPrev = false;
        for (int i = 0; i < steps; i++)
        {
            float ang = a0 + da * (i + 0.5f);
            float rad = ang * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Cos(rad), 0, Mathf.Sin(rad));
            float top = (i + 1) * rise;
            var st = MeshObj("Step_" + i, sp, stepMesh, "White", 0, c + dir * ((rIn + rOut) / 2f) + Vector3.up * (top - 0.04f), Vector3.one, Quaternion.Euler(0, -ang, 0));
            st.AddComponent<BoxCollider>();
            NoCol(MeshObj("StepCarpet", sp, carpet, "Carpet", 0, c + dir * ((rIn + rOut) / 2f) + Vector3.up * (top + 0.006f), Vector3.one, Quaternion.Euler(0, -ang, 0)));
            if (i < railFrom || i > railTo) { hasPrev = false; continue; }
            Vector3 post = c + dir * (rOut - 0.06f) + Vector3.up * top;
            MeshObj("Baluster", sp, BalusterMesh(), balMat, 0, post, Vector3.one, Quaternion.identity);
            Vector3 railTop = post + Vector3.up * 0.95f;
            if (hasPrev) Beam(sp, "Handrail", prev, railTop, 0.08f, railMat);
            prev = railTop; hasPrev = true;
        }
    }

    // ROUND STAIRS IN THE TOWER: one full turn (350 degrees), 24 steps, on and off on the lobby side
    static void BuildTowerStair()
    {
        var sp = Group("TowerStairs");
        Vector3 c = TowerC;
        Lathe("Pole", sp, "TowerPole", new[] { new Vector2(0, 0), new Vector2(0.3f, 0), new Vector2(0.3f, 0.08f), new Vector2(0.2f, 0.14f), new Vector2(0.2f, FloorY + 1.0f), new Vector2(0.26f, FloorY + 1.06f), new Vector2(0, FloorY + 1.1f) }, c, Vector3.one, "White", true, 24);
        NoCol(Prim(PrimitiveType.Sphere, "PoleTop", sp, c + Vector3.up * (FloorY + 1.2f), Vector3.one * 0.3f, "Gold"));
        SpiralStair(sp, c, 0.22f, 2.25f, 190f, 350f, 24, 2, 21, "Gold", "Gold");
        // floor in the upstairs doorway, between the last step and the lobby balcony
        Box("TowerThreshold", sp, 22.85f, FloorY - 0.2f, 1.75f, 23.65f, FloorY, 3.75f, "Floor");
        // version 8: a small landing ("island") next to the top step, with a railing, so nobody can fall down
        SectorSlab(sp, "TowerTopLanding", c, TowerRIn - 0.02f, 180f, 222f, FloorY - 0.22f, FloorY, "Floor", true);
        RailLine(sp, c + Dir(222f) * 0.32f, c + Dir(222f) * (TowerRIn - 0.05f), FloorY);
        ArcBalustrade(sp, c, TowerRIn - 0.12f, 204f, 222f, FloorY, "Gold", "Gold");
        Chandelier(sp, new Vector3(c.x, TowerH - 0.1f, c.z), 0.8f, 3.4f);
        RoomLight(sp, new Vector3(c.x, 7f, c.z), 9f, 4f);
        RoomLight(sp, new Vector3(c.x, 2.5f, c.z), 6f, 2f);
    }

    // WHITE SPIRAL STAIR IN THE CLOSET (like the Barbie closet): one full turn around a white column.
    // Starts at the end of the pink carpet downstairs and arrives on the landing upstairs (x 35.5-37.4, z 18.4-20.3).
    static void BuildClosetStair()
    {
        var sp = Group("ClosetSpiralStair");
        Vector3 c = ClosetSC;
        Lathe("Column", sp, "ClosetColumn", new[] { new Vector2(0, 0), new Vector2(0.4f, 0), new Vector2(0.4f, 0.15f), new Vector2(0.27f, 0.28f), new Vector2(0.24f, LobbyH - 0.35f), new Vector2(0.36f, LobbyH - 0.2f), new Vector2(0.36f, LobbyH), new Vector2(0, LobbyH) }, c, Vector3.one, "White", false, 28);
        Cyl("ColumnCollider", sp, c.x, 0, c.z, 0.5f, LobbyH, "White").GetComponent<Renderer>().enabled = false;
        foreach (float yy in new[] { 1.2f, 2.6f, FloorY + 1.2f, FloorY + 2.6f })
            NoCol(Lathe("ColumnRing", sp, "ColumnRing", new[] { new Vector2(0, 0), new Vector2(0.27f, 0), new Vector2(0.27f, 0.06f), new Vector2(0, 0.06f) }, c + Vector3.up * yy, Vector3.one, "Gold", false, 28));
        SpiralStair(sp, c, 0.25f, 1.8f, -90f, 360f, 24, 2, 21, "White", "HotPink");
    }

    // =====================================================================
    // DOORS (AutoDoor opens them when you come close)
    // =====================================================================
    // v8 round 8: white L-shaped sectional in one piece, cushions leaning on the back (not floating)
    // long part on the kitchen wall (z = 12), short part on the lobby wall (x = 9)
    static void LivingSectional(Transform lr)
    {
        var s = Group("LSofa", lr);
        float xa = 2.2f, xb = 8.88f, za = 10.8f, zb = 11.88f;     // long part
        float sx = 7.8f, sz = 7.7f;                              // short part: x sx..xb, z sz..za
        RBox("Base", s, xa, 0.1f, za, xb, 0.42f, zb, 0.06f, "White");
        RBox("Base", s, sx, 0.1f, sz, xb, 0.42f, za + 0.05f, 0.06f, "White");
        RBox("Back", s, xa, 0.42f, zb - 0.3f, xb, 0.98f, zb, 0.08f, "White");
        RBox("Back", s, xb - 0.3f, 0.42f, sz, xb, 0.98f, zb - 0.3f, 0.08f, "White");
        RBox("Arm", s, xa, 0.42f, za, xa + 0.22f, 0.72f, zb - 0.3f, 0.08f, "White");
        RBox("Arm", s, sx, 0.42f, sz, xb - 0.3f, 0.72f, sz + 0.22f, 0.08f, "White");
        // seat cushions
        float x1 = xa + 0.22f, x2 = xb - 0.3f; int n = 8;
        for (int i = 0; i < n; i++)
            RBox("SeatCushion", s, x1 + (x2 - x1) * i / n + 0.015f, 0.42f, za + 0.03f, x1 + (x2 - x1) * (i + 1) / n - 0.015f, 0.57f, zb - 0.3f, 0.06f, "Trim", false);
        float z1 = sz + 0.22f, z2 = za + 0.03f; int m = 4;
        for (int i = 0; i < m; i++)
            RBox("SeatCushion", s, sx + 0.03f, 0.42f, z1 + (z2 - z1) * i / m + 0.015f, xb - 0.3f, 0.57f, z1 + (z2 - z1) * (i + 1) / m - 0.015f, 0.06f, "Trim", false);
        // back cushions
        for (int i = 0; i < n; i++)
            RBox("BackCushion", s, x1 + (x2 - x1) * i / n + 0.015f, 0.55f, zb - 0.5f, x1 + (x2 - x1) * (i + 1) / n - 0.015f, 0.96f, zb - 0.3f, 0.07f, "Trim", false);
        for (int i = 0; i < m; i++)
            RBox("BackCushion", s, xb - 0.5f, 0.55f, z1 + (z2 - z1) * i / m + 0.015f, xb - 0.3f, 0.96f, z1 + (z2 - z1) * (i + 1) / m - 0.015f, 0.07f, "Trim", false);
        // throw pillows leaning on the back cushions
        string[] cc = { "HotPink", "Lilac", "Cream", "HotPink", "SoftPink", "Lilac" };
        float[] px = { 2.75f, 3.55f, 4.6f, 5.5f, 6.5f, 7.6f };
        for (int i = 0; i < px.Length; i++)
        {
            var pl = Local(s, "Pillow", new Vector3(px[i], 0.58f, zb - 0.58f), 0f);
            pl.localRotation = Quaternion.Euler(-14f, (i % 2 == 0 ? 8f : -6f), 0);
            RBox("PillowBody", pl, -0.22f, 0f, -0.07f, 0.22f, 0.4f, 0.07f, 0.07f, cc[i], false);
        }
        foreach (var pz in new[] { 8.4f, 9.6f })
        {
            var pl = Local(s, "Pillow", new Vector3(xb - 0.58f, 0.58f, pz), -90f);
            pl.localRotation = Quaternion.Euler(-14f, -90f, 0);
            RBox("PillowBody", pl, -0.22f, 0f, -0.07f, 0.22f, 0.4f, 0.07f, 0.07f, pz < 9f ? "Lilac" : "SoftPink", false);
        }
        foreach (var lx in new[] { xa + 0.08f, xb - 0.08f }) foreach (var lz in new[] { za + 0.08f, zb - 0.08f })
            NoCol(Cyl("Leg", s, lx, 0, lz, 0.05f, 0.1f, "Gold"));
        foreach (var lx in new[] { sx + 0.08f, xb - 0.08f }) NoCol(Cyl("Leg", s, lx, 0, sz + 0.08f, 0.05f, 0.1f, "Gold"));
    }

    static void BuildDoors()
    {
        var g = Group("Doors");
        // style: 0 = white panel door, 1 = French door with square glass panes, 2 = pink front door
        DoubleDoor(g, "FrontDoor", true, LobbyZ0, LobbyCX - 1.3f, LobbyCX + 1.3f, 0f, 3.2f, 1f, 2, 4f);
        // version 8: the balcony doors open OUTWARD, so they do not block the balcony inside
        DoubleDoor(g, "BalconyDoor", true, LobbyZ0, LobbyCX - 1f, LobbyCX + 1f, FloorY, 2.6f, -1f, 1, 2.5f);
        DoubleDoor(upper, "BedroomBalconyDoor", true, 0f, 3.5f, 5.5f, FloorY, 2.6f, -1f, 1, 2.3f);
        DoubleDoor(g, "PatioDoor", false, 0f, 5f, 8f, 0f, 2.6f, 1f, 1, 3f);
        DoubleDoor(g, "PoolDoor", true, 24f, 15f, 17f, 0f, 2.6f, -1f, 1, 3f);
        DoubleDoor(g, "WCDoor", true, 5.5f, 30.5f, 32.1f, 0f, 2.4f, -1f, 0, 2.2f);
        DoubleDoor(g, "HallDoor", true, 5.5f, 34.8f, 36.6f, 0f, 2.4f, -1f, 0, 2.5f);
        DoubleDoor(g, "GarageEntryDoor", true, -13f, 34.8f, 36.8f, 0f, 2.4f, -1f, 0, 2.8f);
        DoubleDoor(upper, "BedroomDoor", false, 9f, 4f, 6f, FloorY, 2.4f, -1f, 0, 2.8f);
        DoubleDoor(upper, "BathDoor_Bedroom", true, 15f, 3.3f, 5.3f, FloorY, 2.4f, 1f, 0, 2.8f);
        DoubleDoor(upper, "BathDoor_Glam", false, 9f, 18.1f, 20.1f, FloorY, 2.4f, 1f, 0, 2.8f);
        DoubleDoor(upper, "ClosetDoor_Upper", false, 23f, 19f, 21f, FloorY, 2.4f, 1f, 0, 2.8f);
        DoubleDoor(upper, "GymDoor", false, 23f, 8.9f, 10.9f, FloorY, 2.4f, 1f, 0, 2.8f);
        DoubleDoor(upper, "WardrobeDoor", true, 5.5f, 32.5f, 34.5f, FloorY, 2.4f, -1f, 0, 2.8f);
        // version 8 round 7: glass doors (style 1) in the arches of the living room, kitchen, dining room, library and glam room
        DoubleDoor(g, "LivingDoor", false, 9f, 4.4f, 7.2f, 0f, 2.4f, -1f, 1, 2.8f);
        DoubleDoor(g, "KitchenDoor", false, 9f, 12.4f, 14.4f, 0f, 2.4f, -1f, 1, 2.5f);
        DoubleDoor(g, "DiningDoor_Kitchen", false, 9f, 18.6f, 20.6f, 0f, 2.4f, -1f, 1, 2.5f);
        DoubleDoor(g, "DiningDoor_Lobby", true, 15f, LobbyCX - 1.2f, LobbyCX + 1.2f, 0f, 2.5f, 1f, 1, 2.8f);
        DoubleDoor(g, "LibraryDoor", false, 23f, 8.8f, 11.6f, 0f, 2.4f, -1f, 1, 2.8f);
        DoubleDoor(upper, "GlamDoor", true, 15f, LobbyCX - 1.2f, LobbyCX + 1.2f, FloorY, 2.4f, 1f, 1, 2.8f);
    }
}
