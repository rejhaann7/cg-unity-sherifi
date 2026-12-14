// Riri's Dream House - version 8, round 4
// File 8: bedroom and glam room
//   - bedroom: curtains, study desk with a laptop and a pin board, make-up vanity with a Hollywood mirror,
//     TV, teddy bear and heart pillow on the bed, neon heart, pictures, rug and lamp
//   - glam room: two turning clothes carousels instead of the rails, make-up on every desk,
//     magazine covers (made-up magazines RIRI, GLAM and DREAM with Riri on the cover) and award certificates,
//     gold trophies on a shelf
using UnityEngine;
using UnityEditor;

public static partial class DreamHouseBuilder
{
    // =====================================================================
    // BEDROOM
    // =====================================================================
    static void BuildBedroomMore()
    {
        var b = Group("BedroomExtras", upper);
        float y = FloorY;
        foreach (float wz in new[] { 2.5f, 12.5f }) SoftCurtains(b, 0.2f, wz, y + 0.05f, y + 3.3f, Vector3.right);
        var dr = Local(b, "BalconyDrapes", new Vector3(4.5f, 0, 0.18f), -90f);
        DoorDrapes(dr, 0f, 0f, 1.0f, y + 0.05f, y + 3.3f);
        // study desk under the window side, with a pink laptop, lamp, books and a pin board
        RBox("StudyDesk", b, 0.5f, y + 0.72f, 0.2f, 2.6f, y + 0.78f, 0.85f, 0.02f, "White");
        foreach (float lx in new[] { 0.58f, 2.52f }) foreach (float lz in new[] { 0.28f, 0.77f })
                NoCol(Cyl("DeskLeg", b, lx, y, lz, 0.05f, 0.72f, "Gold"));
        Blocker(b, 0.5f, y, 0.2f, 2.6f, y + 0.78f, 0.85f);
        RBox("LaptopBase", b, 1.2f, y + 0.78f, 0.42f, 1.6f, y + 0.8f, 0.7f, 0.01f, "HotPink", false);
        var scr = Local(b, "LaptopScreen", new Vector3(1.4f, y + 0.8f, 0.43f), 0f);
        scr.localRotation = Quaternion.Euler(-15f, 0, 0);
        NoCol(Box("LaptopLid", scr, -0.2f, 0, -0.01f, 0.2f, 0.27f, 0.01f, "HotPink"));
        NoCol(Box("LaptopDisplay", scr, -0.18f, 0.02f, 0.011f, 0.18f, 0.25f, 0.015f, "Sky"));
        TableLamp(b, new Vector3(2.3f, y + 0.78f, 0.45f));
        string[] book = { "Lilac", "HotPink", "Cloth6" };
        for (int i = 0; i < 3; i++) NoCol(RBox("DeskBook", b, 0.65f, y + 0.78f + i * 0.045f, 0.35f, 0.95f, y + 0.82f + i * 0.045f, 0.62f, 0.01f, book[i], false));
        NoCol(Cyl("PenCup", b, 1.95f, y + 0.78f, 0.4f, 0.08f, 0.11f, "Gold"));
        NoCol(Box("PinBoard", b, 0.85f, y + 1.3f, 0.18f, 2.25f, y + 2.1f, 0.2f, "Cream"));
        NoCol(Box("PinBoardFrame", b, 0.81f, y + 1.26f, 0.17f, 2.29f, y + 1.3f, 0.21f, "Gold"));
        NoCol(Box("PinBoardFrame", b, 0.81f, y + 2.1f, 0.17f, 2.29f, y + 2.14f, 0.21f, "Gold"));
        string[] note = { "HotPink", "Cloth5", "Cloth6", "Lilac", "Cloth7", "SoftPink" };
        for (int i = 0; i < 6; i++)
            NoCol(Box("Note", b, 1.0f + (i % 3) * 0.42f, y + 1.4f + (i / 3) * 0.33f, 0.2f, 1.25f + (i % 3) * 0.42f, y + 1.62f + (i / 3) * 0.33f, 0.205f, note[i]));
        Chair(b, new Vector3(1.55f, y, 1.35f), 180f, "HotPink");
        // make-up vanity with a Hollywood mirror on the wall to the bathroom
        RBox("Vanity", b, 1.3f, y, 14.35f, 2.9f, y + 0.78f, 14.9f, 0.03f, "White");
        NoCol(Box("VanityTrim", b, 1.3f, y + 0.74f, 14.33f, 2.9f, y + 0.78f, 14.35f, "Gold"));
        HollywoodMirror(b, 2.1f, y + 1.15f, 14.9f, 1.0f, 1.0f);
        Makeup(b, new Vector3(2.1f, y + 0.78f, 14.6f));
        Lathe("VanityPouf", b, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(2.1f, y, 13.8f), Vector3.one * 0.8f, "HotPink");
        Lathe("VanityRug", b, "UnitDisc", UnitDiscProfile, new Vector3(2.1f, y + 0.006f, 13.6f), new Vector3(0.9f, 0.012f, 0.6f), "SoftPink", false, 32);
        // TV on the wall opposite the bed
        RBox("TVConsole", b, 8.4f, y, 6.5f, 8.9f, y + 0.55f, 8.5f, 0.03f, "White");
        NoCol(Box("TVConsoleGold", b, 8.38f, y + 0.5f, 6.5f, 8.4f, y + 0.55f, 8.5f, "Gold"));
        NoCol(Box("TVFrame", b, 8.84f, y + 1.15f, 6.65f, 8.9f, y + 2.15f, 8.35f, "White"));
        NoCol(Box("TVScreen", b, 8.82f, y + 1.2f, 6.7f, 8.84f, y + 2.1f, 8.3f, "Dark"));
        Vase(b, new Vector3(8.65f, y + 0.55f, 6.8f));
        Plant(b, new Vector3(8.65f, y + 0.55f, 8.2f), 0.35f);
        // teddy bear and a heart pillow on the bed, neon heart above it
        Teddy(b, new Vector3(1.75f, y + 0.75f, 6.75f), "SoftPink");
        HeartPillow(b, new Vector3(1.25f, y + 1.0f, 7.5f), Vector3.right, 0.45f);
        NeonHeart(b, new Vector3(0.2f, y + 2.35f, 7.5f), Vector3.right, 0.55f);
        // picture over the sofa, floor lamp
        FrameArt(b, new Vector3(7.2f, y + 2.3f, 14.89f), Vector3.back, 1.4f, 0.9f, 3);
        FloorLamp(b, new Vector3(5.5f, y, 14.5f));

        // ---- version 8 round 5: more beautiful bedroom ----
        // tufted headboard (gold buttons) and full pink drapes on the bed posts, with a scalloped valance on the canopy
        for (int r = 0; r < 3; r++)
            for (int k = 0; k < 9; k++)
                NoCol(Prim(PrimitiveType.Sphere, "Tuft", b, new Vector3(0.39f, y + 1.05f + r * 0.3f, 7.5f - 1.6f + k * 0.4f + (r % 2) * 0.2f - 0.1f), Vector3.one * 0.06f, "Gold"));
        foreach (float pz in new[] { 5.65f, 9.35f })
            foreach (float px in new[] { 0.4f, 3.6f })
            {
                for (int k = 0; k < 3; k++)
                    NoCol(Cyl("BedDrape", b, px + (k - 1) * 0.08f, y + 0.05f, pz + (pz < 7.5f ? -0.12f : 0.12f), 0.11f, 2.55f, k == 1 ? "HotPink" : "SoftPink"));
                NoCol(Prim(PrimitiveType.Sphere, "DrapeTie", b, new Vector3(px, y + 1.1f, pz + (pz < 7.5f ? -0.12f : 0.12f)), new Vector3(0.3f, 0.09f, 0.14f), "Gold"));
            }
        for (int k = 0; k < 9; k++)
        {
            NoCol(Prim(PrimitiveType.Sphere, "Valance", b, new Vector3(0.45f + k * 0.4f, y + 2.55f, 5.55f), new Vector3(0.42f, 0.22f, 0.08f), "HotPink"));
            NoCol(Prim(PrimitiveType.Sphere, "Valance", b, new Vector3(0.45f + k * 0.4f, y + 2.55f, 9.45f), new Vector3(0.42f, 0.22f, 0.08f), "HotPink"));
        }
        // two pink velvet armchairs in front of the TV, with a small gold table and flowers
        Armchair(b, new Vector3(6.8f, y, 6.55f), 90f, "HotPink");
        Armchair(b, new Vector3(6.8f, y, 8.45f), 90f, "HotPink");
        Lathe("TVTable", b, "UnitDisc", UnitDiscProfile, new Vector3(6.9f, y + 0.5f, 7.5f), new Vector3(0.25f, 0.03f, 0.25f), "White");
        NoCol(Cyl("TVTableLeg", b, 6.9f, y, 7.5f, 0.06f, 0.5f, "Gold"));
        Vase(b, new Vector3(6.9f, y + 0.53f, 7.5f));
        // chaise longue by the window, with a heart pillow and a throw
        RBox("Chaise", b, 1.15f, y + 0.2f, 10.75f, 2.05f, y + 0.48f, 12.6f, 0.1f, "HotPink");
        var cb = MeshObj("ChaiseBack", b, RoundedBoxMesh(new Vector3(0.9f, 0.16f, 0.75f), 0.07f), "HotPink", 0, new Vector3(1.6f, y + 0.72f, 12.45f), Vector3.one, Quaternion.Euler(-55f, 0, 0));
        foreach (float lx in new[] { 1.25f, 1.95f }) foreach (float lz in new[] { 10.85f, 12.5f }) NoCol(Cyl("ChaiseLeg", b, lx, y, lz, 0.05f, 0.2f, "Gold"));
        RBox("ChaiseThrow", b, 1.12f, y + 0.46f, 10.9f, 2.08f, y + 0.5f, 11.5f, 0.02f, "White", false);
        HeartPillow(b, new Vector3(1.6f, y + 0.78f, 12.15f), Vector3.back, 0.4f);
        Lathe("ChaiseRug", b, "UnitDisc", UnitDiscProfile, new Vector3(2.4f, y + 0.006f, 11.6f), new Vector3(0.75f, 0.012f, 0.75f), "White", false, 32);
        // tall gold floor mirror leaning on the wall
        RBox("FloorMirrorFrame", b, 8.78f, y, 10.9f, 8.9f, y + 2.25f, 12.1f, 0.04f, "Gold");
        NoCol(Box("FloorMirror", b, 8.76f, y + 0.08f, 11.0f, 8.78f, y + 2.17f, 12.0f, "Mirror"));
        // shelf above the TV with a plush bunny, books and a little plant
        RBox("WallShelf", b, 8.62f, y + 2.45f, 6.7f, 8.9f, y + 2.5f, 8.3f, 0.01f, "White", false);
        for (int i = 0; i < 4; i++) NoCol(RBox("ShelfBook", b, 8.66f, y + 2.5f, 6.8f + i * 0.08f, 8.86f, y + 2.75f + (i % 2) * 0.04f, 6.86f + i * 0.08f, 0.01f, new[] { "HotPink", "Lilac", "Cloth6", "Cloth5" }[i], false));
        Vase(b, new Vector3(8.76f, y + 2.5f, 7.6f));
        Plant(b, new Vector3(8.74f, y + 2.5f, 8.1f), 0.3f);
        // pink pouf and a soft round rug by the desk
        Lathe("DeskPouf", b, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(3.0f, y, 1.6f), Vector3.one * 0.8f, "Lilac");
    }

