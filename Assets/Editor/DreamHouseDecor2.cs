// Riri's Dream House - version 8, round 3
// File 6: more decoration
//   - kitchen: the empty wall behind the island becomes a coffee and dessert bar
//   - living room: big rug, curtains, more cushions, pictures, lamps, flowers
//   - big bathroom: curtains, bubbles and rose petals in the tub, towels, shelves, rugs, pictures
//   - closets: turning clothes carousels (like in the Barbie cartoon), rugs, lights, perfume and jewellery
using UnityEngine;
using UnityEditor;

public static partial class DreamHouseBuilder
{
    // =====================================================================
    // KITCHEN: coffee and dessert bar on the wall to the living room (z = 12)
    // =====================================================================
    static void BuildKitchenFront()
    {
        var k = Group("KitchenCoffeeBar");
        float zf = 12.1f, x1 = 1.2f, x2 = 7.5f, zp = zf + 0.6f;
        Cabinets(k, x1, zf, x2, zp, Vector3.forward);
        // white panels with a gold diamond on every door (same as the other kitchen cabinets)
        int n = Mathf.Max(1, Mathf.RoundToInt((x2 - x1) / 0.6f));
        float w = (x2 - x1) / n;
        for (int i = 0; i < n; i++)
        {
            float cx = x1 + w * (i + 0.5f);
            NoCol(Box("DoorPanel", k, cx - w / 2 + 0.09f, 0.18f, zp + 0.025f, cx + w / 2 - 0.09f, 0.72f, zp + 0.035f, "White"));
            NoCol(Beam(k, "Lattice", new Vector3(cx - w / 2 + 0.13f, 0.22f, zp + 0.04f), new Vector3(cx + w / 2 - 0.13f, 0.68f, zp + 0.04f), 0.022f, "Gold"));
            NoCol(Beam(k, "Lattice", new Vector3(cx + w / 2 - 0.13f, 0.22f, zp + 0.04f), new Vector3(cx - w / 2 + 0.13f, 0.68f, zp + 0.04f), 0.022f, "Gold"));
        }
        NoCol(Box("Backsplash", k, x1, 0.95f, zf, x2, 1.6f, zf + 0.03f, "White"));
        for (float bx = x1 + 0.13f; bx < x2 - 0.1f; bx += 0.3f)
            NoCol(Box("BacksplashTile", k, bx, 1.2f, zf + 0.03f, bx + 0.15f, 1.35f, zf + 0.035f, "SoftPink"));
        // pink glass cabinets on both sides (KitchenUpper is built for a wall facing -z, so it is turned round)
        foreach (var seg in new[] { new Vector2(x1, 3.3f), new Vector2(5.4f, x2) })
        {
            float cx = (seg.x + seg.y) / 2f, hw = (seg.y - seg.x) / 2f;
            var t = Local(k, "UpperFront", new Vector3(cx, 0, zf), 180f);
            KitchenUpper(t, -hw, hw, 1.6f, 2.75f, 0f);
        }
        // in the middle: neon heart with a small white shelf under it
        NeonHeart(k, new Vector3(4.35f, 2.45f, zf), Vector3.forward, 0.75f);
        RBox("NookShelf", k, 3.55f, 1.75f, zf, 5.15f, 1.8f, zf + 0.25f, 0.01f, "White", false);
        NoCol(Box("NookShelfGold", k, 3.55f, 1.73f, zf + 0.24f, 5.15f, 1.75f, zf + 0.26f, "Gold"));
        for (int i = 0; i < 3; i++)
            NoCol(Lathe("Jar", k, "Jar", new[] { new Vector2(0, 0), new Vector2(0.07f, 0), new Vector2(0.07f, 0.18f), new Vector2(0.05f, 0.2f), new Vector2(0, 0.21f) }, new Vector3(3.85f + i * 0.25f, 1.8f, zf + 0.13f), Vector3.one, "Glass", false, 12));
        Plant(k, new Vector3(4.85f, 1.8f, zf + 0.13f), 0.3f);

        // ---- on the counter (top at y = 0.95) ----
        float y = 0.95f, zc = zf + 0.33f;
        CakeStand(k, new Vector3(1.6f, y, zc));
        NoCol(Lathe("CakeDome", k, "CakeDome", new[] { new Vector2(0, 0), new Vector2(0.2f, 0), new Vector2(0.19f, 0.15f), new Vector2(0.12f, 0.27f), new Vector2(0, 0.3f), new Vector2(0, 0.32f) }, new Vector3(1.6f, y + 0.165f, zc), Vector3.one, "Glass", false, 20));
        NoCol(Prim(PrimitiveType.Sphere, "DomeKnob", k, new Vector3(1.6f, y + 0.5f, zc), Vector3.one * 0.05f, "Gold"));
        MacaronTower(k, new Vector3(2.35f, y, zc));
        // pink coffee machine with cups
        RBox("CoffeeMachine2", k, 3.15f, y, zf + 0.1f, 3.6f, y + 0.48f, zf + 0.5f, 0.05f, "HotPink", false);
        NoCol(Box("CoffeeSpout", k, 3.32f, y + 0.25f, zf + 0.48f, 3.43f, y + 0.3f, zf + 0.54f, "Gold"));
        NoCol(Cyl("CoffeeCup", k, 3.38f, y, zf + 0.45f, 0.08f, 0.08f, "White"));
        for (int i = 0; i < 3; i++)
            NoCol(Cyl("CupStack", k, 3.85f, y + i * 0.085f, zc, 0.09f - i * 0.004f, 0.08f, i == 1 ? "HotPink" : "White"));
        MugTree(k, new Vector3(5.5f, y, zc));
        string[] fill = { "Flower1", "Cloth5", "Cloth7" };
        for (int i = 0; i < 3; i++)
        {
            Vector3 jp = new Vector3(6.05f + i * 0.28f, y, zc);
            NoCol(Lathe("CookieJar", k, "CookieJar", new[] { new Vector2(0, 0), new Vector2(0.1f, 0), new Vector2(0.11f, 0.2f), new Vector2(0.07f, 0.24f), new Vector2(0, 0.25f) }, jp, Vector3.one * (1f - i * 0.12f), "Glass", false, 16));
            NoCol(Prim(PrimitiveType.Sphere, "Cookies", k, jp + Vector3.up * 0.09f * (1f - i * 0.12f), new Vector3(0.17f, 0.14f, 0.17f) * (1f - i * 0.12f), fill[i]));
            NoCol(Prim(PrimitiveType.Sphere, "JarLid", k, jp + Vector3.up * 0.25f * (1f - i * 0.12f), new Vector3(0.1f, 0.04f, 0.1f), "Gold"));
        }
        Vase(k, new Vector3(7.15f, y, zc));
        NoCol(Lathe("FruitBowl", k, "Bowl", new[] { new Vector2(0, 0), new Vector2(0.08f, 0), new Vector2(0.2f, 0.1f), new Vector2(0.18f, 0.11f), new Vector2(0, 0.03f) }, new Vector3(4.65f, y, zc), Vector3.one, "Gold", false, 20));
        string[] fruit = { "Plant2", "Flower1", "Cloth5", "Plant2", "Cloth8" };
        for (int i = 0; i < 5; i++)
            NoCol(Prim(PrimitiveType.Sphere, "Fruit", k, new Vector3(4.65f + (i - 2) * 0.06f, y + 0.08f + (i % 2) * 0.04f, zc + (i % 2) * 0.05f - 0.02f), Vector3.one * 0.09f, fruit[i]));
        CandleSconce(k, new Vector3(0.95f, 2.2f, zf), Vector3.forward);
        CandleSconce(k, new Vector3(7.75f, 2.2f, zf), Vector3.forward);
    }

