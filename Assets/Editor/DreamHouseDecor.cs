// Riri's Dream House - version 8
// File 5 of 5: new things for version 8 (all made from the same small helpers as before):
//   - the kitchen exactly like the Sims picture (pink cabinets, white hood with a pot rack, glass cabinets,
//     tall pink fridge and ovens, white oval island with four pink stools)
//   - living room extras: white grand piano, small tea table, lamps and decoration
//   - fireplace, floor lamps and railings (used in the library and the tower)
//   - the garage inside: cars, golf cart, bicycles, workbench, shelves, surfboards, neon heart
//   - paintings all around the house (5 kinds of pictures)
//   - chairs for the fashion show in the lobby (Riri > Toggle Fashion Show Chairs)
//   - a path from the front to the back yard with rose arches and lamp posts
//   - a stage with a DJ booth in the back yard (like in the Sims pool picture)
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public static partial class DreamHouseBuilder
{
    static readonly Vector2[] UnitDiscProfile = { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) };

    // =====================================================================
    // KITCHEN like the Sims picture
    // =====================================================================
    static void BuildKitchen()
    {
        var k = Group("Kitchen");
        float zb = 23.82f;
        // ---- back wall: cooking wall in the middle ----
        Cabinets(k, 0.82f, 23.2f, 3.9f, zb, Vector3.back);
        Cabinets(k, 5.1f, 23.2f, 8.18f, zb, Vector3.back);
        foreach (var seg in new[] { new Vector2(0.82f, 3.9f), new Vector2(5.1f, 8.18f) })
        {
            // white panels with a gold diamond pattern on every door (like the white fronts in the picture)
            int n = Mathf.Max(1, Mathf.RoundToInt((seg.y - seg.x) / 0.6f));
            float w = (seg.y - seg.x) / n;
            for (int i = 0; i < n; i++)
            {
                float cx = seg.x + w * (i + 0.5f);
                NoCol(Box("DoorPanel", k, cx - w / 2 + 0.09f, 0.18f, 23.165f, cx + w / 2 - 0.09f, 0.72f, 23.175f, "White"));
                NoCol(Beam(k, "Lattice", new Vector3(cx - w / 2 + 0.13f, 0.22f, 23.16f), new Vector3(cx + w / 2 - 0.13f, 0.68f, 23.16f), 0.022f, "Gold"));
                NoCol(Beam(k, "Lattice", new Vector3(cx + w / 2 - 0.13f, 0.22f, 23.16f), new Vector3(cx - w / 2 + 0.13f, 0.68f, 23.16f), 0.022f, "Gold"));
            }
        }
        RBox("Range", k, 3.92f, 0, 23.2f, 5.08f, 0.9f, zb, 0.03f, "Steel");
        NoCol(Box("RangeTop", k, 3.92f, 0.9f, 23.2f, 5.08f, 0.94f, zb, "Dark"));
        NoCol(Box("OvenGlass", k, 4.05f, 0.2f, 23.18f, 4.95f, 0.7f, 23.2f, "Dark"));
        NoCol(Box("OvenHandle", k, 4.1f, 0.75f, 23.14f, 4.9f, 0.78f, 23.17f, "Gold"));
        foreach (var bx in new[] { 4.2f, 4.8f }) foreach (var bz in new[] { 23.4f, 23.65f })
                NoCol(Cyl("Burner", k, bx, 0.94f, bz, 0.18f, 0.01f, "Steel"));
        // big white hood with gold trim
        RBox("Hood", k, 3.55f, 1.75f, 23.0f, 5.45f, 2.0f, zb, 0.05f, "White", false);
        RBox("HoodUpper", k, 3.85f, 1.98f, 23.25f, 5.15f, 2.3f, zb, 0.05f, "White", false);
        RBox("HoodChimney", k, 4.15f, 2.28f, 23.35f, 4.85f, FloorY - 0.25f, zb, 0.03f, "White", false);
        NoCol(Box("HoodTrim", k, 3.55f, 1.75f, 22.98f, 5.45f, 1.8f, 23.0f, "Gold"));
        NoCol(Prim(PrimitiveType.Sphere, "HoodCrest", k, new Vector3(4.5f, 2.15f, 23.22f), new Vector3(0.18f, 0.18f, 0.05f), "Gold"));
        // gold rail on the hood with hanging copper-pink pans and utensils
        NoCol(Beam(k, "UtensilRail", new Vector3(3.7f, 1.62f, 22.93f), new Vector3(5.3f, 1.62f, 22.93f), 0.03f, "Gold"));
        string[] potMat = { "HotPink", "Steel", "Gold", "Steel", "HotPink" };
        for (int i = 0; i < 5; i++)
        {
            float px = 3.85f + i * 0.32f;
            NoCol(Beam(k, "Hook", new Vector3(px, 1.62f, 22.93f), new Vector3(px, 1.5f, 22.93f), 0.012f, "Gold"));
            if (i % 2 == 0) NoCol(Lathe("Pan", k, "HangingPan", new[] { new Vector2(0, 0), new Vector2(0.11f, 0), new Vector2(0.12f, 0.04f), new Vector2(0, 0.03f) }, new Vector3(px, 1.38f, 22.88f), Vector3.one, potMat[i], false, 16)).transform.localRotation = Quaternion.Euler(90f, 0, 0);
            else NoCol(Beam(k, "Ladle", new Vector3(px, 1.5f, 22.93f), new Vector3(px, 1.22f, 22.93f), 0.025f, potMat[i]));
        }
        // pink upper cabinets with lit glass doors on both sides of the hood
        KitchenUpper(k, 0.9f, 3.45f, 1.6f, 2.75f, zb);
        KitchenUpper(k, 5.55f, 8.1f, 1.6f, 2.75f, zb);
        NoCol(Box("Backsplash", k, 0.82f, 0.95f, 23.79f, 8.18f, 1.6f, zb, "White"));
        for (float bx = 0.95f; bx < 8.1f; bx += 0.3f)
            NoCol(Box("BacksplashTile", k, bx, 1.2f, 23.785f, bx + 0.15f, 1.35f, 23.79f, "SoftPink"));
        CandleSconce(k, new Vector3(2.15f, 3.25f, zb), Vector3.back);
        CandleSconce(k, new Vector3(6.85f, 3.25f, zb), Vector3.back);

        // ---- left wall: counter under the windows, sink, pink curtains ----
        Cabinets(k, 0.18f, 12.6f, 0.81f, 23.2f, Vector3.right);
        NoCol(Box("Sink", k, 0.25f, 0.9f, 14.5f, 0.72f, 0.951f, 15.5f, "Steel"));
        NoCol(Cyl("Tap", k, 0.24f, 0.95f, 15f, 0.05f, 0.35f, "Gold"));
        NoCol(Beam(k, "Spout", new Vector3(0.24f, 1.3f, 15f), new Vector3(0.48f, 1.25f, 15f), 0.04f, "Gold"));
        foreach (float wzc in new[] { 15f, 21f }) SoftCurtains(k, 0.2f, wzc, 1.0f, 3.75f, Vector3.right);
        // white panels with a gold diamond on the doors of the long counter too (same as the back wall)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt((23.2f - 12.6f) / 0.6f));
            float w = (23.2f - 12.6f) / n;
            for (int i = 0; i < n; i++)
            {
                float cz = 12.6f + w * (i + 0.5f);
                NoCol(Box("DoorPanel", k, 0.825f, 0.18f, cz - w / 2 + 0.09f, 0.835f, 0.72f, cz + w / 2 - 0.09f, "White"));
                NoCol(Beam(k, "Lattice", new Vector3(0.84f, 0.22f, cz - w / 2 + 0.13f), new Vector3(0.84f, 0.68f, cz + w / 2 - 0.13f), 0.022f, "Gold"));
                NoCol(Beam(k, "Lattice", new Vector3(0.84f, 0.22f, cz + w / 2 - 0.13f), new Vector3(0.84f, 0.68f, cz - w / 2 + 0.13f), 0.022f, "Gold"));
            }
        }
        foreach (var seg in new[] { new Vector2(12.6f, 14.2f), new Vector2(15.8f, 20.2f), new Vector2(21.8f, 23.2f) })
        {
            NoCol(Box("Backsplash", k, 0.175f, 0.95f, seg.x, 0.19f, 1.55f, seg.y, "White"));
            NoCol(Box("BacksplashLine", k, 0.175f, 1.25f, seg.x, 0.195f, 1.29f, seg.y, "Gold"));
        }
        // open white shelves with dishes between the windows, gold clock above
        foreach (float sy in new[] { 1.75f, 2.3f })
        {
            RBox("OpenShelf", k, 0.18f, sy, 16.4f, 0.48f, sy + 0.05f, 19.6f, 0.01f, "White", false);
            for (int i = 0; i < 6; i++)
            {
                float sz = 16.65f + i * 0.5f;
                if (i % 3 == 1) NoCol(Lathe("Jar", k, "Jar", new[] { new Vector2(0, 0), new Vector2(0.07f, 0), new Vector2(0.07f, 0.18f), new Vector2(0.05f, 0.2f), new Vector2(0, 0.21f) }, new Vector3(0.33f, sy + 0.05f, sz), Vector3.one, "Glass", false, 12));
                else NoCol(Lathe("ShelfPlate", k, "UnitDisc", UnitDiscProfile, new Vector3(0.24f, sy + 0.2f, sz), new Vector3(0.15f, 0.02f, 0.15f), i % 2 == 0 ? "SoftPink" : "White", false, 20)).transform.localRotation = Quaternion.Euler(0, 0, 80f);
            }
        }
        Clock(k, new Vector3(0.18f, 3.05f, 18.0f), Vector3.right);
        CakeStand(k, new Vector3(0.5f, 0.95f, 13.5f));
        RBox("CoffeeMachine", k, 0.25f, 0.95f, 22.3f, 0.6f, 1.38f, 22.75f, 0.05f, "HotPink", false);
        NoCol(Cyl("CoffeeCup", k, 0.5f, 1.0f, 22.52f, 0.08f, 0.08f, "White"));
        Vase(k, new Vector3(0.5f, 0.95f, 16.2f));
        RBox("Toaster", k, 0.3f, 0.95f, 17.2f, 0.62f, 1.18f, 17.55f, 0.05f, "HotPink", false);
        RBox("Mixer", k, 0.3f, 0.95f, 18.6f, 0.6f, 1.3f, 18.85f, 0.06f, "SoftPink", false);
        NoCol(Lathe("Kettle", k, "Kettle", new[] { new Vector2(0, 0), new Vector2(0.12f, 0), new Vector2(0.13f, 0.15f), new Vector2(0.07f, 0.25f), new Vector2(0, 0.27f) }, new Vector3(0.48f, 0.95f, 19.8f), Vector3.one, "Gold", false, 16));
        for (int i = 0; i < 3; i++)
            NoCol(Lathe("Jar", k, "Jar", new[] { new Vector2(0, 0), new Vector2(0.07f, 0), new Vector2(0.07f, 0.18f), new Vector2(0.05f, 0.2f), new Vector2(0, 0.21f) }, new Vector3(0.45f, 0.95f, 12.95f + i * 0.2f), Vector3.one * (1f - i * 0.12f), "Glass", false, 12));
        Plant(k, new Vector3(0.48f, 0.95f, 22.85f), 0.4f);

        // ---- right wall: tall pink fridge and ovens between the doors, pantry at the back ----
        RBox("TallUnit", k, 8.25f, 0, 14.7f, 8.9f, 2.6f, 18.3f, 0.03f, "SoftPink");
        NoCol(Box("TallUnitCrown", k, 8.2f, 2.6f, 14.65f, 8.9f, 2.7f, 18.35f, "Gold"));
        foreach (float oy in new[] { 0.9f, 1.6f })
        {
            NoCol(Box("Oven", k, 8.23f, oy, 14.85f, 8.25f, oy + 0.55f, 15.85f, "Dark"));
            NoCol(Box("OvenHandle", k, 8.19f, oy + 0.48f, 14.95f, 8.22f, oy + 0.51f, 15.75f, "Gold"));
        }
        NoCol(Box("FridgeSplit", k, 8.23f, 0.05f, 17.14f, 8.25f, 2.55f, 17.16f, "HotPink"));
        NoCol(Box("FridgeHandle", k, 8.17f, 0.9f, 16.95f, 8.22f, 1.7f, 17.0f, "Gold"));
        NoCol(Box("FridgeHandle", k, 8.17f, 0.9f, 17.3f, 8.22f, 1.7f, 17.35f, "Gold"));
        RBox("Pantry", k, 8.25f, 0, 20.95f, 8.9f, 2.6f, 23.2f, 0.03f, "SoftPink");
        NoCol(Box("PantryCrown", k, 8.2f, 2.6f, 20.9f, 8.9f, 2.7f, 23.25f, "Gold"));
        NoCol(Box("Microwave", k, 8.23f, 1.3f, 21.3f, 8.25f, 1.7f, 22.0f, "Dark"));
        NoCol(Box("PantrySplit", k, 8.23f, 0.05f, 22.07f, 8.25f, 2.55f, 22.09f, "HotPink"));
        NoCol(Prim(PrimitiveType.Sphere, "Knob", k, new Vector3(8.2f, 1.0f, 21.95f), Vector3.one * 0.06f, "Gold"));
        NoCol(Prim(PrimitiveType.Sphere, "Knob", k, new Vector3(8.2f, 1.0f, 22.2f), Vector3.one * 0.06f, "Gold"));

        // ---- white oval island on a pink base, four pink stools on one side ----
        Vector3 ic = new Vector3(4.5f, 0, 18.4f);
        Lathe("IslandBase", k, "UnitDisc", UnitDiscProfile, ic, new Vector3(1.75f, 0.88f, 0.72f), "SoftPink", true, 48);
        Lathe("IslandTop", k, "UnitDisc", UnitDiscProfile, ic + Vector3.up * 0.88f, new Vector3(2.05f, 0.07f, 0.95f), "White", false, 48);
        NoCol(Lathe("IslandTrim", k, "UnitDisc", UnitDiscProfile, ic + Vector3.up * 0.84f, new Vector3(1.8f, 0.04f, 0.76f), "Gold", false, 48));
        for (int i = 0; i < 4; i++)
        {
            float sx = 3.0f + i * 1.0f, sz = 17.05f;
            NoCol(Cyl("StoolLeg", k, sx, 0, sz, 0.06f, 0.66f, "Gold"));
            NoCol(Cyl("StoolFoot", k, sx, 0, sz, 0.36f, 0.03f, "Gold"));
            Lathe("StoolSeat", k, "StoolSeat", new[] { new Vector2(0, 0), new Vector2(0.2f, 0), new Vector2(0.22f, 0.06f), new Vector2(0.19f, 0.11f), new Vector2(0, 0.12f) }, new Vector3(sx, 0.64f, sz), Vector3.one, "HotPink");
            RBox("StoolBack", k, sx - 0.18f, 0.75f, sz - 0.25f, sx + 0.18f, 1.05f, sz - 0.2f, 0.03f, "HotPink", false);
        }
        // fruit bowl and flowers on the island
        NoCol(Lathe("FruitBowl", k, "Bowl", new[] { new Vector2(0, 0), new Vector2(0.08f, 0), new Vector2(0.2f, 0.1f), new Vector2(0.18f, 0.11f), new Vector2(0, 0.03f) }, ic + new Vector3(-0.5f, 0.95f, 0), Vector3.one, "Gold", false, 20));
        string[] fruit = { "Plant2", "Flower1", "Flower3", "Plant2", "Flower1" };
        for (int i = 0; i < 5; i++)
            NoCol(Prim(PrimitiveType.Sphere, "Fruit", k, ic + new Vector3(-0.5f + (i - 2) * 0.06f, 1.03f + (i % 2) * 0.04f, (i % 2) * 0.05f - 0.02f), Vector3.one * 0.09f, fruit[i]));
        Vase(k, ic + new Vector3(0.7f, 0.95f, 0.1f));
        Chandelier(k, new Vector3(4.5f, FloorY - 0.25f, 18.4f), 0.6f, 1.3f);
        foreach (float px in new[] { 2.6f, 6.4f }) Pendant(k, new Vector3(px, FloorY - 0.25f, 18.4f), 1.2f);
        FloorQuad("KitchenChecker", k, 0.18f, 12.1f, 8.9f, 23.82f, 0.004f, "CheckerTex", 1f);
        RoomLight(k, new Vector3(4.5f, 3.8f, 18f), 11f, 4f);
    }

    // gold wall candle holder with three candles
    static void CandleSconce(Transform p, Vector3 wallPos, Vector3 facing)
    {
        var s = Local(p, "CandleSconce", wallPos, 0f);
        s.localRotation = Quaternion.LookRotation(facing);
        RBox("Plate", s, -0.08f, -0.18f, 0, 0.08f, 0.18f, 0.03f, 0.02f, "Gold", false);
        NoCol(Beam(s, "Arm", new Vector3(0, -0.05f, 0.02f), new Vector3(0, -0.05f, 0.18f), 0.03f, "Gold"));
        NoCol(Beam(s, "Arm", new Vector3(-0.2f, -0.05f, 0.16f), new Vector3(0.2f, -0.05f, 0.16f), 0.03f, "Gold"));
        foreach (float x in new[] { -0.2f, 0f, 0.2f })
        {
            NoCol(Cyl("Candle", s, x, -0.04f, 0.16f, 0.05f, 0.18f, "White"));
            NoCol(Prim(PrimitiveType.Sphere, "Flame", s, new Vector3(x, 0.19f, 0.16f), new Vector3(0.03f, 0.06f, 0.03f), "Flame"));
        }
    }

    // small white vase with pink roses
    static void Vase(Transform p, Vector3 pos)
    {
        NoCol(Lathe("Vase", p, "Vase", new[] { new Vector2(0, 0), new Vector2(0.04f, 0), new Vector2(0.06f, 0.08f), new Vector2(0.03f, 0.16f), new Vector2(0, 0.16f) }, pos, Vector3.one * 1.3f, "White", false, 12));
        for (int i = 0; i < 5; i++)
            NoCol(Prim(PrimitiveType.Sphere, "Rose", p, pos + new Vector3((i - 2) * 0.045f, 0.26f + (i % 2) * 0.04f, (i % 3 - 1) * 0.03f), Vector3.one * 0.07f, i % 2 == 0 ? "Flower1" : "Flower2"));
    }

    // =====================================================================
    // LIVING ROOM extras: white grand piano, small tea table, lamps and decoration
    // =====================================================================
    static void BuildLivingExtras()
    {
        var lr = Group("LivingRoomExtras");
        Piano(lr, new Vector3(6.15f, 0, 2.6f), 90f);
        // small round tea table with two pink chairs, roses and a teapot
        Lathe("TeaTable", lr, "UnitDisc", UnitDiscProfile, new Vector3(2.4f, 0.7f, 8.9f), new Vector3(0.42f, 0.04f, 0.42f), "White");
        NoCol(Cyl("TeaTableLeg", lr, 2.4f, 0, 8.9f, 0.08f, 0.7f, "Gold"));
        NoCol(Lathe("TeaTableFoot", lr, "UnitDisc", UnitDiscProfile, new Vector3(2.4f, 0, 8.9f), new Vector3(0.22f, 0.03f, 0.22f), "Gold", false, 20));
        Chair(lr, new Vector3(1.72f, 0, 8.9f), 90f, "HotPink");
        Chair(lr, new Vector3(3.08f, 0, 8.9f), -90f, "HotPink");
        Vase(lr, new Vector3(2.4f, 0.74f, 8.9f));
        NoCol(Lathe("Teapot", lr, "Kettle", new[] { new Vector2(0, 0), new Vector2(0.12f, 0), new Vector2(0.13f, 0.15f), new Vector2(0.07f, 0.25f), new Vector2(0, 0.27f) }, new Vector3(2.6f, 0.74f, 9.1f), Vector3.one * 0.6f, "SoftPink", false, 16));
        // lamps, sconces and flowers
        FloorLamp(lr, new Vector3(1.0f, 0, 4.3f));
        CandleSconce(lr, new Vector3(6.25f, 2.35f, 0.18f), Vector3.forward);
        CandleSconce(lr, new Vector3(8.55f, 2.35f, 0.18f), Vector3.forward);
        Vase(lr, new Vector3(5.0f, 0.45f, 8.45f));
        Lathe("Pouf", lr, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(6.6f, 0, 6.4f), Vector3.one * 0.85f, "Lilac");
    }

    // white grand piano. Local: keyboard along x at z = 0 (you sit at -z), body towards +z
    static void Piano(Transform p, Vector3 pos, float rotY)
    {
        var pi = Local(p, "GrandPiano", pos, rotY);
        RBox("PianoBody", pi, -0.75f, 0.62f, 0f, 0.75f, 0.98f, 1.05f, 0.04f, "White", false);
        Lathe("PianoTail", pi, "UnitDisc", UnitDiscProfile, new Vector3(0, 0.62f, 1.05f), new Vector3(0.75f, 0.36f, 0.9f), "White", false, 40);
        NoCol(Lathe("PianoGoldLine", pi, "UnitDisc", UnitDiscProfile, new Vector3(0, 0.62f, 1.05f), new Vector3(0.765f, 0.03f, 0.915f), "Gold", false, 40));
        NoCol(Box("PianoGoldLine", pi, -0.765f, 0.62f, 0f, 0.765f, 0.65f, 1.05f, "Gold"));
        Blocker(pi, -0.78f, 0, -0.32f, 0.78f, 1.0f, 1.96f);
        // open lid on a gold stick
        var lid = Local(pi, "Lid", new Vector3(0.75f, 0.99f, 0), 0f);
        lid.localRotation = Quaternion.Euler(0, 0, -38f);
        NoCol(Box("LidFront", lid, -1.5f, 0, 0.02f, 0f, 0.025f, 1.05f, "White"));
        NoCol(Lathe("LidTail", lid, "UnitDisc", UnitDiscProfile, new Vector3(-0.75f, 0, 1.05f), new Vector3(0.75f, 0.025f, 0.9f), "White", false, 40));
        NoCol(Beam(pi, "LidStick", new Vector3(-0.2f, 0.98f, 1.0f), new Vector3(-0.2f, 1.72f, 1.0f), 0.025f, "Gold"));
        // keyboard: white keys with black keys in groups of 2 and 3
        RBox("KeyBed", pi, -0.75f, 0.6f, -0.3f, 0.75f, 0.72f, 0.02f, 0.02f, "White", false);
        NoCol(Box("WhiteKeys", pi, -0.7f, 0.72f, -0.28f, 0.7f, 0.75f, -0.02f, "Trim"));
        int whites = 36; float ww = 1.4f / whites;
        for (int i = 0; i < whites - 1; i++)
        {
            NoCol(Box("KeyGap", pi, -0.7f + (i + 1) * ww - 0.002f, 0.75f, -0.28f, -0.7f + (i + 1) * ww + 0.002f, 0.751f, -0.02f, "Stone"));
            int m = i % 7;
            if (m == 0 || m == 1 || m == 3 || m == 4 || m == 5)
                NoCol(Box("BlackKey", pi, -0.7f + (i + 1) * ww - 0.011f, 0.75f, -0.13f, -0.7f + (i + 1) * ww + 0.011f, 0.78f, -0.02f, "Dark"));
        }
        NoCol(Box("Fallboard", pi, -0.72f, 0.75f, 0.0f, 0.72f, 0.92f, 0.04f, "White"));
        var stand = Local(pi, "MusicStand", new Vector3(0, 0.98f, 0.12f), 0f);
        stand.localRotation = Quaternion.Euler(-15f, 0, 0);
        NoCol(Box("Stand", stand, -0.35f, 0, -0.01f, 0.35f, 0.3f, 0.01f, "White"));
        NoCol(Box("Music", stand, -0.25f, 0.05f, -0.02f, 0.25f, 0.27f, -0.01f, "Cream"));
        foreach (var lp in new[] { new Vector3(-0.62f, 0, 0.12f), new Vector3(0.62f, 0, 0.12f), new Vector3(0, 0, 1.75f) })
            NoCol(Cyl("PianoLeg", pi, lp.x, 0, lp.z, 0.12f, 0.62f, "Gold"));
        NoCol(Box("PedalLyre", pi, -0.08f, 0, 0.28f, 0.08f, 0.4f, 0.32f, "Gold"));
        // bench
        RBox("PianoBench", pi, -0.45f, 0.42f, -0.95f, 0.45f, 0.52f, -0.6f, 0.05f, "SoftPink");
        foreach (var bx in new[] { -0.4f, 0.4f }) foreach (var bz in new[] { -0.9f, -0.65f })
                NoCol(Cyl("BenchLeg", pi, bx, 0, bz, 0.04f, 0.42f, "Gold"));
    }

    static void FloorLamp(Transform p, Vector3 pos)
    {
        NoCol(Lathe("LampFoot", p, "UnitDisc", UnitDiscProfile, pos, new Vector3(0.18f, 0.03f, 0.18f), "Gold", false, 20));
        Cyl("LampPole", p, pos.x, pos.y, pos.z, 0.05f, 1.55f, "Gold");
        NoCol(Lathe("LampShade", p, "FloorShade", new[] { new Vector2(0, 0), new Vector2(0.28f, 0), new Vector2(0.18f, 0.35f), new Vector2(0, 0.35f) }, pos + Vector3.up * 1.45f, Vector3.one, "Bulb", false, 20));
    }

    // straight railing from a to b (balusters every 0.25 m and a handrail you cannot walk through)
    static void RailLine(Transform p, Vector3 a, Vector3 b, float y, string rail = "Gold", string bal = "Gold")
    {
        a.y = y; b.y = y;
        int n = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(a, b) / 0.25f));
        for (int i = 0; i <= n; i++)
            MeshObj("Baluster", p, BalusterMesh(), bal, 0, Vector3.Lerp(a, b, (float)i / n), Vector3.one, Quaternion.identity);
        Beam(p, "Handrail", a + Vector3.up * 0.99f, b + Vector3.up * 0.99f, 0.1f, rail);
        Blocker(p, Mathf.Min(a.x, b.x) - 0.05f, y, Mathf.Min(a.z, b.z) - 0.05f, Mathf.Max(a.x, b.x) + 0.05f, y + 1.0f, Mathf.Max(a.z, b.z) + 0.05f);
    }

    // white marble fireplace on a wall facing -x (wall face at xWall), with fire, mantel and candles
    static void Fireplace(Transform p, float xWall, float zc)
    {
        float x0 = xWall;
        RBox("FireplaceSurround", p, x0 - 0.45f, 0, zc - 1.2f, x0, 1.35f, zc + 1.2f, 0.03f, "White");
        NoCol(Box("FireOpening", p, x0 - 0.46f, 0.12f, zc - 0.55f, x0 - 0.1f, 0.85f, zc + 0.55f, "Dark"));
        NoCol(Box("OpeningGold", p, x0 - 0.47f, 0.85f, zc - 0.6f, x0 - 0.44f, 0.9f, zc + 0.6f, "Gold"));
        RBox("Mantel", p, x0 - 0.62f, 1.35f, zc - 1.35f, x0, 1.47f, zc + 1.35f, 0.02f, "White");
        NoCol(Box("MantelGold", p, x0 - 0.63f, 1.32f, zc - 1.36f, x0 - 0.6f, 1.36f, zc + 1.36f, "Gold"));
        RBox("Hearth", p, x0 - 0.95f, 0, zc - 1.3f, x0, 0.06f, zc + 1.3f, 0.02f, "SoftPink");
        NoCol(Beam(p, "Log", new Vector3(x0 - 0.6f, 0.16f, zc - 0.35f), new Vector3(x0 - 0.6f, 0.16f, zc + 0.35f), 0.12f, "Trunk"));
        NoCol(Beam(p, "Log", new Vector3(x0 - 0.65f, 0.27f, zc - 0.25f), new Vector3(x0 - 0.55f, 0.27f, zc + 0.3f), 0.1f, "Trunk"));
        for (int i = 0; i < 5; i++)
            NoCol(Prim(PrimitiveType.Sphere, "Fire", p, new Vector3(x0 - 0.6f, 0.38f + (i % 2) * 0.08f, zc - 0.3f + i * 0.15f), new Vector3(0.12f, 0.3f + (i % 3) * 0.08f, 0.12f), "Flame"));
        for (int i = 0; i < 3; i++)
        {
            NoCol(Cyl("MantelCandle", p, x0 - 0.3f, 1.47f, zc - 1.0f + i * 0.12f, 0.07f, 0.18f + i * 0.06f, "White"));
            NoCol(Prim(PrimitiveType.Sphere, "Flame", p, new Vector3(x0 - 0.3f, 1.7f + i * 0.06f, zc - 1.0f + i * 0.12f), new Vector3(0.03f, 0.06f, 0.03f), "Flame"));
        }
        Vase(p, new Vector3(x0 - 0.3f, 1.47f, zc + 0.95f));
        var fire = new GameObject("FireLight");
        fire.transform.SetParent(p, false); fire.transform.localPosition = new Vector3(x0 - 0.9f, 0.6f, zc);
        var l = fire.AddComponent<Light>(); l.type = LightType.Point; l.range = 5f; l.intensity = 2.5f; l.color = new Color(1f, 0.62f, 0.35f);
    }

    // =====================================================================
    // GARAGE INSIDE
    // =====================================================================
    static void BuildGarageInside()
    {
        var g = Group("GarageInside");
        float xe = 38f - Ext / 2f, zf = -32f + Ext / 2f, zn = -13f - Ext / 2f;
        // white lines between the three parking places
        foreach (float lz in new[] { -25.5f, -19.5f }) NoCol(Box("ParkingLine", g, 26.2f, 0.002f, lz - 0.06f, 33.8f, 0.006f, lz + 0.06f, "White"));
        // two cars and a golf cart, two pink bicycles
        Car(g, new Vector3(30.0f, 0, -28.6f), -90f, "HotPink");
        Car(g, new Vector3(30.0f, 0, -16.4f), -90f, "Lilac");
        GolfCart(g, new Vector3(28.8f, 0, -22.5f), -90f);
        Bicycle(g, new Vector3(32.9f, 0, -23.5f), 90f, "HotPink");
        Bicycle(g, new Vector3(32.9f, 0, -21.5f), 90f, "Lilac");
        // east wall: workbench, pegboard with tools, shelves with storage boxes, tyres, surfboards
        Cabinets(g, 37.15f, -27.2f, xe, -24.0f, Vector3.left);
        NoCol(Box("Pegboard", g, xe - 0.02f, 1.2f, -27.1f, xe, 2.5f, -24.1f, "Cream"));
        string[] toolMat = { "Steel", "HotPink", "Dark", "Steel", "HotPink", "Dark", "Steel" };
        for (int i = 0; i < 7; i++)
        {
            float tz = -26.8f + i * 0.42f;
            NoCol(Beam(g, "Tool", new Vector3(xe - 0.04f, 1.45f, tz), new Vector3(xe - 0.04f, 1.95f + (i % 2) * 0.2f, tz), 0.05f, toolMat[i]));
            NoCol(Box("ToolHead", g, xe - 0.07f, 1.95f + (i % 2) * 0.2f, tz - 0.07f, xe - 0.02f, 2.05f + (i % 2) * 0.2f, tz + 0.07f, toolMat[(i + 2) % 7]));
        }
        RBox("Toolbox", g, 37.3f, 0.95f, -26.6f, 37.7f, 1.2f, -26.0f, 0.03f, "HotPink", false);
        StorageShelf(g, xe, -31.6f, -28.2f);
        for (int i = 0; i < 3; i++)
            Lathe("Tyre", g, "Tyre", new[] { new Vector2(0.18f, 0), new Vector2(0.34f, 0), new Vector2(0.36f, 0.12f), new Vector2(0.34f, 0.24f), new Vector2(0.18f, 0.24f), new Vector2(0.18f, 0) }, new Vector3(37.35f, i * 0.24f, -21.8f), Vector3.one, "Dark", i == 0, 20);
        foreach (var sb in new[] { new Vector3(37.55f, 1.1f, -19.6f), new Vector3(37.55f, 1.1f, -18.8f) })
        {
            var board = NoCol(Prim(PrimitiveType.Sphere, "Surfboard", g, sb, new Vector3(0.55f, 2.2f, 0.08f), sb.z < -19f ? "HotPink" : "White"));
            board.transform.localRotation = Quaternion.Euler(0, 90f, -8f);
        }
        NeonHeart(g, new Vector3(xe - 0.03f, 3.0f, -17.0f), Vector3.left, 0.9f);
        // front wall: tall pink cupboards; north wall: shelves with boxes
        for (int i = 0; i < 5; i++)
        {
            float x = 26.4f + i * 1.45f;
            RBox("Cupboard", g, x, 0, zf, x + 1.4f, 2.3f, zf + 0.6f, 0.03f, "SoftPink");
            NoCol(Box("CupboardSplit", g, x + 0.69f, 0.05f, zf + 0.6f, x + 0.71f, 2.25f, zf + 0.62f, "HotPink"));
            NoCol(Prim(PrimitiveType.Sphere, "Knob", g, new Vector3(x + 0.6f, 1.1f, zf + 0.63f), Vector3.one * 0.06f, "Gold"));
            NoCol(Prim(PrimitiveType.Sphere, "Knob", g, new Vector3(x + 0.8f, 1.1f, zf + 0.63f), Vector3.one * 0.06f, "Gold"));
        }
        var ns = Local(g, "NorthShelves", new Vector3(26.3f, 0, zn), 0f);
        for (int s = 0; s < 3; s++)
        {
            float y = 0.5f + s * 0.7f;
            NoCol(Box("Shelf", ns, 0, y, -0.45f, 7.2f, y + 0.04f, 0, "White"));
            for (int b = 0; b < 6; b++)
                NoCol(RBox("StorageBox", ns, 0.15f + b * 1.18f, y + 0.04f, -0.4f, 0.95f + b * 1.18f, y + 0.4f, -0.05f, 0.03f, new[] { "HotPink", "Lilac", "White", "SoftPink" }[(b + s) % 4], false));
        }
        foreach (float x in new[] { 26.4f, 33.4f }) NoCol(Box("ShelfPost", ns, x - 26.3f, 0, -0.45f, x - 26.3f + 0.05f, 2.0f, 0, "White"));
        Blocker(ns, 0, 0, -0.45f, 7.2f, 2.0f, 0);
        // long ceiling lights
        foreach (float lz in new[] { -28.5f, -22.5f, -16.5f })
        {
            NoCol(Box("CeilingLight", g, 27.5f, 4.32f, lz - 0.12f, 33.0f, 4.38f, lz + 0.12f, "Bulb"));
            RoomLight(g, new Vector3(30.2f, 3.8f, lz), 8f, 2.5f);
        }
    }

    static void StorageShelf(Transform g, float xe, float z1, float z2)
    {
        for (int s = 0; s < 4; s++)
        {
            float y = 0.3f + s * 0.6f;
            NoCol(Box("MetalShelf", g, xe - 0.55f, y, z1, xe, y + 0.04f, z2, "White"));
            for (int b = 0; b < 3; b++)
            {
                float bz = z1 + 0.15f + b * (z2 - z1 - 0.3f) / 3f;
                NoCol(RBox("Bin", g, xe - 0.5f, y + 0.04f, bz, xe - 0.08f, y + 0.4f, bz + (z2 - z1 - 0.5f) / 3f, 0.03f, new[] { "HotPink", "Lilac", "SoftPink" }[(b + s) % 3], false));
            }
        }
        foreach (float z in new[] { z1, z2 - 0.04f })
            foreach (float x in new[] { xe - 0.55f, xe - 0.04f })
                NoCol(Box("ShelfPost", g, x, 0, z, x + 0.04f, 2.3f, z + 0.04f, "White"));
        Blocker(g, xe - 0.55f, 0, z1, xe, 2.3f, z2);
    }

    static void GolfCart(Transform p, Vector3 pos, float rotY)
    {
        var c = Local(p, "GolfCart", pos, rotY);
        RBox("Body", c, -0.6f, 0.3f, -1.2f, 0.6f, 0.62f, 1.2f, 0.12f, "White");
        RBox("Seat", c, -0.55f, 0.62f, -0.6f, 0.55f, 0.8f, 0.1f, 0.06f, "HotPink");
        RBox("SeatBack", c, -0.55f, 0.8f, -0.65f, 0.55f, 1.25f, -0.5f, 0.06f, "HotPink");
        RBox("Roof", c, -0.7f, 1.95f, -1.25f, 0.7f, 2.02f, 0.95f, 0.03f, "White", false);
        foreach (var px in new[] { -0.62f, 0.62f }) foreach (var pz in new[] { -1.15f, 0.85f })
                NoCol(Cyl("RoofPost", c, px, 0.62f, pz, 0.05f, 1.33f, "Gold"));
        NoCol(Lathe("Steering", c, "SteerRing", new[] { new Vector2(0.15f, 0), new Vector2(0.18f, 0), new Vector2(0.18f, 0.03f), new Vector2(0.15f, 0.03f), new Vector2(0.15f, 0) }, new Vector3(0, 1.05f, 0.55f), Vector3.one, "Dark", false, 16)).transform.localRotation = Quaternion.Euler(-60f, 0, 0);
        foreach (var x in new[] { -0.62f, 0.62f })
            foreach (var z in new[] { -0.85f, 0.85f })
                NoCol(Lathe("Wheel", c, "Wheel", new[] { new Vector2(0, 0), new Vector2(0.36f, 0), new Vector2(0.36f, 0.22f), new Vector2(0, 0.22f) }, new Vector3(x > 0 ? x + 0.08f : x + 0.07f, 0.26f, z), Vector3.one * 0.72f, "Dark", false, 20)).transform.localRotation = Quaternion.Euler(0, 0, 90f);
        foreach (var x in new[] { -0.4f, 0.4f })
            NoCol(Prim(PrimitiveType.Sphere, "Headlight", c, new Vector3(x, 0.5f, 1.19f), Vector3.one * 0.14f, "Bulb"));
    }

    // bicycle along local z, with a white basket in front
    static void Bicycle(Transform p, Vector3 pos, float rotY, string mat)
    {
        var b = Local(p, "Bicycle", pos, rotY);
        var ring = new List<Vector2>();
        for (int i = 0; i <= 12; i++) { float t = -90f + i * 30f; ring.Add(new Vector2(0.31f + 0.03f * Mathf.Cos(t * Mathf.Deg2Rad), 0.03f * Mathf.Sin(t * Mathf.Deg2Rad))); }
        foreach (float wz in new[] { -0.5f, 0.5f })
        {
            NoCol(Lathe("BikeWheel", b, "BikeWheel", ring.ToArray(), new Vector3(0, 0.34f, wz), Vector3.one, "Dark", false, 24)).transform.localRotation = Quaternion.Euler(0, 0, 90f);
            NoCol(Cyl("Hub", b, 0, 0.32f, wz, 0.06f, 0.04f, "Steel"));
        }
        Vector3 rear = new Vector3(0, 0.34f, -0.5f), front = new Vector3(0, 0.34f, 0.5f), seat = new Vector3(0, 0.82f, -0.18f), bar = new Vector3(0, 0.95f, 0.38f), pedal = new Vector3(0, 0.36f, -0.02f);
        NoCol(Beam(b, "Frame", rear, seat, 0.04f, mat)); NoCol(Beam(b, "Frame", seat, pedal, 0.04f, mat));
        NoCol(Beam(b, "Frame", pedal, bar, 0.04f, mat)); NoCol(Beam(b, "Frame", bar, front, 0.04f, mat));
        NoCol(Beam(b, "Frame", rear, pedal, 0.035f, mat));
        RBox("Saddle", b, -0.07f, 0.84f, -0.3f, 0.07f, 0.9f, -0.08f, 0.03f, "White", false);
        NoCol(Beam(b, "Handlebar", bar + new Vector3(-0.25f, 0.05f, 0), bar + new Vector3(0.25f, 0.05f, 0), 0.035f, "Steel"));
        NoCol(Lathe("Basket", b, "Basket", new[] { new Vector2(0, 0), new Vector2(0.16f, 0), new Vector2(0.18f, 0.18f), new Vector2(0.16f, 0.18f), new Vector2(0.14f, 0.02f), new Vector2(0, 0.02f) }, new Vector3(0, 0.78f, 0.6f), Vector3.one, "White", false, 16));
        Blocker(b, -0.25f, 0, -0.85f, 0.25f, 1.0f, 0.85f);
    }

    // glowing pink heart on a wall
    static void NeonHeart(Transform p, Vector3 pos, Vector3 facing, float s)
    {
        var h = Local(p, "NeonHeart", pos, 0f);
        h.localRotation = Quaternion.LookRotation(facing);
        NoCol(Prim(PrimitiveType.Sphere, "Heart", h, new Vector3(-0.27f * s, 0.18f * s, 0.02f), new Vector3(0.6f * s, 0.6f * s, 0.03f), "Neon"));
        NoCol(Prim(PrimitiveType.Sphere, "Heart", h, new Vector3(0.27f * s, 0.18f * s, 0.02f), new Vector3(0.6f * s, 0.6f * s, 0.03f), "Neon"));
        var tip = NoCol(Prim(PrimitiveType.Cube, "Heart", h, new Vector3(0, -0.12f * s, 0.02f), new Vector3(0.6f * s, 0.6f * s, 0.03f), "Neon"));
        tip.transform.localRotation = Quaternion.Euler(0, 0, 45f);
    }

    // =====================================================================
    // PAINTINGS ALL AROUND THE HOUSE (5 kinds)
    // style 0 = palm by the sea, 1 = pink heart, 2 = flowers in a vase, 3 = sunset over the sea, 4 = circles
    // =====================================================================
    static void FrameArt(Transform p, Vector3 centre, Vector3 facing, float w, float h, int style)
    {
        if (style == 0) { Frame(p, centre, facing, w, h); return; }
        var f = new GameObject("Painting").transform;
        f.SetParent(p, false); f.localPosition = centre; f.localRotation = Quaternion.LookRotation(facing);
        RBox("Frame", f, -w / 2 - 0.08f, -h / 2 - 0.08f, 0, w / 2 + 0.08f, h / 2 + 0.08f, 0.06f, 0.03f, "Gold", false);
        float z = 0.06f, s = Mathf.Min(w, h);
        System.Func<string, Vector3, Vector2, GameObject> Dot = (m, c, size) => NoCol(Prim(PrimitiveType.Sphere, "Paint", f, c, new Vector3(size.x, size.y, 0.01f), m));
        switch (style)
        {
            case 1:
                NoCol(Box("Canvas", f, -w / 2, -h / 2, z, w / 2, h / 2, z + 0.01f, "SoftPink"));
                float hs = s * 0.3f;
                Dot("HotPink", new Vector3(-hs * 0.5f, hs * 0.3f, z + 0.015f), new Vector2(hs * 1.15f, hs * 1.15f));
                Dot("HotPink", new Vector3(hs * 0.5f, hs * 0.3f, z + 0.015f), new Vector2(hs * 1.15f, hs * 1.15f));
                var tip = NoCol(Prim(PrimitiveType.Cube, "Paint", f, new Vector3(0, -hs * 0.2f, z + 0.014f), new Vector3(hs * 1.15f, hs * 1.15f, 0.01f), "HotPink"));
                tip.transform.localRotation = Quaternion.Euler(0, 0, 45f);
                break;
            case 2:
                NoCol(Box("Canvas", f, -w / 2, -h / 2, z, w / 2, h / 2, z + 0.01f, "Cream"));
                NoCol(Box("PaintVase", f, -w * 0.12f, -h / 2 + h * 0.08f, z + 0.012f, w * 0.12f, -h / 2 + h * 0.4f, z + 0.018f, "Lilac"));
                string[] fl = { "Flower1", "HotPink", "Flower3", "Flower2", "Flower1" };
                for (int i = 0; i < 5; i++)
                {
                    Vector3 top = new Vector3((i - 2) * w * 0.12f, h * 0.18f + (i % 2) * h * 0.1f, z + 0.016f);
                    NoCol(Beam(f, "Stem", new Vector3(0, -h / 2 + h * 0.38f, z + 0.014f), top, 0.012f, "Plant"));
                    Dot(fl[i], top, new Vector2(s * 0.16f, s * 0.16f));
                }
                break;
            case 3:
                NoCol(Box("Canvas", f, -w / 2, -h / 2, z, w / 2, h / 2, z + 0.01f, "Lilac"));
                NoCol(Box("Glow", f, -w / 2, -h / 2 + h * 0.3f, z + 0.011f, w / 2, -h / 2 + h * 0.55f, z + 0.012f, "SoftPink"));
                Dot("HotPink", new Vector3(0, -h / 2 + h * 0.33f, z + 0.013f), new Vector2(s * 0.42f, s * 0.42f));
                NoCol(Box("Sea", f, -w / 2, -h / 2, z + 0.014f, w / 2, -h / 2 + h * 0.3f, z + 0.016f, "Water"));
                NoCol(Box("SunPath", f, -w * 0.08f, -h / 2 + h * 0.05f, z + 0.017f, w * 0.08f, -h / 2 + h * 0.28f, z + 0.018f, "Flower2"));
                break;
            default:
                NoCol(Box("Canvas", f, -w / 2, -h / 2, z, w / 2, h / 2, z + 0.01f, "White"));
                Dot("HotPink", new Vector3(-w * 0.2f, h * 0.12f, z + 0.013f), new Vector2(s * 0.5f, s * 0.5f));
                Dot("Lilac", new Vector3(w * 0.18f, -h * 0.12f, z + 0.015f), new Vector2(s * 0.42f, s * 0.42f));
                Dot("Gold", new Vector3(w * 0.25f, h * 0.25f, z + 0.017f), new Vector2(s * 0.2f, s * 0.2f));
                Dot("SoftPink", new Vector3(-w * 0.28f, -h * 0.28f, z + 0.017f), new Vector2(s * 0.22f, s * 0.22f));
                break;
        }
    }

    static void BuildArt()
    {
        var a = Group("Paintings");
        var au = Group("Paintings", upper);
        float y = FloorY;
        // ground floor
        FrameArt(a, new Vector3(8.89f, 2.2f, 9.2f), Vector3.left, 1.4f, 1.0f, 3);           // living room, over the sofa
        FrameArt(a, new Vector3(4.5f, 2.35f, 11.89f), Vector3.back, 1.8f, 1.1f, 4);          // living room, over the long sofa
        FrameArt(a, new Vector3(13.3f, 2.2f, 23.81f), Vector3.back, 1.1f, 1.0f, 1);          // dining room
        FrameArt(a, new Vector3(18.7f, 2.2f, 23.81f), Vector3.back, 1.1f, 1.0f, 2);
        FrameArt(a, new Vector3(9.19f, 2.3f, LobbyZ0 / 2f), Vector3.right, 1.5f, 1.2f, 3);   // lobby, front part
        FrameArt(a, new Vector3(37.8f, 2.55f, 10.25f), Vector3.left, 1.5f, 0.95f, 3);        // library, over the fireplace
        // first floor
        FrameArt(au, new Vector3(0.19f, y + 2.6f, 7.5f), Vector3.right, 1.6f, 1.0f, 1);      // bedroom, over the bed
        FrameArt(au, new Vector3(7.2f, y + 1.95f, 14.89f), Vector3.back, 1.6f, 0.9f, 4);     // bedroom, over the sofa
        FrameArt(au, new Vector3(8.89f, y + 1.9f, 16.0f), Vector3.left, 0.8f, 0.9f, 2);      // big bathroom
        FrameArt(au, new Vector3(9.12f, y + 2.0f, 22.4f), Vector3.right, 1.0f, 1.2f, 1);     // glam room
        FrameArt(au, new Vector3(22.88f, y + 2.0f, 16.6f), Vector3.left, 1.0f, 1.2f, 3);
        FrameArt(au, new Vector3(23.12f, y + 2.3f, 13.2f), Vector3.right, 1.4f, 1.0f, 4);    // gym
        FrameArt(au, new Vector3(30.4f, y + 2.3f, 5.61f), Vector3.forward, 1.2f, 0.9f, 1);
    }

    // =====================================================================
    // FASHION SHOW: rows of white chairs on both sides of the red carpet in the (now bigger) lobby
    // =====================================================================
    static void BuildFashionShow()
    {
        var f = Group("FashionShowChairs");
        // guests on the chairs (v8 round 8): only seen during the fashion show
        Mat("Skin1", new Color(0.98f, 0.84f, 0.75f), 0f, 0.35f); Mat("Skin2", new Color(0.82f, 0.62f, 0.48f), 0f, 0.35f); Mat("Skin3", new Color(0.5f, 0.34f, 0.25f), 0f, 0.35f);
        Mat("HairBlonde", new Color(0.97f, 0.83f, 0.48f), 0f, 0.5f); Mat("HairBrown", new Color(0.36f, 0.21f, 0.12f), 0f, 0.5f);
        Mat("HairBlack", new Color(0.07f, 0.05f, 0.05f), 0f, 0.5f); Mat("HairRed", new Color(0.72f, 0.28f, 0.12f), 0f, 0.5f);
        string[] skins = { "Skin1", "Skin2", "Skin3", "Skin1" }, hairs = { "HairBlonde", "HairBrown", "HairBlack", "HairRed", "HairBrown" };
        string[] clothes = { "HotPink", "Lilac", "Cloth1", "Cloth3", "Cloth5", "White", "Dark", "Cloth7", "SoftPink", "Cloth9", "Gold" };
        int k = 0;
        for (int r = 0; r < 8; r++)
        {
            float z = LobbyZ0 + 1.0f + r * 0.8f;
            foreach (float x in new[] { 12.8f, 13.75f }) { Chair(f, new Vector3(x, 0, z), 90f, "White"); Guest(f, new Vector3(x, 0, z), 90f, skins[k % 4], hairs[(k * 3) % 5], clothes[(k * 7) % 11], k); k++; }
            foreach (float x in new[] { 18.25f, 19.2f }) { Chair(f, new Vector3(x, 0, z), -90f, "White"); Guest(f, new Vector3(x, 0, z), -90f, skins[k % 4], hairs[(k * 3) % 5], clothes[(k * 7) % 11], k); k++; }
        }
    }

    // a seated guest facing +z (local), smooth rounded shapes; ArmL/ArmR are pivots the game turns when they cheer
    static void Guest(Transform p, Vector3 pos, float rotY, string skin, string hair, string cloth, int k)
    {
        var g = Local(p, "Guest", pos, rotY);
        foreach (float s in new[] { -1f, 1f })
        {
            NoCol(RBox("Thigh", g, s * 0.03f - 0.065f + s * 0.035f, 0.52f, -0.15f, s * 0.03f + 0.065f + s * 0.035f, 0.66f, 0.24f, 0.06f, cloth, false));
            NoCol(RBox("Shin", g, s * 0.07f - 0.05f, 0.06f, 0.17f, s * 0.07f + 0.05f, 0.58f, 0.28f, 0.045f, k % 3 == 0 ? cloth : skin, false));
            NoCol(RBox("Shoe", g, s * 0.07f - 0.05f, 0f, 0.15f, s * 0.07f + 0.05f, 0.08f, 0.36f, 0.04f, k % 2 == 0 ? "Dark" : "HotPink", false));
        }
        NoCol(RBox("Body", g, -0.17f, 0.6f, -0.2f, 0.17f, 1.12f, 0.0f, 0.1f, cloth, false));
        NoCol(Cyl("Neck", g, 0, 1.1f, -0.1f, 0.09f, 0.1f, skin));
        NoCol(Prim(PrimitiveType.Sphere, "Head", g, new Vector3(0, 1.3f, -0.09f), new Vector3(0.21f, 0.25f, 0.23f), skin));
        NoCol(Prim(PrimitiveType.Sphere, "Hair", g, new Vector3(0, 1.34f, -0.13f), new Vector3(0.24f, 0.25f, 0.24f), hair));
        if (k % 3 == 1) NoCol(Prim(PrimitiveType.Sphere, "Bun", g, new Vector3(0, 1.47f, -0.2f), Vector3.one * 0.12f, hair));
        if (k % 3 == 2) NoCol(RBox("LongHair", g, -0.12f, 0.95f, -0.25f, 0.12f, 1.35f, -0.12f, 0.06f, hair, false));
        foreach (float s in new[] { -1f, 1f })
        {
            var arm = Local(g, s < 0 ? "ArmL" : "ArmR", new Vector3(s * 0.2f, 1.05f, -0.1f), 0f);
            NoCol(RBox("UpperArm", arm, -0.045f, -0.32f, -0.045f, 0.045f, 0.03f, 0.05f, 0.04f, cloth, false));
            NoCol(Prim(PrimitiveType.Sphere, "Hand", arm, new Vector3(0, -0.36f, 0.0f), Vector3.one * 0.08f, skin));
        }
    }

    // =====================================================================
    // PATH FROM THE FRONT TO THE BACK YARD, with rose arches and lamp posts
    // =====================================================================
    static void BuildPathAndArches()
    {
        var g = Group("PathToBackYard");
        FloorQuad("Path", g, -6f, -13f, 9.2f, -11f, -0.093f, "PavingTex", 1f);
        FloorQuad("Path", g, -6f, -11f, -3f, -0.5f, -0.093f, "PavingTex", 1f);
        NoCol(Box("PathEdge", g, -6.1f, -0.1f, -13.1f, 9.2f, -0.03f, -13f, "Trim"));
        NoCol(Box("PathEdge", g, -3f, -0.1f, -11f, 9.2f, -0.03f, -10.9f, "Trim"));
        NoCol(Box("PathEdge", g, -6.1f, -0.1f, -13f, -6f, -0.03f, -0.5f, "Trim"));
        NoCol(Box("PathEdge", g, -3f, -0.1f, -10.9f, -2.9f, -0.03f, -0.5f, "Trim"));
        RoseArch(g, new Vector3(5.5f, 0, -12f), true);
        RoseArch(g, new Vector3(1.0f, 0, -12f), true);
        RoseArch(g, new Vector3(-4.5f, 0, 9.5f), false);
        RoseArch(g, new Vector3(-4.5f, 0, 23.6f), false);
        FlowerBed(g, -2.6f, 8.6f, -10.2f, -9.6f);
        FlowerBed(g, -2.3f, -1.6f, -9.6f, -0.8f);   // next to the arcade
        foreach (var lp in new[] { new Vector3(7.5f, 0, -13.6f), new Vector3(3.2f, 0, -13.6f), new Vector3(-1.3f, 0, -13.6f), new Vector3(-6.6f, 0, -10.5f), new Vector3(-6.6f, 0, -6.2f), new Vector3(-6.6f, 0, -1.8f) })
            LampPost(g, lp);
        // lamp posts around the round driveway
        Vector3 fc = new Vector3(LobbyCX, 0, -16.5f);
        foreach (float a in new[] { 20f, 60f, 120f, 200f, 240f, 300f, 340f })
            LampPost(g, fc + Dir(a) * 9.3f);
    }

    // white arch with roses over a path; pathAlongX = the path goes along x
    static void RoseArch(Transform p, Vector3 pos, bool pathAlongX)
    {
        var a = Local(p, "RoseArch", pos, pathAlongX ? 90f : 0f);
        // local: the arch stands across local x (posts at x = +-W), the path goes along local z
        float W = 1.55f, H = 2.3f;
        foreach (float sx in new[] { -W, W }) foreach (float sz in new[] { -0.25f, 0.25f })
                Cyl("ArchPost", a, sx, 0, sz, 0.1f, H, "White");
        string[] fl = { "Flower1", "Flower2", "Flower3", "HotPink" };
        int N = 12;
        foreach (float sz in new[] { -0.25f, 0.25f })
        {
            Vector3 prev = new Vector3(-W, H, sz);
            for (int i = 1; i <= N; i++)
            {
                float t = Mathf.PI * (1f - (float)i / N);
                Vector3 pt = new Vector3(W * Mathf.Cos(t), H + W * 0.75f * Mathf.Sin(t), sz);
                NoCol(Beam(a, "ArchBow", prev, pt, 0.07f, "White"));
                prev = pt;
            }
        }
        for (int i = 0; i <= N; i++)
        {
            float t = Mathf.PI * (1f - (float)i / N);
            Vector3 pt = new Vector3(W * Mathf.Cos(t), H + W * 0.75f * Mathf.Sin(t), 0);
            if (i % 2 == 0) NoCol(Beam(a, "ArchSlat", pt + Vector3.back * 0.3f, pt + Vector3.forward * 0.3f, 0.05f, "White"));
            NoCol(Prim(PrimitiveType.Sphere, "Leaves", a, pt + Vector3.up * 0.05f, new Vector3(0.35f, 0.25f, 0.65f), i % 2 == 0 ? "Plant" : "Plant2"));
            NoCol(Prim(PrimitiveType.Sphere, "Rose", a, pt + new Vector3(0, 0.12f, (i % 3 - 1) * 0.2f), Vector3.one * 0.18f, fl[i % fl.Length]));
        }
        foreach (float sx in new[] { -W, W })
            for (int i = 0; i < 6; i++)
            {
                Vector3 pt = new Vector3(sx, 0.3f + i * 0.38f, (i % 2 == 0 ? -0.25f : 0.25f));
                NoCol(Prim(PrimitiveType.Sphere, "Leaves", a, pt, new Vector3(0.25f, 0.3f, 0.25f), "Plant"));
                NoCol(Prim(PrimitiveType.Sphere, "Rose", a, pt + new Vector3(0, 0.08f, 0), Vector3.one * 0.14f, fl[(i + 1) % fl.Length]));
            }
    }

    static void LampPost(Transform p, Vector3 pos)
    {
        Lathe("LampBase", p, "LampBase", new[] { new Vector2(0, 0), new Vector2(0.22f, 0), new Vector2(0.22f, 0.15f), new Vector2(0.12f, 0.3f), new Vector2(0, 0.3f) }, pos, Vector3.one, "White", true, 16);
        NoCol(Cyl("LampPole", p, pos.x, pos.y + 0.3f, pos.z, 0.09f, 2.3f, "White"));
        NoCol(Lathe("Lantern", p, "Lantern", new[] { new Vector2(0, 0), new Vector2(0.12f, 0), new Vector2(0.17f, 0.3f), new Vector2(0.22f, 0.32f), new Vector2(0.03f, 0.5f), new Vector2(0, 0.52f) }, pos + Vector3.up * 2.6f, Vector3.one * 0.8f, "White", false, 8));
        NoCol(Prim(PrimitiveType.Sphere, "LampTop", p, pos + Vector3.up * 3.05f, Vector3.one * 0.1f, "Gold"));
        NoCol(Prim(PrimitiveType.Sphere, "LampBulb", p, pos + Vector3.up * 2.74f, Vector3.one * 0.18f, "Bulb"));
    }

    // =====================================================================
    // STAGE in the back yard (like the DJ stage in the Sims pool picture)
    // =====================================================================
    static void BuildStage()
    {
        var g = Group("YardStage");
        Vector3 c = new Vector3(46.5f, 0, 33f);
        FloorQuad("StageTerrace", g, 39.9f, 27.0f, 42.0f, 39.0f, -0.095f, "TerracottaTex", 2.5f);
        SectorSlab(g, "StageStep", c, 5.8f, 90f, 270f, -0.1f, 0.35f, "Trim", true);
        SectorSlab(g, "StageFloor", c, 5.2f, 90f, 270f, 0.35f, 0.7f, "PinkMarbleTex", true);
        ArcBalustrade(g, c, 5.0f, 95f, 120f, 0.7f);
        ArcBalustrade(g, c, 5.0f, 240f, 265f, 0.7f);
        // pink back wall with a round top, white frame, a glowing heart and little lights
        Box("Backdrop", g, 46.5f, 0.7f, 27.9f, 46.9f, 5.2f, 38.1f, "HotPink");
        HalfDisc(g, "BackdropArchTrim", new Vector3(46.49f, 5.2f, 33f), 3.25f, Vector3.left, "Trim");
        HalfDisc(g, "BackdropArch", new Vector3(46.47f, 5.2f, 33f), 3.0f, Vector3.left, "HotPink");
        NoCol(Box("BackdropTrim", g, 46.44f, 5.12f, 27.8f, 46.5f, 5.3f, 38.2f, "Trim"));
        NoCol(Box("BackdropTrim", g, 46.44f, 0.7f, 27.75f, 46.5f, 5.3f, 27.95f, "Trim"));
        NoCol(Box("BackdropTrim", g, 46.44f, 0.7f, 38.05f, 46.5f, 5.3f, 38.25f, "Trim"));
        NeonHeart(g, new Vector3(46.45f, 4.6f, 33f), Vector3.left, 1.6f);
        for (int i = 0; i <= 16; i++)
        {
            float t = Mathf.PI * i / 16f;
            NoCol(Prim(PrimitiveType.Sphere, "StageLight", g, new Vector3(46.42f, 5.2f + 3.1f * Mathf.Sin(t), 33f + 3.1f * Mathf.Cos(t)), Vector3.one * 0.16f, "Bulb"));
        }
        // DJ booth with two turntables, a mixer and a laptop
        RBox("DJBooth", g, 43.6f, 0.7f, 31.4f, 44.6f, 1.75f, 34.6f, 0.05f, "White");
        NoCol(Box("DJFront", g, 43.57f, 0.85f, 31.6f, 43.6f, 1.6f, 34.4f, "HotPink"));
        NeonHeart(g, new Vector3(43.55f, 1.22f, 33f), Vector3.left, 0.45f);
        foreach (float tz in new[] { 32.2f, 33.8f })
        {
            NoCol(Lathe("Turntable", g, "UnitDisc", UnitDiscProfile, new Vector3(44.1f, 1.75f, tz), new Vector3(0.32f, 0.04f, 0.32f), "Dark", false, 24));
            NoCol(Cyl("Label", g, 44.1f, 1.79f, tz, 0.12f, 0.01f, "HotPink"));
        }
        NoCol(Box("Mixer", g, 43.9f, 1.75f, 32.75f, 44.35f, 1.83f, 33.25f, "Dark"));
        NoCol(Box("Laptop", g, 44.25f, 1.75f, 32.8f, 44.55f, 1.77f, 33.2f, "Steel"));
        // big speakers, a microphone, spotlights on poles
        foreach (float sz in new[] { 28.9f, 37.1f })
        {
            RBox("Speaker", g, 45.2f, 0.7f, sz - 0.5f, 46.0f, 2.7f, sz + 0.5f, 0.04f, "Dark");
            foreach (float sy in new[] { 1.25f, 2.15f })
                NoCol(Lathe("SpeakerCone", g, "UnitDisc", UnitDiscProfile, new Vector3(45.18f, sy, sz), new Vector3(0.32f, 0.03f, 0.32f), "Steel", false, 20)).transform.localRotation = Quaternion.Euler(0, 0, 90f);
        }
        NoCol(Cyl("MicStand", g, 42.4f, 0.7f, 33f, 0.04f, 1.5f, "Steel"));
        NoCol(Lathe("MicStandFoot", g, "UnitDisc", UnitDiscProfile, new Vector3(42.4f, 0.7f, 33f), new Vector3(0.2f, 0.02f, 0.2f), "Steel", false, 16));
        NoCol(Prim(PrimitiveType.Sphere, "Microphone", g, new Vector3(42.4f, 2.25f, 33f), Vector3.one * 0.1f, "Gold"));
        foreach (float pz in new[] { 27.4f, 38.6f })
        {
            Cyl("SpotPole", g, 41.3f, 0, pz, 0.12f, 4.0f, "Dark");
            NoCol(Lathe("SpotHead", g, "SpotHead", new[] { new Vector2(0, 0), new Vector2(0.12f, 0), new Vector2(0.18f, 0.3f), new Vector2(0, 0.3f) }, new Vector3(41.3f, 3.85f, pz), Vector3.one, "Dark", false, 12)).transform.localRotation = Quaternion.Euler(pz < 33f ? -60f : 60f, 0, 0);
            NoCol(Prim(PrimitiveType.Sphere, "SpotGlow", g, new Vector3(41.3f, 3.95f, pz + (pz < 33f ? 0.2f : -0.2f)), Vector3.one * 0.22f, "Bulb"));
        }
        foreach (float lz in new[] { 30.5f, 35.5f })
        {
            var light = new GameObject("StageLight");
            light.transform.SetParent(g, false); light.transform.localPosition = new Vector3(43.5f, 3.5f, lz);
            var l = light.AddComponent<Light>(); l.type = LightType.Point; l.range = 8f; l.intensity = 2.5f; l.color = new Color(1f, 0.55f, 0.85f);
        }
        // poufs for the audience
        for (int i = 0; i < 4; i++)
            Lathe("Pouf", g, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(39.0f, 0, 30.6f + i * 1.25f), Vector3.one, i % 2 == 0 ? "HotPink" : "White");
    }
    // =====================================================================
    // KITCHEN HELPERS (version 8, second round)
    // =====================================================================
    // pink upper cabinet with glass doors, a cream inside that glows a little, plates and cups behind the glass
    static void KitchenUpper(Transform p, float x1, float x2, float y1, float y2, float zWall)
    {
        RBox("UpperCabinet", p, x1, y1, zWall - 0.38f, x2, y2, zWall, 0.03f, "SoftPink", false);
        NoCol(Box("UpperInside", p, x1 + 0.06f, y1 + 0.06f, zWall - 0.36f, x2 - 0.06f, y2 - 0.06f, zWall - 0.34f, "Cream"));
        NoCol(Box("UpperCrown", p, x1 - 0.05f, y2, zWall - 0.43f, x2 + 0.05f, y2 + 0.1f, zWall, "HotPink"));
        NoCol(Box("UpperGold", p, x1 - 0.05f, y2 - 0.02f, zWall - 0.44f, x2 + 0.05f, y2, zWall, "Gold"));
        NoCol(Box("UnderLight", p, x1 + 0.1f, y1 - 0.02f, zWall - 0.3f, x2 - 0.1f, y1, zWall - 0.2f, "Bulb"));
        int n = Mathf.Max(1, Mathf.RoundToInt((x2 - x1) / 0.62f));
        float ym = (y1 + y2) / 2f;
        for (int i = 0; i < n; i++)
        {
            float a = x1 + (x2 - x1) * i / n + 0.05f, b = x1 + (x2 - x1) * (i + 1) / n - 0.05f, cx = (a + b) / 2f;
            NoCol(Box("UpperShelf", p, a, ym - 0.01f, zWall - 0.34f, b, ym + 0.01f, zWall - 0.04f, "White"));
            NoCol(Lathe("Plate", p, "UnitDisc", UnitDiscProfile, new Vector3(cx, ym + 0.2f, zWall - 0.33f), new Vector3(0.14f, 0.015f, 0.14f), "White", false, 20)).transform.localRotation = Quaternion.Euler(-80f, 0, 0);
            NoCol(Cyl("Cup", p, cx - 0.12f, y1 + 0.07f, zWall - 0.2f, 0.09f, 0.1f, "HotPink"));
            NoCol(Cyl("Cup", p, cx + 0.12f, y1 + 0.07f, zWall - 0.2f, 0.09f, 0.1f, "White"));
            // glass door with a white frame and a gold knob
            NoCol(Box("UpperGlass", p, a, y1 + 0.05f, zWall - 0.4f, b, y2 - 0.05f, zWall - 0.39f, "Glass"));
            NoCol(Box("FrameT", p, a, y2 - 0.09f, zWall - 0.41f, b, y2 - 0.05f, zWall - 0.39f, "White"));
            NoCol(Box("FrameB", p, a, y1 + 0.05f, zWall - 0.41f, b, y1 + 0.09f, zWall - 0.39f, "White"));
            NoCol(Box("FrameL", p, a, y1 + 0.05f, zWall - 0.41f, a + 0.04f, y2 - 0.05f, zWall - 0.39f, "White"));
            NoCol(Box("FrameR", p, b - 0.04f, y1 + 0.05f, zWall - 0.41f, b, y2 - 0.05f, zWall - 0.39f, "White"));
            NoCol(Prim(PrimitiveType.Sphere, "Knob", p, new Vector3(i % 2 == 0 ? b - 0.08f : a + 0.08f, y1 + 0.2f, zWall - 0.43f), Vector3.one * 0.05f, "Gold"));
        }
        var glow = new GameObject("CabinetGlow");
        glow.transform.SetParent(p, false); glow.transform.localPosition = new Vector3((x1 + x2) / 2f, ym, zWall - 0.6f);
        var l = glow.AddComponent<Light>(); l.type = LightType.Point; l.range = 2.5f; l.intensity = 1.2f; l.color = new Color(1f, 0.9f, 0.85f);
    }

    // soft curtains with folds on both sides of a window, scalloped valance and gold tiebacks.
    // x0 = wall face, wc = centre of the window along the wall, facing = into the room (+x or -x walls only)
    static void SoftCurtains(Transform p, float x0, float wc, float yBottom, float yTop, Vector3 facing)
    {
        float sx = Mathf.Sign(facing.x);
        foreach (float side in new[] { -1f, 1f })
        {
            for (int k = 0; k < 4; k++)
            {
                float z = wc + side * (0.72f + k * 0.085f);
                NoCol(Cyl("CurtainFold", p, x0 + sx * (0.08f + (k % 2) * 0.03f), yBottom, z, 0.1f, yTop - yBottom, k % 2 == 0 ? "SoftPink" : "HotPink"));
            }
            NoCol(Prim(PrimitiveType.Sphere, "Tieback", p, new Vector3(x0 + sx * 0.16f, yBottom + 0.9f, wc + side * 0.85f), new Vector3(0.1f, 0.1f, 0.4f), "Gold"));
        }
        NoCol(Box("CurtainRod", p, x0 + sx * 0.1f - 0.02f, yTop + 0.02f, wc - 1.1f, x0 + sx * 0.1f + 0.02f, yTop + 0.06f, wc + 1.1f, "Gold"));
        for (int i = 0; i < 7; i++)
            NoCol(Prim(PrimitiveType.Sphere, "Swag", p, new Vector3(x0 + sx * 0.1f, yTop - 0.08f, wc - 0.9f + i * 0.3f), new Vector3(0.12f, 0.28f, 0.36f), "HotPink"));
    }

    // same curtains for a window in a wall along x (facing +z or -z)
    static void SoftCurtainsX(Transform p, float z0, float wc, float yBottom, float yTop, Vector3 facing)
    {
        var t = Local(p, "Curtains", new Vector3(wc, 0, z0), facing.z > 0 ? -90f : 90f);
        SoftCurtains(t, 0f, 0f, yBottom, yTop, Vector3.right);
    }

    static void Clock(Transform p, Vector3 pos, Vector3 facing)
    {
        var c = Local(p, "Clock", pos, 0f);
        c.localRotation = Quaternion.LookRotation(facing);
        NoCol(Lathe("ClockRim", c, "UnitDisc", UnitDiscProfile, Vector3.zero, new Vector3(0.32f, 0.05f, 0.32f), "Gold", false, 32)).transform.localRotation = Quaternion.Euler(90f, 0, 0);
        NoCol(Lathe("ClockFace", c, "UnitDisc", UnitDiscProfile, new Vector3(0, 0, 0.051f), new Vector3(0.27f, 0.01f, 0.27f), "White", false, 32)).transform.localRotation = Quaternion.Euler(90f, 0, 0);
        NoCol(Beam(c, "HourHand", new Vector3(0, 0, 0.07f), new Vector3(0.08f, 0.1f, 0.07f), 0.02f, "Dark"));
        NoCol(Beam(c, "MinuteHand", new Vector3(0, 0, 0.075f), new Vector3(0, 0.2f, 0.075f), 0.015f, "Dark"));
    }

    // glass cake stand with pink cupcakes
    static void CakeStand(Transform p, Vector3 pos)
    {
        NoCol(Cyl("StandFoot", p, pos.x, pos.y, pos.z, 0.08f, 0.15f, "Gold"));
        NoCol(Lathe("StandPlate", p, "UnitDisc", UnitDiscProfile, pos + Vector3.up * 0.15f, new Vector3(0.17f, 0.015f, 0.17f), "White", false, 20));
        for (int i = 0; i < 5; i++)
        {
            Vector3 c = pos + Vector3.up * 0.165f + Dir(i * 72f) * (i == 4 ? 0f : 0.09f);
            NoCol(Cyl("CupcakeBase", p, c.x, c.y, c.z, 0.06f, 0.04f, "Cream"));
            NoCol(Prim(PrimitiveType.Sphere, "Frosting", p, c + Vector3.up * 0.06f, new Vector3(0.07f, 0.05f, 0.07f), i % 2 == 0 ? "HotPink" : "SoftPink"));
        }
    }

    // gold pendant lamp hanging from the ceiling
    static void Pendant(Transform p, Vector3 top, float drop)
    {
        NoCol(Beam(p, "PendantCord", top, top + Vector3.down * drop, 0.015f, "Gold"));
        NoCol(Lathe("PendantShade", p, "PendantShade", new[] { new Vector2(0, 0.25f), new Vector2(0.05f, 0.25f), new Vector2(0.2f, 0.05f), new Vector2(0.22f, 0f), new Vector2(0, 0.02f) }, top + Vector3.down * (drop + 0.25f), Vector3.one, "Gold", false, 20));
        NoCol(Prim(PrimitiveType.Sphere, "PendantBulb", p, top + Vector3.down * (drop + 0.22f), Vector3.one * 0.12f, "Bulb"));
    }

    // white pedestal with a big ball of roses
    static void FlowerStand(Transform p, Vector3 pos)
    {
        Lathe("Pedestal", p, "Pedestal", new[] { new Vector2(0, 0), new Vector2(0.22f, 0), new Vector2(0.22f, 0.08f), new Vector2(0.13f, 0.15f), new Vector2(0.1f, 0.95f), new Vector2(0.2f, 1.02f), new Vector2(0.2f, 1.08f), new Vector2(0, 1.08f) }, pos, Vector3.one, "White", true, 20);
        NoCol(Lathe("Urn", p, "Urn", new[] { new Vector2(0, 0), new Vector2(0.1f, 0), new Vector2(0.18f, 0.12f), new Vector2(0.15f, 0.25f), new Vector2(0, 0.25f) }, pos + Vector3.up * 1.08f, Vector3.one, "Gold", false, 16));
        NoCol(Prim(PrimitiveType.Sphere, "RoseBall", p, pos + Vector3.up * 1.48f, new Vector3(0.55f, 0.45f, 0.55f), "Plant"));
        string[] fl = { "Flower1", "HotPink", "Flower2", "SoftPink" };
        for (int i = 0; i < 10; i++)
        {
            Vector3 d = Quaternion.Euler(i * 27f - 60f, i * 73f, 0) * Vector3.up;
            if (d.y < -0.2f) d.y = -d.y;
            NoCol(Prim(PrimitiveType.Sphere, "Rose", p, pos + Vector3.up * 1.48f + Vector3.Scale(d, new Vector3(0.27f, 0.22f, 0.27f)), Vector3.one * 0.12f, fl[i % fl.Length]));
        }
    }

    // =====================================================================
    // DINING ROOM extras: rug, place settings, flowers, china cabinets, curtains, sconces
    // =====================================================================
    static void BuildDiningExtras()
    {
        var d = Group("DiningRoomExtras");
        Lathe("DiningRug", d, "UnitDisc", UnitDiscProfile, new Vector3(LobbyCX, 0.004f, 19.5f), new Vector3(4.7f, 0.005f, 2.4f), "SoftPink", false, 48);
        NoCol(Lathe("DiningRugEdge", d, "UnitDisc", UnitDiscProfile, new Vector3(LobbyCX, 0.002f, 19.5f), new Vector3(4.85f, 0.005f, 2.55f), "Gold", false, 48));
        // a place setting at every chair: gold charger, white plate, pink napkin, glass
        for (int i = 0; i < 6; i++)
        {
            float x = 13.2f + i * 1.12f;
            foreach (float side in new[] { -1f, 1f })
            {
                float z = 19.5f + side * 0.52f;
                NoCol(Lathe("Charger", d, "UnitDisc", UnitDiscProfile, new Vector3(x, 0.786f, z), new Vector3(0.17f, 0.008f, 0.17f), "Gold", false, 20));
                NoCol(Lathe("Plate", d, "UnitDisc", UnitDiscProfile, new Vector3(x, 0.794f, z), new Vector3(0.13f, 0.01f, 0.13f), "White", false, 20));
                NoCol(RBox("Napkin", d, x - 0.05f, 0.805f, z - 0.06f, x + 0.05f, 0.83f, z + 0.06f, 0.01f, "HotPink", false));
                NoCol(Lathe("WineGlass", d, "WineGlass", new[] { new Vector2(0, 0), new Vector2(0.035f, 0), new Vector2(0.006f, 0.01f), new Vector2(0.006f, 0.1f), new Vector2(0.04f, 0.13f), new Vector2(0.035f, 0.2f), new Vector2(0, 0.17f) }, new Vector3(x + 0.18f, 0.786f, z - side * 0.15f), Vector3.one, "Glass", false, 12));
            }
        }
        // big flower centrepiece in the middle of the table
        NoCol(Lathe("CentreBowl", d, "Bowl", new[] { new Vector2(0, 0), new Vector2(0.08f, 0), new Vector2(0.2f, 0.1f), new Vector2(0.18f, 0.11f), new Vector2(0, 0.03f) }, new Vector3(LobbyCX, 0.786f, 19.5f), new Vector3(2f, 1.2f, 1.2f), "Gold", false, 20));
        string[] fl = { "Flower1", "HotPink", "Flower2", "SoftPink", "Flower3" };
        for (int i = 0; i < 14; i++)
            NoCol(Prim(PrimitiveType.Sphere, "Rose", d, new Vector3(LobbyCX - 0.33f + (i % 7) * 0.11f, 0.92f + (i / 7) * 0.08f, 19.42f + (i / 7) * 0.16f), Vector3.one * 0.12f, fl[i % fl.Length]));
        // two glass china cabinets on the wall to the kitchen
        foreach (var zz in new[] { new Vector2(15.35f, 17.3f), new Vector2(21.7f, 23.65f) }) ChinaCabinet(d, 9.1f, zz.x, zz.y);
        // things on the sideboard: candelabra, flowers, fruit
        foreach (float sz in new[] { 17.3f, 21.7f })
        {
            NoCol(Cyl("Candelabra", d, 22.6f, 0.9f, sz, 0.06f, 0.45f, "Gold"));
            NoCol(Beam(d, "CandelabraArm", new Vector3(22.6f, 1.3f, sz - 0.2f), new Vector3(22.6f, 1.3f, sz + 0.2f), 0.03f, "Gold"));
            foreach (float dz in new[] { -0.2f, 0f, 0.2f })
            {
                NoCol(Cyl("Candle", d, 22.6f, 1.3f, sz + dz, 0.05f, 0.18f, "White"));
                NoCol(Prim(PrimitiveType.Sphere, "Flame", d, new Vector3(22.6f, 1.52f, sz + dz), new Vector3(0.03f, 0.06f, 0.03f), "Flame"));
            }
        }
        Vase(d, new Vector3(22.6f, 0.9f, 18.6f));
        Vase(d, new Vector3(22.6f, 0.9f, 20.4f));
        CandleSconce(d, new Vector3(22.9f, 2.3f, 17.6f), Vector3.left);
        CandleSconce(d, new Vector3(22.9f, 2.3f, 21.4f), Vector3.left);
        foreach (float wx in new[] { 11.5f, 20.5f }) SoftCurtainsX(d, 23.8f, wx, 0.05f, 3.85f, Vector3.back);
        Chandelier(d, new Vector3(13.2f, FloorY - 0.25f, 19.5f), 0.5f, 1.1f);
        Chandelier(d, new Vector3(18.8f, FloorY - 0.25f, 19.5f), 0.5f, 1.1f);
        FlowerStand(d, new Vector3(10.4f, 0, 15.6f));
        FlowerStand(d, new Vector3(21.7f, 0, 15.6f));
    }

    // tall glass cabinet against the x = 9 wall (faces +x) with plates and cups
    static void ChinaCabinet(Transform p, float x0, float z1, float z2)
    {
        RBox("ChinaCabinet", p, x0, 0, z1, x0 + 0.5f, 2.4f, z2, 0.03f, "White");
        NoCol(Box("ChinaBack", p, x0 + 0.03f, 0.9f, z1 + 0.06f, x0 + 0.05f, 2.3f, z2 - 0.06f, "SoftPink"));
        NoCol(Box("ChinaCrown", p, x0 - 0.02f, 2.4f, z1 - 0.05f, x0 + 0.56f, 2.52f, z2 + 0.05f, "Gold"));
        for (int s = 0; s < 3; s++)
        {
            float y = 0.95f + s * 0.45f;
            NoCol(Box("ChinaShelf", p, x0 + 0.03f, y, z1 + 0.06f, x0 + 0.47f, y + 0.02f, z2 - 0.06f, "White"));
            for (float z = z1 + 0.25f; z < z2 - 0.15f; z += 0.32f)
                NoCol(Lathe("ChinaPlate", p, "UnitDisc", UnitDiscProfile, new Vector3(x0 + 0.1f, y + 0.17f, z), new Vector3(0.14f, 0.015f, 0.14f), s == 1 ? "HotPink" : "White", false, 20)).transform.localRotation = Quaternion.Euler(0, 0, -80f);
        }
        NoCol(Box("ChinaGlass", p, x0 + 0.5f, 0.9f, z1 + 0.05f, x0 + 0.51f, 2.32f, z2 - 0.05f, "Glass"));
        NoCol(Box("ChinaSplit", p, x0 + 0.5f, 0.9f, (z1 + z2) / 2f - 0.02f, x0 + 0.52f, 2.32f, (z1 + z2) / 2f + 0.02f, "Gold"));
        for (int i = 0; i < 2; i++)
            NoCol(Box("ChinaDrawer", p, x0 + 0.5f, 0.1f + i * 0.38f, z1 + 0.08f, x0 + 0.52f, 0.42f + i * 0.38f, z2 - 0.08f, "SoftPink"));
    }

    // =====================================================================
    // GYM extras: cable machine, hip thrust station, power rack, kettlebells, plate tree, rubber floor
    // =====================================================================
    static void BuildGymExtras()
    {
        var g = Group("GymExtras", upper);
        float y = FloorY;
        NoCol(Box("RubberFloor", g, 30.8f, y, 5.65f, 37.85f, y + 0.012f, 8.2f, "Lilac"));
        NoCol(Box("RubberFloor", g, 23.15f, y, 5.75f, 28.4f, y + 0.012f, 7.9f, "Lilac"));
        CableCrossover(g, new Vector3(25.75f, y, 6.25f));
        HipThrust(g, new Vector3(33.0f, y, 9.6f));
        PowerRack(g, new Vector3(36.3f, y, 6.8f));
        // kettlebells in front of the dumbbell rack
        string[] kb = { "HotPink", "Lilac", "SoftPink", "HotPink", "Dark" };
        for (int i = 0; i < 5; i++)
        {
            Vector3 kp = new Vector3(29.4f + i * 0.5f, y, 6.75f);
            float s = 0.8f + i * 0.08f;
            NoCol(Prim(PrimitiveType.Sphere, "Kettlebell", g, kp + Vector3.up * 0.13f * s, Vector3.one * 0.26f * s, kb[i]));
            NoCol(Lathe("KettleHandle", g, "KettleHandle", new[] { new Vector2(0.06f, 0), new Vector2(0.085f, 0), new Vector2(0.085f, 0.02f), new Vector2(0.06f, 0.02f), new Vector2(0.06f, 0) }, kp + Vector3.up * 0.3f * s, Vector3.one * s, "Steel", false, 12)).transform.localRotation = Quaternion.Euler(90f, 0, 0);
        }
        // weight plate tree
        NoCol(Cyl("PlateTree", g, 37.3f, y, 8.9f, 0.08f, 1.3f, "Steel"));
        NoCol(Lathe("PlateTreeFoot", g, "UnitDisc", UnitDiscProfile, new Vector3(37.3f, y, 8.9f), new Vector3(0.35f, 0.04f, 0.35f), "Steel", false, 16));
        for (int i = 0; i < 3; i++)
            NoCol(Lathe("Plate", g, "WeightPlate", new[] { new Vector2(0.03f, 0), new Vector2(0.22f, 0), new Vector2(0.22f, 0.05f), new Vector2(0.03f, 0.05f), new Vector2(0.03f, 0) }, new Vector3(37.3f + (i % 2 == 0 ? -0.1f : 0.1f), y + 0.4f + i * 0.3f, 8.9f), Vector3.one * (1f - i * 0.15f), i == 1 ? "HotPink" : "Dark", false, 20)).transform.localRotation = Quaternion.Euler(0, 0, 90f);
        // towel shelf, water bottles, glowing heart on the wall between the windows
        RBox("TowelShelf", g, 37.3f, y, 13.6f, 37.85f, y + 1.2f, 14.7f, 0.03f, "White");
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 2; j++)
                NoCol(Beam(g, "RolledTowel", new Vector3(37.35f, y + 0.5f + j * 0.45f, 13.75f + i * 0.33f), new Vector3(37.8f, y + 0.5f + j * 0.45f, 13.75f + i * 0.33f), 0.15f, (i + j) % 2 == 0 ? "SoftPink" : "White"));
        for (int i = 0; i < 3; i++) NoCol(Cyl("WaterBottle", g, 37.45f + i * 0.13f, y + 1.2f, 14.2f, 0.07f, 0.22f, "Glass"));
        NeonHeart(g, new Vector3(37.82f, y + 2.3f, 10.25f), Vector3.left, 0.9f);
        Plant(g, new Vector3(23.6f, y, 8.2f), 1.0f);
    }

    // cable crossover: two towers with weight stacks and pulleys, a pull-up bar on top (centre pos, along x)
    static void CableCrossover(Transform p, Vector3 pos)
    {
        var c = Local(p, "CableMachine", pos, 0f);
        NoCol(Box("TopBar", c, -2.0f, 2.35f, -0.08f, 2.0f, 2.45f, 0.08f, "Steel"));
        NoCol(Beam(c, "PullUpBar", new Vector3(-0.7f, 2.3f, 0.35f), new Vector3(0.7f, 2.3f, 0.35f), 0.05f, "Steel"));
        foreach (float sx in new[] { -1.75f, 1.75f })
        {
            RBox("TowerFrame", c, sx - 0.35f, 0, -0.35f, sx + 0.35f, 2.45f, 0.35f, 0.03f, "White", true);
            NoCol(Box("Shroud", c, sx - 0.3f, 0.1f, 0.35f, sx + 0.3f, 2.2f, 0.37f, "HotPink"));
            for (int i = 0; i < 12; i++)
                NoCol(Box("StackPlate", c, sx - 0.2f, 0.15f + i * 0.07f, 0.36f, sx + 0.2f, 0.2f + i * 0.07f, 0.4f, i % 2 == 0 ? "Dark" : "Steel"));
            NoCol(Box("Guide", c, sx - 0.24f, 0.15f, 0.4f, sx - 0.22f, 2.2f, 0.42f, "Steel"));
            NoCol(Box("Guide", c, sx + 0.22f, 0.15f, 0.4f, sx + 0.24f, 2.2f, 0.42f, "Steel"));
            // pulleys high and low, a cable and a pink handle hanging from the high pulley
            float inner = sx < 0 ? sx + 0.42f : sx - 0.42f;
            foreach (float py in new[] { 2.1f, 0.35f })
                NoCol(Lathe("Pulley", c, "UnitDisc", UnitDiscProfile, new Vector3(inner, py, 0.3f), new Vector3(0.09f, 0.05f, 0.09f), "Dark", false, 16)).transform.localRotation = Quaternion.Euler(0, 0, 90f);
            NoCol(Beam(c, "Cable", new Vector3(inner, 2.1f, 0.3f), new Vector3(inner, 1.45f, 0.45f), 0.012f, "Dark"));
            NoCol(Beam(c, "Handle", new Vector3(inner - 0.1f, 1.42f, 0.45f), new Vector3(inner + 0.1f, 1.42f, 0.45f), 0.04f, "HotPink"));
        }
        Blocker(c, -2.1f, 0, -0.4f, 2.1f, 2.45f, 0.45f);
    }

    // hip thrust station: padded bench, barbell with pink foam pad and plates, a mat (centre pos)
    static void HipThrust(Transform p, Vector3 pos)
    {
        var h = Local(p, "HipThrust", pos, 0f);
        NoCol(RBox("ThrustMat", h, -1.2f, 0, -0.6f, 1.2f, 0.015f, 1.3f, 0.005f, "HotPink", false));
        RBox("ThrustBenchBase", h, -0.8f, 0, -1.25f, 0.8f, 0.3f, -0.85f, 0.03f, "White");
        RBox("ThrustPad", h, -0.8f, 0.3f, -1.27f, 0.8f, 0.46f, -0.83f, 0.06f, "HotPink");
        NoCol(Beam(h, "Barbell", new Vector3(-1.1f, 0.24f, 0.1f), new Vector3(1.1f, 0.24f, 0.1f), 0.035f, "Steel"));
        NoCol(Beam(h, "FoamPad", new Vector3(-0.22f, 0.24f, 0.1f), new Vector3(0.22f, 0.24f, 0.1f), 0.11f, "SoftPink"));
        foreach (float sx in new[] { -1f, 1f })
            for (int i = 0; i < 2; i++)
                NoCol(Lathe("Plate", h, "WeightPlate", new[] { new Vector2(0.03f, 0), new Vector2(0.22f, 0), new Vector2(0.22f, 0.05f), new Vector2(0.03f, 0.05f), new Vector2(0.03f, 0) }, new Vector3(sx * (0.78f + i * 0.06f), 0.24f, 0.1f), Vector3.one * (1f - i * 0.2f), i == 0 ? "HotPink" : "Dark", false, 20)).transform.localRotation = Quaternion.Euler(0, 0, 90f);
        // resistance band next to it
        NoCol(Lathe("GluteBand", h, "GluteBand", new[] { new Vector2(0.15f, 0), new Vector2(0.18f, 0), new Vector2(0.18f, 0.04f), new Vector2(0.15f, 0.04f), new Vector2(0.15f, 0) }, new Vector3(1.0f, 0.02f, 0.9f), Vector3.one, "Lilac", false, 16));
        Blocker(h, -1.15f, 0, -1.3f, 1.15f, 0.5f, 0.35f);
    }

    // power rack (squat rack) with a barbell on the hooks and plates on storage pegs
    static void PowerRack(Transform p, Vector3 pos)
    {
        var r = Local(p, "PowerRack", pos, 0f);
        foreach (float sx in new[] { -0.9f, 0.9f })
            foreach (float sz in new[] { -0.55f, 0.55f })
                NoCol(Box("RackPost", r, sx - 0.05f, 0, sz - 0.05f, sx + 0.05f, 2.3f, sz + 0.05f, "Dark"));
        foreach (float sz in new[] { -0.55f, 0.55f }) NoCol(Box("RackTop", r, -0.95f, 2.25f, sz - 0.05f, 0.95f, 2.32f, sz + 0.05f, "Dark"));
        foreach (float sx in new[] { -0.9f, 0.9f }) NoCol(Box("RackTopSide", r, sx - 0.05f, 2.25f, -0.6f, sx + 0.05f, 2.32f, 0.6f, "Dark"));
        foreach (float sx in new[] { -0.9f, 0.9f }) NoCol(Box("JHook", r, sx - 0.06f, 1.35f, 0.6f, sx + 0.06f, 1.42f, 0.72f, "HotPink"));
        NoCol(Beam(r, "Barbell", new Vector3(-1.25f, 1.47f, 0.66f), new Vector3(1.25f, 1.47f, 0.66f), 0.035f, "Steel"));
        foreach (float sx in new[] { -1.12f, 1.12f })
            NoCol(Lathe("Plate", r, "WeightPlate", new[] { new Vector2(0.03f, 0), new Vector2(0.22f, 0), new Vector2(0.22f, 0.05f), new Vector2(0.03f, 0.05f), new Vector2(0.03f, 0) }, new Vector3(sx, 1.47f, 0.66f), Vector3.one, "HotPink", false, 20)).transform.localRotation = Quaternion.Euler(0, 0, 90f);
        NoCol(Beam(r, "PullUpBar", new Vector3(-0.9f, 2.25f, 0.6f), new Vector3(0.9f, 2.25f, 0.6f), 0.04f, "Steel"));
        Blocker(r, -1.0f, 0, -0.65f, 1.0f, 2.32f, 0.75f);
    }

}