    // make-up set on a table top: palette, lipsticks, brushes in a cup, perfume, compact mirror
    static void Makeup(Transform p, Vector3 pos)
    {
        NoCol(RBox("Palette", p, pos.x - 0.6f, pos.y, pos.z - 0.1f, pos.x - 0.28f, pos.y + 0.02f, pos.z + 0.1f, 0.01f, "HotPink", false));
        string[] eye = { "Cloth5", "SoftPink", "Lilac", "Cloth8", "Gold", "Cloth9", "Flower1", "Cloth6" };
        for (int i = 0; i < 8; i++)
            NoCol(Cyl("Eyeshadow", p, pos.x - 0.56f + (i % 4) * 0.08f, pos.y + 0.02f, pos.z - 0.045f + (i / 4) * 0.09f, 0.06f, 0.005f, eye[i]));
        string[] lip = { "HotPink", "Cloth10", "Cloth4", "SoftPink", "Cloth8" };
        for (int i = 0; i < 5; i++)
        {
            float x = pos.x - 0.16f + i * 0.065f;
            NoCol(Cyl("LipstickCase", p, x, pos.y, pos.z + 0.02f, 0.035f, 0.06f, "Gold"));
            NoCol(Cyl("Lipstick", p, x, pos.y + 0.06f, pos.z + 0.02f, 0.026f, 0.035f, lip[i]));
        }
        NoCol(Cyl("BrushCup", p, pos.x + 0.25f, pos.y, pos.z + 0.03f, 0.09f, 0.12f, "Gold"));
        for (int i = 0; i < 5; i++)
        {
            Vector3 b0 = new Vector3(pos.x + 0.25f + (i - 2) * 0.012f, pos.y + 0.05f, pos.z + 0.03f);
            Vector3 b1 = b0 + new Vector3((i - 2) * 0.03f, 0.2f, (i % 2) * 0.02f);
            NoCol(Beam(p, "Brush", b0, b1, 0.012f, i % 2 == 0 ? "Dark" : "HotPink"));
            NoCol(Prim(PrimitiveType.Sphere, "BrushTip", p, b1, new Vector3(0.025f, 0.05f, 0.025f), "Cream"));
        }
        Perfumes(p, new Vector3(pos.x + 0.48f, pos.y, pos.z - 0.02f));
        NoCol(Lathe("Compact", p, "UnitDisc", UnitDiscProfile, new Vector3(pos.x - 0.2f, pos.y, pos.z - 0.08f), new Vector3(0.05f, 0.015f, 0.05f), "Gold", false, 16));
    }