    // tower of macarons in many colours on a gold plate
    static void MacaronTower(Transform p, Vector3 pos)
    {
        NoCol(Lathe("MacaronPlate", p, "UnitDisc", UnitDiscProfile, pos, new Vector3(0.17f, 0.02f, 0.17f), "Gold", false, 20));
        string[] col = { "Flower1", "Cloth7", "Cloth5", "Lilac", "SoftPink", "Cloth6" };
        for (int layer = 0; layer < 5; layer++)
        {
            float r = 0.13f - layer * 0.022f;
            int count = Mathf.Max(1, 8 - layer * 2);
            for (int i = 0; i < count; i++)
            {
                Vector3 c = pos + Vector3.up * (0.04f + layer * 0.05f) + (count == 1 ? Vector3.zero : Dir(i * 360f / count + layer * 20f) * r);
                NoCol(Prim(PrimitiveType.Sphere, "Macaron", p, c, new Vector3(0.06f, 0.035f, 0.06f), col[(i + layer) % col.Length]));
            }
        }
    }

    // gold mug tree with four coloured mugs
    static void MugTree(Transform p, Vector3 pos)
    {
        NoCol(Lathe("MugTreeFoot", p, "UnitDisc", UnitDiscProfile, pos, new Vector3(0.1f, 0.02f, 0.1f), "Gold", false, 16));
        NoCol(Cyl("MugTreePole", p, pos.x, pos.y, pos.z, 0.03f, 0.42f, "Gold"));
        string[] col = { "HotPink", "White", "Lilac", "Cloth6" };
        for (int i = 0; i < 4; i++)
        {
            Vector3 d = Dir(i * 90f + 45f);
            Vector3 a = pos + Vector3.up * (0.22f + (i % 2) * 0.1f);
            NoCol(Beam(p, "MugArm", a, a + d * 0.12f + Vector3.up * 0.03f, 0.015f, "Gold"));
            NoCol(Cyl("Mug", p, a.x + d.x * 0.15f, a.y - 0.12f, a.z + d.z * 0.15f, 0.08f, 0.1f, col[i]));
        }
    }

    // =====================================================================
    // LIVING ROOM: more decoration
    // =====================================================================
    static void BuildLivingMore()
    {
        var lr = Group("LivingRoomMore");
        // big rug under the sofas: gold edge, hot pink border, soft pink middle
        NoCol(Box("SofaRugEdge", lr, 3.55f, 0.002f, 7.15f, 7.85f, 0.006f, 10.55f, "Gold"));
        NoCol(Box("SofaRug", lr, 3.6f, 0.003f, 7.2f, 7.8f, 0.008f, 10.5f, "HotPink"));
        NoCol(Box("SofaRugMiddle", lr, 3.85f, 0.004f, 7.45f, 7.55f, 0.009f, 10.25f, "SoftPink"));
        // (v8 round 8: the sofa cushions are now part of LivingSectional)
        // things on the black coffee table (top at 0.45)
        string[] book = { "HotPink", "White", "Lilac" };
        for (int i = 0; i < 3; i++)
            NoCol(RBox("TableBook", lr, 5.38f + i * 0.01f, 0.45f + i * 0.04f, 8.22f + i * 0.01f, 5.72f - i * 0.02f, 0.49f + i * 0.04f, 8.47f - i * 0.01f, 0.01f, book[i], false));
        NoCol(Lathe("CandleTray", lr, "UnitDisc", UnitDiscProfile, new Vector3(4.85f, 0.45f, 8.95f), new Vector3(0.18f, 0.015f, 0.18f), "Gold", false, 20));
        for (int i = 0; i < 3; i++)
        {
            Vector3 c = new Vector3(4.85f, 0.465f, 8.95f) + Dir(i * 120f) * 0.09f;
            NoCol(Cyl("TrayCandle", lr, c.x, c.y, c.z, 0.06f, 0.08f + i * 0.04f, "White"));
            NoCol(Prim(PrimitiveType.Sphere, "Flame", lr, c + Vector3.up * (0.11f + i * 0.04f), new Vector3(0.025f, 0.05f, 0.025f), "Flame"));
        }
        // soft pink curtains: window to the side, French doors to the patio, window at the front
        SoftCurtains(lr, 0.2f, 2.8f, 0.05f, 3.4f, Vector3.right);
        DoorDrapes(lr, 0.2f, 6.5f, 1.55f, 0.05f, 3.4f);
        SoftCurtainsX(lr, 0.2f, 4.5f, 0.05f, 3.4f, Vector3.forward);
        // little gallery of pictures over the long sofa, next to the big one
        FrameArt(lr, new Vector3(2.45f, 2.45f, 11.89f), Vector3.back, 0.6f, 0.8f, 1);
        FrameArt(lr, new Vector3(6.55f, 2.45f, 11.89f), Vector3.back, 0.6f, 0.8f, 2);
        // lamps and flowers
        TableLamp(lr, new Vector3(6.75f, 0.85f, 0.42f));
        TableLamp(lr, new Vector3(3.2f, 0.54f, 3.45f));
        Vase(lr, new Vector3(8.2f, 0.85f, 0.42f));
        FlowerStand(lr, new Vector3(8.35f, 0, 3.95f));
        Lathe("Pouf2", lr, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(5.2f, 0, 7.45f), Vector3.one * 0.8f, "HotPink");
    }