    // soft teddy bear sitting at pos (bottom of the body)
    static void Teddy(Transform p, Vector3 pos, string mat)
    {
        NoCol(Prim(PrimitiveType.Sphere, "TeddyBody", p, pos + Vector3.up * 0.17f, new Vector3(0.3f, 0.34f, 0.28f), mat));
        NoCol(Prim(PrimitiveType.Sphere, "TeddyHead", p, pos + Vector3.up * 0.43f, Vector3.one * 0.24f, mat));
        foreach (float s in new[] { -1f, 1f })
        {
            NoCol(Prim(PrimitiveType.Sphere, "TeddyEar", p, pos + new Vector3(0, 0.55f, s * 0.1f), Vector3.one * 0.09f, mat));
            NoCol(Prim(PrimitiveType.Sphere, "TeddyArm", p, pos + new Vector3(0.05f, 0.22f, s * 0.15f), new Vector3(0.1f, 0.16f, 0.1f), mat));
            NoCol(Prim(PrimitiveType.Sphere, "TeddyLeg", p, pos + new Vector3(0.12f, 0.05f, s * 0.08f), new Vector3(0.14f, 0.1f, 0.11f), mat));
            NoCol(Prim(PrimitiveType.Sphere, "TeddyEye", p, pos + new Vector3(0.11f, 0.46f, s * 0.04f), Vector3.one * 0.025f, "Dark"));
        }
        NoCol(Prim(PrimitiveType.Sphere, "TeddyNose", p, pos + new Vector3(0.12f, 0.41f, 0), Vector3.one * 0.05f, "HotPink"));
        NoCol(Prim(PrimitiveType.Sphere, "TeddyBow", p, pos + new Vector3(0.1f, 0.31f, 0), new Vector3(0.05f, 0.06f, 0.14f), "HotPink"));
    }

    // heart-shaped pillow (two balls and a turned cube, a bit thick)
    static void HeartPillow(Transform p, Vector3 pos, Vector3 facing, float s)
    {
        var h = Local(p, "HeartPillow", pos, 0f);
        h.localRotation = Quaternion.LookRotation(facing);
        NoCol(Prim(PrimitiveType.Sphere, "Heart", h, new Vector3(-0.27f * s, 0.18f * s, 0), new Vector3(0.6f * s, 0.6f * s, 0.25f * s), "HotPink"));
        NoCol(Prim(PrimitiveType.Sphere, "Heart", h, new Vector3(0.27f * s, 0.18f * s, 0), new Vector3(0.6f * s, 0.6f * s, 0.25f * s), "HotPink"));
        var tip = NoCol(Prim(PrimitiveType.Cube, "Heart", h, new Vector3(0, -0.12f * s, 0), new Vector3(0.6f * s, 0.6f * s, 0.22f * s), "HotPink"));
        tip.transform.localRotation = Quaternion.Euler(0, 0, 45f);
    }

    // =====================================================================
    // GLAM ROOM
    // =====================================================================
    static void BuildGlamMore()
    {
        var gr = Group("GlamRoomExtras", upper);
        float y = FloorY;
        // two turning clothes carousels (like in the closets) instead of the four rails
        ClothesCarousel(gr, new Vector3(11.3f, y, 16.9f), 0.8f);
        ClothesCarousel(gr, new Vector3(20.7f, y, 16.9f), 0.8f);
        // make-up on every desk
        foreach (float cx in new[] { 11.5f, LobbyCX, 20.5f }) Makeup(gr, new Vector3(cx, y + 0.78f, 23.45f));
        // magazine covers with Riri on the cover, and award certificates
        MagazineFrame(gr, new Vector3(13.4f, y + 2.2f, 15.12f), Vector3.forward, 0.6f, 0.8f, "Cover4");   // windows on the back wall now
        MagazineFrame(gr, new Vector3(18.6f, y + 2.2f, 15.12f), Vector3.forward, 0.6f, 0.8f, "Cover1");
        MagazineFrame(gr, new Vector3(9.12f, y + 2.0f, 21.15f), Vector3.right, 0.6f, 0.8f, "Cover2");
        MagazineFrame(gr, new Vector3(9.12f, y + 2.0f, 22.5f), Vector3.right, 0.6f, 0.8f, "Cover3");
        MagazineFrame(gr, new Vector3(9.12f, y + 3.35f, 16.9f), Vector3.right, 1.0f, 0.75f, "Award2");
        MagazineFrame(gr, new Vector3(22.88f, y + 2.0f, 15.95f), Vector3.left, 0.6f, 0.8f, "Cover1");
        MagazineFrame(gr, new Vector3(22.88f, y + 2.0f, 17.3f), Vector3.left, 0.6f, 0.8f, "Cover3");
        MagazineFrame(gr, new Vector3(22.88f, y + 2.35f, 22.35f), Vector3.left, 1.0f, 0.75f, "Award1");
        // shelf with gold trophies under the award
        RBox("TrophyShelf", gr, 22.5f, y + 1.2f, 21.6f, 22.9f, y + 1.25f, 23.1f, 0.01f, "White", false);
        NoCol(Box("TrophyShelfGold", gr, 22.48f, y + 1.18f, 21.6f, 22.5f, y + 1.25f, 23.1f, "Gold"));
        for (int i = 0; i < 3; i++) Trophy(gr, new Vector3(22.7f, y + 1.25f, 21.9f + i * 0.45f), i == 1 ? 1.3f : 1f);
        RBox("TrophyStand", gr, 22.3f, y, 21.6f, 22.9f, y + 0.9f, 23.1f, 0.03f, "SoftPink");
        Vase(gr, new Vector3(22.6f, y + 0.9f, 22.35f));
        // ---- version 8 round 5: sofa group in the middle instead of the round sofa ----
        Lathe("GlamRugEdge", gr, "UnitDisc", UnitDiscProfile, new Vector3(LobbyCX, y + 0.003f, 19.4f), new Vector3(3.55f, 0.008f, 2.35f), "Gold", false, 48);
        Lathe("GlamRug", gr, "UnitDisc", UnitDiscProfile, new Vector3(LobbyCX, y + 0.005f, 19.4f), new Vector3(3.45f, 0.008f, 2.25f), "SoftPink", false, 48);
        Sofa(gr, new Vector3(LobbyCX, y, 17.75f), 0f, 2.8f, "HotPink", "SoftPink");
        Sofa(gr, new Vector3(LobbyCX, y, 21.05f), 180f, 2.8f, "HotPink", "SoftPink");
        string[] cush = { "Cloth5", "White", "Lilac" };
        for (int i = 0; i < 3; i++)
        {
            float cx = LobbyCX - 0.85f + i * 0.85f;
            RBox("SofaCushion", gr, cx - 0.2f, y + 0.6f, 17.66f, cx + 0.2f, y + 0.92f, 17.8f, 0.07f, cush[i], false);
            RBox("SofaCushion", gr, cx - 0.2f, y + 0.6f, 21.0f, cx + 0.2f, y + 0.92f, 21.14f, 0.07f, cush[2 - i], false);
        }
        // tufts on the sofa backs
        foreach (float bz in new[] { 17.23f, 21.57f })
            for (int k = 0; k < 10; k++)
                NoCol(Prim(PrimitiveType.Sphere, "Tuft", gr, new Vector3(LobbyCX - 1.1f + k * 0.245f, y + 0.85f, bz), Vector3.one * 0.05f, "Gold"));
        Armchair(gr, new Vector3(13.9f, y, 19.4f), 90f, "Lilac");
        Armchair(gr, new Vector3(18.1f, y, 19.4f), -90f, "Lilac");
        // glass coffee table on a gold base, with magazines, flowers and macarons
        Lathe("GlamTableTop", gr, "UnitDisc", UnitDiscProfile, new Vector3(LobbyCX, y + 0.42f, 19.4f), new Vector3(0.9f, 0.03f, 0.5f), "Glass", true, 40);
        NoCol(Lathe("GlamTableRim", gr, "UnitDisc", UnitDiscProfile, new Vector3(LobbyCX, y + 0.41f, 19.4f), new Vector3(0.93f, 0.02f, 0.53f), "Gold", false, 40));
        foreach (float lx in new[] { -0.6f, 0.6f }) NoCol(Cyl("GlamTableLeg", gr, LobbyCX + lx, y, 19.4f, 0.08f, 0.41f, "Gold"));
        Vase(gr, new Vector3(LobbyCX, y + 0.45f, 19.4f));
        MacaronTower(gr, new Vector3(LobbyCX + 0.45f, y + 0.45f, 19.45f));
        string[] mag = { "HotPink", "Cloth6", "Lilac" };
        for (int i = 0; i < 3; i++) NoCol(RBox("Magazine", gr, LobbyCX - 0.7f + i * 0.02f, y + 0.45f + i * 0.012f, 19.25f, LobbyCX - 0.4f + i * 0.02f, y + 0.46f + i * 0.012f, 19.65f, 0.005f, mag[i], false));
        Lathe("GlamPouf", gr, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(LobbyCX - 2.4f, y, 21.3f), Vector3.one * 0.8f, "Gold");
        Lathe("GlamPouf", gr, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(LobbyCX + 2.4f, y, 17.5f), Vector3.one * 0.8f, "Gold");
        // big neon heart above the middle mirror, flowers in the corners
        NeonHeart(gr, new Vector3(LobbyCX, y + 3.55f, 23.8f), Vector3.back, 0.9f);
        FlowerStand(gr, new Vector3(9.75f, y, 23.3f));
        FlowerStand(gr, new Vector3(22.3f, y, 18.4f));
        // more light on the desks
        foreach (float cx in new[] { 11.5f, LobbyCX, 20.5f }) Pendant(gr, new Vector3(cx, LobbyH - 0.1f, 22.3f), 1.3f);
    }