    // full-length drapes on both sides of a wide door in a wall along z (x0 = wall face, facing +x)
    static void DoorDrapes(Transform p, float x0, float zc, float halfW, float yBottom, float yTop)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            for (int k = 0; k < 5; k++)
            {
                float z = zc + side * (halfW + 0.08f + k * 0.085f);
                NoCol(Cyl("DrapeFold", p, x0 + 0.08f + (k % 2) * 0.03f, yBottom, z, 0.1f, yTop - yBottom, k % 2 == 0 ? "SoftPink" : "HotPink"));
            }
            NoCol(Prim(PrimitiveType.Sphere, "Tieback", p, new Vector3(x0 + 0.16f, yBottom + 1.0f, zc + side * (halfW + 0.25f)), new Vector3(0.1f, 0.1f, 0.45f), "Gold"));
        }
        NoCol(Box("DrapeRod", p, x0 + 0.08f, yTop + 0.02f, zc - halfW - 0.6f, x0 + 0.12f, yTop + 0.06f, zc + halfW + 0.6f, "Gold"));
        int n = Mathf.RoundToInt((2f * halfW + 1f) / 0.3f);
        for (int i = 0; i <= n; i++)
            NoCol(Prim(PrimitiveType.Sphere, "Swag", p, new Vector3(x0 + 0.1f, yTop - 0.08f, zc - halfW - 0.5f + i * (2f * halfW + 1f) / n), new Vector3(0.12f, 0.28f, 0.36f), "HotPink"));
    }

    static void TableLamp(Transform p, Vector3 pos)
    {
        NoCol(Lathe("LampBase", p, "TableLampBase", new[] { new Vector2(0, 0), new Vector2(0.08f, 0), new Vector2(0.1f, 0.12f), new Vector2(0.03f, 0.26f), new Vector2(0, 0.27f) }, pos, Vector3.one, "Gold", false, 16));
        NoCol(Cyl("LampStem", p, pos.x, pos.y + 0.26f, pos.z, 0.02f, 0.12f, "Gold"));
        NoCol(Lathe("LampShade", p, "TableShade", new[] { new Vector2(0, 0), new Vector2(0.16f, 0), new Vector2(0.11f, 0.2f), new Vector2(0, 0.2f) }, pos + Vector3.up * 0.35f, Vector3.one, "Bulb", false, 20));
    }

    // =====================================================================
    // BIG BATHROOM: more decoration
    // =====================================================================
    static void BuildBathMore()
    {
        var ba = Group("BigBathroomExtras", upper);
        float y = FloorY;
        // curtains on the two side windows and the window at the back
        foreach (float wz in new[] { 18f, 21.5f }) SoftCurtains(ba, 0.2f, wz, y + 0.05f, y + 3.25f, Vector3.right);
        SoftCurtainsX(ba, 23.8f, 4.5f, y + 0.05f, y + 3.25f, Vector3.back);
        // bubbles and rose petals in the bath
        var rnd = new System.Random(7);
        for (int i = 0; i < 36; i++)
        {
            float a = (float)rnd.NextDouble() * 360f, rr = Mathf.Sqrt((float)rnd.NextDouble()) * 0.9f;
            Vector3 d = Dir(a);
            float s = 0.12f + (float)rnd.NextDouble() * 0.17f;
            NoCol(Prim(PrimitiveType.Sphere, "Bubble", ba, new Vector3(4.5f + d.x * rr * 1.3f, y + 0.72f, 19.6f + d.z * rr * 0.75f), new Vector3(s, s * 0.7f, s), "White"));
        }
        for (int i = 0; i < 14; i++)
        {
            float a = (float)rnd.NextDouble() * 360f, rr = Mathf.Sqrt((float)rnd.NextDouble()) * 0.85f;
            Vector3 d = Dir(a);
            var petal = NoCol(Prim(PrimitiveType.Sphere, "Petal", ba, new Vector3(4.5f + d.x * rr * 1.3f, y + 0.79f, 19.6f + d.z * rr * 0.75f), new Vector3(0.08f, 0.015f, 0.05f), i % 2 == 0 ? "HotPink" : "Flower1"));
            petal.transform.localRotation = Quaternion.Euler(0, a, 0);
        }
        // tray across the bath with a candle and roses
        RBox("BathTray", ba, 3.6f, y + 0.86f, 18.55f, 3.95f, y + 0.89f, 20.65f, 0.01f, "White", false);
        NoCol(Box("BathTrayGold", ba, 3.59f, y + 0.85f, 18.54f, 3.96f, y + 0.87f, 20.66f, "Gold"));
        NoCol(Cyl("TrayCandle", ba, 3.77f, y + 0.89f, 19.2f, 0.09f, 0.14f, "White"));
        NoCol(Prim(PrimitiveType.Sphere, "Flame", ba, new Vector3(3.77f, y + 1.07f, 19.2f), new Vector3(0.03f, 0.06f, 0.03f), "Flame"));
        Vase(ba, new Vector3(3.77f, y + 0.89f, 20.05f));
        // things on the vanity
        Vase(ba, new Vector3(0.55f, y + 0.92f, 23.55f));
        Perfumes(ba, new Vector3(1.97f, y + 0.92f, 23.6f));
        foreach (float sx in new[] { 1.6f, 3.2f }) NoCol(Cyl("SoapPump", ba, sx, y + 0.92f, 23.68f, 0.07f, 0.16f, "Gold"));
        for (int i = 0; i < 3; i++) TowelRoll(ba, new Vector3(3.42f, y + 0.99f + (i == 2 ? 0.12f : 0f), 23.45f + (i == 2 ? 0.06f : i * 0.13f)), false, 0.3f, i == 1 ? "White" : "SoftPink");
        CandleSconce(ba, new Vector3(1.975f, y + 2.1f, 23.82f), Vector3.back);
        // white console under the back window with towels, candles and flowers
        RBox("BathConsole", ba, 3.95f, y, 23.15f, 6.6f, y + 0.8f, 23.6f, 0.03f, "White");
        NoCol(Box("BathConsoleGold", ba, 3.95f, y + 0.76f, 23.13f, 6.6f, y + 0.8f, 23.15f, "Gold"));
        foreach (float cx in new[] { 4.5f, 6.05f }) NoCol(Lathe("Basket", ba, "TowelBasket", new[] { new Vector2(0, 0), new Vector2(0.2f, 0), new Vector2(0.24f, 0.25f), new Vector2(0.22f, 0.25f), new Vector2(0.18f, 0.03f), new Vector2(0, 0.03f) }, new Vector3(cx, y + 0.1f, 23.38f), Vector3.one, "Cream", false, 16));
        foreach (float cx in new[] { 4.5f, 6.05f }) for (int i = 0; i < 2; i++) TowelRoll(ba, new Vector3(cx, y + 0.3f + i * 0.1f, 23.38f), true, 0.3f, i == 0 ? "HotPink" : "White");
        Vase(ba, new Vector3(5.3f, y + 0.8f, 23.38f));
        for (int i = 0; i < 3; i++)
        {
            NoCol(Cyl("ConsoleCandle", ba, 4.4f + i * 0.13f, y + 0.8f, 23.4f, 0.07f, 0.12f + i * 0.06f, "White"));
            NoCol(Prim(PrimitiveType.Sphere, "Flame", ba, new Vector3(4.4f + i * 0.13f, y + 0.96f + i * 0.06f, 23.4f), new Vector3(0.025f, 0.05f, 0.025f), "Flame"));
        }
        Perfumes(ba, new Vector3(6.2f, y + 0.8f, 23.4f));
        // gold shelf with towels next to the door from the bedroom
        Etagere(ba, 1.35f, 2.95f, 15.12f, y);
        // gold shelf with bottles in the shower
        NoCol(Box("ShowerShelf", ba, 7.3f, y + 1.2f, 23.6f, 8.1f, y + 1.23f, 23.8f, "Gold"));
        string[] bt = { "HotPink", "White", "Lilac" };
        for (int i = 0; i < 3; i++) NoCol(Cyl("ShowerBottle", ba, 7.45f + i * 0.25f, y + 1.23f, 23.7f, 0.08f, 0.2f - i * 0.03f, bt[i]));
        // fluffy rugs
        Lathe("BathRug", ba, "UnitDisc", UnitDiscProfile, new Vector3(2.0f, y + 0.004f, 22.35f), new Vector3(0.8f, 0.012f, 0.55f), "HotPink", false, 32);
        Lathe("BathRug", ba, "UnitDisc", UnitDiscProfile, new Vector3(2.9f, y + 0.004f, 16.6f), new Vector3(0.9f, 0.012f, 0.6f), "SoftPink", false, 32);
        Lathe("ShowerRug", ba, "UnitDisc", UnitDiscProfile, new Vector3(8.0f, y + 0.004f, 21.35f), new Vector3(0.5f, 0.012f, 0.33f), "Lilac", false, 32);
        // pictures and flowers
        FrameArt(ba, new Vector3(0.19f, y + 2.0f, 19.75f), Vector3.right, 0.45f, 0.65f, 2);
        FrameArt(ba, new Vector3(8.89f, y + 2.0f, 16.0f), Vector3.left, 0.8f, 0.6f, 3);
        FlowerStand(ba, new Vector3(6.3f, y, 15.6f));
        foreach (float px in new[] { 1.15f, 2.8f }) Pendant(ba, new Vector3(px, LobbyH - 0.1f, 22.6f), 1.2f);
    }

    // rolled towel (a short cylinder lying down, along x or along z)
    static void TowelRoll(Transform p, Vector3 c, bool alongX, float len, string mat)
    {
        var go = NoCol(Prim(PrimitiveType.Cylinder, "TowelRoll", p, c, new Vector3(0.12f, len / 2f, 0.12f), mat));
        go.transform.localRotation = alongX ? Quaternion.Euler(0, 0, 90f) : Quaternion.Euler(90f, 0, 0);
    }

    // three perfume bottles of different colours
    static void Perfumes(Transform p, Vector3 pos)
    {
        string[] col = { "Flower1", "Lilac", "Cloth5" };
        for (int i = 0; i < 3; i++)
        {
            Vector3 c = pos + new Vector3((i - 1) * 0.12f, 0, (i % 2) * 0.06f);
            NoCol(Lathe("Perfume", p, "Perfume", new[] { new Vector2(0, 0), new Vector2(0.05f, 0), new Vector2(0.05f, 0.1f), new Vector2(0.02f, 0.12f), new Vector2(0.02f, 0.16f), new Vector2(0, 0.16f) }, c, Vector3.one * (1f - i * 0.12f), col[i], false, 12));
            NoCol(Prim(PrimitiveType.Sphere, "PerfumeCap", p, c + Vector3.up * 0.17f * (1f - i * 0.12f), Vector3.one * 0.04f, "Gold"));
        }
    }

    // open gold shelf with white boards, rolled towels, a basket and a plant, against a wall along x facing +z
    static void Etagere(Transform p, float x1, float x2, float zWall, float y)
    {
        float d = 0.42f;
        foreach (float x in new[] { x1, x2 }) foreach (float z in new[] { zWall + 0.03f, zWall + d - 0.03f })
                NoCol(Cyl("EtagerePost", p, x, y, z, 0.04f, 1.85f, "Gold"));
        Blocker(p, x1 - 0.03f, y, zWall, x2 + 0.03f, y + 1.85f, zWall + d);
        string[] col = { "SoftPink", "White", "HotPink", "Lilac" };
        for (int s = 0; s < 4; s++)
        {
            float sy = y + 0.25f + s * 0.5f;
            NoCol(Box("EtagereShelf", p, x1, sy, zWall, x2, sy + 0.03f, zWall + d, "White"));
            if (s == 3) { Plant(p, new Vector3((x1 + x2) / 2f, sy + 0.03f, zWall + d / 2f), 0.45f); continue; }
            for (int i = 0; i < 5; i++)
            {
                float tx = x1 + 0.2f + i * (x2 - x1 - 0.4f) / 4f;
                TowelRoll(p, new Vector3(tx, sy + 0.09f, zWall + d / 2f), false, 0.34f, col[(i + s) % col.Length]);
                if (i % 2 == 0) TowelRoll(p, new Vector3(tx + 0.065f, sy + 0.2f, zWall + d / 2f), false, 0.34f, col[(i + s + 2) % col.Length]);
            }
        }
    }

    // =====================================================================
    // CLOSETS: turning clothes carousels, rugs, lights, perfume, a neon heart
    // =====================================================================
    static void BuildClosetMore()
    {
        // ground floor
        var c = Group("ClosetExtras");
        ClothesCarousel(c, new Vector3(29.6f, 0, 16.95f), 0.8f);
        Lathe("ClosetRug", c, "UnitDisc", UnitDiscProfile, new Vector3(29.6f, 0.016f, 19.5f), new Vector3(1.5f, 0.006f, 1.2f), "HotPink", false, 40);
        NoCol(Lathe("ClosetRugEdge", c, "UnitDisc", UnitDiscProfile, new Vector3(29.6f, 0.015f, 19.5f), new Vector3(1.58f, 0.006f, 1.28f), "Gold", false, 40));

        // second floor
        float y = FloorY;
        var cu = Group("ClosetExtrasUpper", upper);
        ClothesCarousel(cu, new Vector3(28.8f, y, 22.15f), 0.8f);
        Lathe("ClosetRug", cu, "UnitDisc", UnitDiscProfile, new Vector3(28.8f, y + 0.012f, 19.5f), new Vector3(2.7f, 0.006f, 1.55f), "HotPink", false, 40);
        NoCol(Lathe("ClosetRugEdge", cu, "UnitDisc", UnitDiscProfile, new Vector3(28.8f, y + 0.011f, 19.5f), new Vector3(2.8f, 0.006f, 1.65f), "Gold", false, 40));
        // perfume, jewellery and sunglasses on the glass island
        Perfumes(cu, new Vector3(27.25f, y + 0.95f, 19.0f));
        Perfumes(cu, new Vector3(30.35f, y + 0.95f, 19.95f));
        string[] gem = { "Flower1", "Cloth6", "Cloth7", "Cloth5", "Lilac" };
        for (int j = 0; j < 2; j++)
            for (int i = 0; i < 12; i++)
            {
                Vector3 nc = new Vector3(28.3f + j * 1.0f, y + 0.955f, 20.05f) + Dir(i * 30f) * 0.12f;
                NoCol(Prim(PrimitiveType.Sphere, "Pearl", cu, nc, Vector3.one * 0.035f, j == 0 ? "White" : gem[i % gem.Length]));
            }
        foreach (float sx in new[] { 29.3f, 29.7f })
        {
            NoCol(Prim(PrimitiveType.Sphere, "SunglassLens", cu, new Vector3(sx, y + 0.965f, 18.95f), new Vector3(0.16f, 0.02f, 0.12f), "HotPink"));
        }
        NoCol(Box("SunglassBridge", cu, 29.38f, y + 0.96f, 18.93f, 29.62f, y + 0.975f, 18.97f, "Gold"));
        foreach (float px in new[] { 27.0f, 30.6f }) Pendant(cu, new Vector3(px, LobbyH - 0.15f, 19.5f), 1.3f);
        NeonHeart(cu, new Vector3(23.12f, y + 3.05f, 20.0f), Vector3.right, 0.6f);
        // hat stand with hats in different colours next to the mirror
        HatStand(cu, new Vector3(23.85f, y, 15.6f));
    }

    // round turning rack full of clothes in every colour, like in the Barbie cartoon (script Spinner turns it)
    static void ClothesCarousel(Transform p, Vector3 pos, float r)
    {
        var root = Local(p, "ClothesCarousel", pos, 0f);
        Blocker(p, pos.x - r - 0.15f, pos.y, pos.z - r - 0.15f, pos.x + r + 0.15f, pos.y + 2.5f, pos.z + r + 0.15f);
        Lathe("CarouselBase", root, "UnitDisc", UnitDiscProfile, Vector3.zero, new Vector3(r + 0.15f, 0.12f, r + 0.15f), "HotPink", false, 40);
        NoCol(Lathe("CarouselBaseRim", root, "UnitDisc", UnitDiscProfile, new Vector3(0, 0.1f, 0), new Vector3(r + 0.18f, 0.03f, r + 0.18f), "Gold", false, 40));
        var spin = Local(root, "Spinning", Vector3.zero, 0f);
        spin.gameObject.AddComponent<Spinner>().degreesPerSecond = 14f;
        NoCol(Cyl("CarouselPole", spin, 0, 0.12f, 0, 0.1f, 2.2f, "Gold"));
        float ry = 1.95f;
        int segs = 24;
        for (int i = 0; i < segs; i++)
            NoCol(Beam(spin, "CarouselRing", Dir(i * 360f / segs) * r + Vector3.up * ry, Dir((i + 1) * 360f / segs) * r + Vector3.up * ry, 0.035f, "Gold"));
        for (int i = 0; i < 4; i++)
            NoCol(Beam(spin, "CarouselSpoke", Vector3.up * ry, Dir(i * 90f) * r + Vector3.up * ry, 0.03f, "Gold"));
        // pink top with a gold rim, little lights and a gold ball
        NoCol(Lathe("CarouselTop", spin, "CarouselTop" + r, new[] { new Vector2(0, 0), new Vector2(r + 0.1f, 0), new Vector2(r + 0.05f, 0.12f), new Vector2(0.3f, 0.3f), new Vector2(0, 0.35f) }, Vector3.up * 2.3f, Vector3.one, "SoftPink", false, 32));
        NoCol(Lathe("CarouselTopRim", spin, "UnitDisc", UnitDiscProfile, Vector3.up * 2.28f, new Vector3(r + 0.13f, 0.04f, r + 0.13f), "Gold", false, 32));
        for (int i = 0; i < 12; i++)
            NoCol(Prim(PrimitiveType.Sphere, "CarouselBulb", spin, Dir(i * 30f) * (r + 0.13f) + Vector3.up * 2.3f, Vector3.one * 0.07f, "Bulb"));
        NoCol(Prim(PrimitiveType.Sphere, "CarouselCrown", spin, Vector3.up * 2.7f, Vector3.one * 0.16f, "Gold"));
        // clothes all the way round
        int n = 22;
        for (int i = 0; i < n; i++)
        {
            Vector3 d = Dir(i * 360f / n);
            var h = Local(spin, "Hanger", d * r + Vector3.up * ry, 0f);
            h.localRotation = Quaternion.LookRotation(d);
            float len = 0.95f + (i % 3) * 0.2f;
            NoCol(RBox("Outfit", h, -0.055f, -len, -0.21f, 0.055f, -0.04f, 0.21f, 0.04f, Rainbow[i % Rainbow.Length], false));
            NoCol(Beam(h, "Hook", Vector3.zero, Vector3.down * 0.05f, 0.012f, "Gold"));
        }
    }

    // gold hat stand with three hats
    static void HatStand(Transform p, Vector3 pos)
    {
        NoCol(Lathe("HatStandFoot", p, "UnitDisc", UnitDiscProfile, pos, new Vector3(0.25f, 0.03f, 0.25f), "Gold", false, 20));
        Cyl("HatStandPole", p, pos.x, pos.y, pos.z, 0.05f, 1.75f, "Gold");
        string[] col = { "HotPink", "Cream", "Lilac" };
        for (int i = 0; i < 3; i++)
        {
            Vector3 d = Dir(i * 120f + 30f);
            Vector3 a = pos + Vector3.up * (1.45f + i * 0.1f);
            NoCol(Beam(p, "HatArm", a, a + d * 0.22f + Vector3.up * 0.05f, 0.025f, "Gold"));
            Vector3 hc = a + d * 0.25f;
            NoCol(Lathe("HatBrim", p, "UnitDisc", UnitDiscProfile, hc, new Vector3(0.2f, 0.015f, 0.2f), col[i], false, 20));
            NoCol(Lathe("HatCrown", p, "HatCrown", new[] { new Vector2(0, 0), new Vector2(0.1f, 0), new Vector2(0.09f, 0.1f), new Vector2(0, 0.11f) }, hc, Vector3.one, col[i], false, 16));
            NoCol(Lathe("HatBand", p, "UnitDisc", UnitDiscProfile, hc + Vector3.up * 0.015f, new Vector3(0.101f, 0.025f, 0.101f), "Gold", false, 16));
        }
    }
}