    // texture of a cover or certificate as a material (the PNG files are in Assets/Textures)
    static string CoverMat(string name)
    {
        string key = name + "Mat";
        if (mats.ContainsKey(key) && mats[key] != null) return key;
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/" + name + ".png");
        if (tex == null) return "SoftPink";
        TexMatAsset(key, tex, Color.white, 0.35f);
        return key;
    }

    // framed picture with a texture (magazine cover or certificate) on a wall facing "facing"
    static void MagazineFrame(Transform p, Vector3 centre, Vector3 facing, float w, float h, string tex)
    {
        var f = new GameObject("Magazine_" + tex).transform;
        f.SetParent(p, false); f.localPosition = centre; f.localRotation = Quaternion.LookRotation(facing);
        RBox("Frame", f, -w / 2 - 0.06f, -h / 2 - 0.06f, 0, w / 2 + 0.06f, h / 2 + 0.06f, 0.04f, 0.02f, "Gold", false);
        var q = NoCol(Prim(PrimitiveType.Quad, "Cover", f, new Vector3(0, 0, 0.045f), new Vector3(w, h, 1f), CoverMat(tex)));
        q.transform.localRotation = Quaternion.Euler(0, 180f, 0);
    }

    // gold trophy cup
    static void Trophy(Transform p, Vector3 pos, float s)
    {
        NoCol(Lathe("Trophy", p, "Trophy", new[] { new Vector2(0, 0), new Vector2(0.07f, 0), new Vector2(0.07f, 0.04f), new Vector2(0.025f, 0.06f), new Vector2(0.02f, 0.14f), new Vector2(0.06f, 0.17f), new Vector2(0.09f, 0.24f), new Vector2(0.1f, 0.33f), new Vector2(0, 0.31f) }, pos, Vector3.one * s, "Gold", false, 20));
        foreach (float side in new[] { -1f, 1f })
            NoCol(Prim(PrimitiveType.Sphere, "TrophyHandle", p, pos + new Vector3(0, 0.26f * s, side * 0.11f * s), new Vector3(0.03f, 0.08f, 0.04f) * s, "Gold"));
        NoCol(Box("TrophyBase", p, pos.x - 0.07f * s, pos.y, pos.z - 0.07f * s, pos.x + 0.07f * s, pos.y + 0.03f, pos.z + 0.07f * s, "White"));
    }
}
