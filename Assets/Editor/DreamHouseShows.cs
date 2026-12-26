// Riri's Dream House - version 8, round 9: the places for the LA and New York fashion shows.
//  LA Pool Party : a raised white catwalk on the deck next to the pool, audience on the other side, fairy lights.
//  New York Night: a rooftop terrace on the right wing (instead of its sloped roof), chairs, string lights,
//                  and a city skyline with lit windows around the garden (only switched on for the NY show).
//  Elevator      : a rose-gold door in the lobby that takes Riri up to the rooftop (FashionGame teleports her).
using UnityEditor;
using UnityEngine;

public static partial class DreamHouseBuilder
{
    // ---------------- LA: catwalk by the pool ----------------
    static void BuildLAShow()
    {
        var g = Group("LAShowStage");
        float x1 = 32.4f, x2 = 34.6f, z1 = 25.0f, z2 = 42.6f, h = 0.5f;
        RBox("Catwalk", g, x1, -0.1f, z1, x2, h, z2, 0.05f, "White");
        NoCol(Box("CatwalkTop", g, x1 + 0.12f, h, z1 + 0.12f, x2 - 0.12f, h + 0.01f, z2 - 0.12f, "HotPink"));
        NoCol(Box("CatwalkEdgeL", g, x1, h - 0.06f, z1, x1 + 0.05f, h + 0.02f, z2, "Gold"));
        NoCol(Box("CatwalkEdgeR", g, x2 - 0.05f, h - 0.06f, z1, x2, h + 0.02f, z2, "Gold"));
        for (int i = 0; i < 2; i++)   // two steps up at the start
            RBox("CatwalkStep", g, x1, -0.1f, z1 - 0.35f * (2 - i), x2, 0.17f * (i + 1), z1 - 0.35f * (1 - i), 0.03f, "White");
        // little glowing balls along both edges
        for (float z = z1 + 0.5f; z < z2; z += 1.0f)
            foreach (float x in new[] { x1 + 0.08f, x2 - 0.08f })
                NoCol(Prim(PrimitiveType.Sphere, "EdgeLight", g, new Vector3(x, h + 0.06f, z), Vector3.one * 0.08f, "Bulb"));
        // big heart arch at the end of the catwalk
        NeonHeart(g, new Vector3(33.5f, 2.4f, 24.45f), Vector3.forward, 1.0f);   // behind Riri when she starts
        // audience (only during the LA show): two rows of chairs on the east side, facing the catwalk
        var a = Group("Audience_LA", g);
        AudienceRows(a, new[] { 37.3f, 38.25f }, 26.5f, 41.0f, -90f, 11);   // 2 m of free space between the catwalk and the first row
        // fairy lights over the deck, from pole to pole
        foreach (float z in new[] { 26f, 33.5f, 41f })
        {
            NoCol(Cyl("LightPole", a, 39.6f, 0, z, 0.1f, 3.2f, "White"));
            NoCol(Cyl("LightPole", a, 31.2f, 0, z, 0.1f, 3.2f, "White"));
            for (int i = 0; i <= 14; i++)
            {
                float t = i / 14f; float x = Mathf.Lerp(31.2f, 39.6f, t), y = 3.15f - Mathf.Sin(t * Mathf.PI) * 0.6f;
                NoCol(Prim(PrimitiveType.Sphere, "FairyBulb", a, new Vector3(x, y, z), Vector3.one * 0.09f, "Bulb"));
            }
        }
        a.gameObject.SetActive(true);
    }

    // rows of chairs with seated guests; rotY = which way they look
    static void AudienceRows(Transform p, float[] xs, float zA, float zB, float rotY, int n)
    {
        string[] skins = { "Skin1", "Skin2", "Skin3", "Skin1" }, hairs = { "HairBlonde", "HairBrown", "HairBlack", "HairRed", "HairBrown" };
        string[] clothes = { "HotPink", "Lilac", "Cloth1", "Cloth3", "Cloth5", "White", "Dark", "Cloth7", "SoftPink", "Cloth9", "Gold" };
        int k = 3;
        foreach (float x in xs)
            for (int i = 0; i < n; i++)
            {
                float z = Mathf.Lerp(zA, zB, i / (float)(n - 1));
                Chair(p, new Vector3(x, 0, z), rotY, "White");
                Guest(p, new Vector3(x, 0, z), rotY, skins[k % 4], hairs[(k * 3) % 5], clothes[(k * 7) % 11], k); k++;
            }
    }

    // ---------------- New York: rooftop terrace ----------------
    const float RoofY = LobbyH + 0.1f;   // top of the flat ceiling of the right wing
    static void BuildNYShow()
    {
        var g = Group("NYRooftop");
        float x1 = 28.5f, x2 = 38f, z1 = 0f, z2 = 24f;
        FloorQuad("RooftopFloor", g, x1, z1, x2, z2, RoofY + 0.005f, "PinkMarbleTex", 1.2f);
        Box("RooftopEdge", g, x1 - 0.1f, RoofY - 0.4f, z1 - 0.1f, x2 + 0.1f, RoofY, z2 + 0.1f, "Trim");
        BalustradeX(g, x1, x2, z1 + 0.15f, RoofY); BalustradeX(g, x1, x2, z2 - 0.15f, RoofY);
        BalustradeZ(g, z1, z2, x1 + 0.15f, RoofY); BalustradeZ(g, z1, z2, x2 - 0.15f, RoofY);
        // catwalk down the middle with glowing edges
        NoCol(Box("RoofRunway", g, 32.4f, RoofY, 2.0f, 34.6f, RoofY + 0.02f, 22.5f, "Carpet"));
        for (float z = 2.3f; z < 22.4f; z += 0.9f)
            foreach (float x in new[] { 32.35f, 34.65f })
                NoCol(Prim(PrimitiveType.Sphere, "RunwayBulb", g, new Vector3(x, RoofY + 0.05f, z), Vector3.one * 0.07f, "Bulb"));
        // big glowing sign at the end
        NeonHeart(g, new Vector3(33.5f, RoofY + 2.2f, 0.6f), Vector3.forward, 1.0f);
                var a = Group("Audience_NY", g);
        foreach (var x in new[] { 30.1f, 31.05f })
            for (int i = 0; i < 9; i++) { float z = Mathf.Lerp(4f, 20f, i / 8f); Chair(a, new Vector3(x, RoofY, z), 90f, "White"); Guest(a, new Vector3(x, RoofY, z), 90f, i % 2 == 0 ? "Skin1" : "Skin2", i % 3 == 0 ? "HairBlack" : "HairBrown", i % 2 == 0 ? "Dark" : "HotPink", i + (x > 30.5f ? 9 : 0)); }
        foreach (var x in new[] { 35.95f, 36.9f })
            for (int i = 0; i < 9; i++) { float z = Mathf.Lerp(4f, 20f, i / 8f); Chair(a, new Vector3(x, RoofY, z), -90f, "White"); Guest(a, new Vector3(x, RoofY, z), -90f, i % 2 == 0 ? "Skin3" : "Skin1", i % 3 == 0 ? "HairBlonde" : "HairRed", i % 2 == 0 ? "Lilac" : "White", i + (x > 36.4f ? 27 : 18)); }
        // string lights across the terrace
        foreach (float z in new[] { 3f, 9f, 15f, 21f })
            for (int i = 0; i <= 16; i++)
            {
                float t = i / 16f; float x = Mathf.Lerp(28.7f, 37.8f, t), y = RoofY + 3.3f - Mathf.Sin(t * Mathf.PI) * 0.5f;
                NoCol(Prim(PrimitiveType.Sphere, "StringBulb", a, new Vector3(x, y, z), Vector3.one * 0.1f, "Bulb"));
            }
        foreach (var px in new[] { 28.7f, 37.8f }) foreach (float z in new[] { 3f, 9f, 15f, 21f }) NoCol(Cyl("LightPole", a, px, RoofY, z, 0.08f, 3.3f, "Gold"));
        for (int i = 0; i < 4; i++)
        {
            var lg = new GameObject("RoofLight"); lg.transform.SetParent(a, false); lg.transform.localPosition = new Vector3(33.5f, RoofY + 3f, 3f + i * 6f);
            var l = lg.AddComponent<Light>(); l.type = LightType.Point; l.range = 9f; l.intensity = 2.2f; l.color = new Color(1f, 0.82f, 0.6f);
        }
        // rooftop elevator (to go back down to the lobby): rose-gold box with pink doors facing the terrace
        RBox("RoofElevator", g, 35.9f, RoofY, 0.25f, 37.4f, RoofY + 2.9f, 1.6f, 0.05f, "Gold");
        NoCol(Box("RoofElevatorDoorL", g, 35.98f, RoofY + 0.05f, 1.6f, 36.64f, RoofY + 2.55f, 1.64f, "SoftPink"));
        NoCol(Box("RoofElevatorDoorR", g, 36.66f, RoofY + 0.05f, 1.6f, 37.32f, RoofY + 2.55f, 1.64f, "SoftPink"));
        NoCol(Prim(PrimitiveType.Sphere, "RoofElevatorHeart", g, new Vector3(36.65f, RoofY + 2.72f, 1.66f), new Vector3(0.25f, 0.25f, 0.05f), "Neon"));
        BuildRoofDecor();
        BuildSkyline();
        BuildElevator();
    }

    // ---------------- rooftop decor (v8 round 9): lounge with pergola, bar with a RIRI sign, jacuzzi,
    //                  flower arch over the start of the runway, flower boxes, palms and lanterns.
    //                  Everything stays off the runway and off the places of the show chairs.
    static void BuildRoofDecor()
    {
        var d = Group("RooftopDecor"); d.localPosition = new Vector3(0, RoofY, 0);   // y = 0 here is the rooftop floor
        // lounge (back left): rug, L-sofa, coffee table, armchair, pergola with lights
        NoCol(Box("LoungeRugEdge", d, 28.8f, 0.004f, 20.6f, 32.1f, 0.01f, 23.75f, "Gold"));
        NoCol(Box("LoungeRug", d, 28.9f, 0.006f, 20.7f, 32.0f, 0.014f, 23.65f, "HotPink"));
        Sofa(d, new Vector3(30.6f, 0, 23.25f), 180f, 2.7f, "White", "SoftPink", false, true);
        Sofa(d, new Vector3(29.3f, 0, 21.95f), 90f, 2.0f, "White", "SoftPink", true, false);
        foreach (var pc in new[] { new Vector3(30.0f, 0, 22.85f), new Vector3(31.0f, 0, 22.85f) })
            RBox("Cushion", d, pc.x - 0.2f, 0.6f, pc.z - 0.07f, pc.x + 0.2f, 0.92f, pc.z + 0.07f, 0.06f, pc.x < 30.5f ? "HotPink" : "Lilac", false);
        NoCol(Cyl("CoffeeTableTop", d, 30.7f, 0.4f, 21.8f, 1.0f, 0.05f, "Gold"));
        NoCol(Cyl("CoffeeTableLeg", d, 30.7f, 0f, 21.8f, 0.12f, 0.4f, "Gold"));
        Vase(d, new Vector3(30.7f, 0.45f, 21.8f));
        for (int i = 0; i < 3; i++)
        {
            Vector3 c = new Vector3(30.35f + i * 0.08f, 0.45f, 21.55f);
            NoCol(Cyl("Candle", d, c.x, c.y, c.z, 0.05f, 0.1f + i * 0.04f, "White"));
            NoCol(Prim(PrimitiveType.Sphere, "Flame", d, c + Vector3.up * (0.13f + i * 0.04f), new Vector3(0.025f, 0.05f, 0.025f), "Flame"));
        }
        Armchair(d, new Vector3(31.55f, 0, 21.05f), -135f, "HotPink");
        Pergola(d, 29.0f, 20.9f, 31.95f, 23.55f);
        for (int i = 0; i <= 10; i++)
        {
            float t = i / 10f; float x = Mathf.Lerp(28.9f, 32.05f, t);
            foreach (float z in new[] { 21.2f, 22.3f, 23.3f })
                NoCol(Prim(PrimitiveType.Sphere, "PergolaBulb", d, new Vector3(x, 2.75f - Mathf.Sin(t * Mathf.PI) * 0.25f, z), Vector3.one * 0.08f, "Bulb"));
        }
        foreach (float px in new[] { 29.0f, 31.95f })   // pink flowers climbing the posts
            for (int k = 0; k < 7; k++)
                NoCol(Prim(PrimitiveType.Sphere, "ClimbingRose", d, new Vector3(px + Mathf.Sin(k * 2f) * 0.09f, 0.4f + k * 0.35f, 20.9f + Mathf.Cos(k * 2f) * 0.09f), Vector3.one * 0.18f, k % 2 == 0 ? "Flower1" : "Plant"));
        // bar (front left) with stools, glasses, bottles and a glowing RIRI sign
        RBox("BarCounter", d, 29.0f, 0f, 0.35f, 31.9f, 1.05f, 0.95f, 0.04f, "White");
        NoCol(Box("BarTop", d, 28.95f, 1.05f, 0.3f, 31.95f, 1.1f, 1.02f, "Gold"));
        NoCol(Box("BarFrontStripe", d, 29.0f, 0.45f, 0.955f, 31.9f, 0.55f, 0.965f, "HotPink"));
        for (int i = 0; i < 3; i++)
        {
            float x = 29.55f + i * 0.9f;
            NoCol(Cyl("StoolLeg", d, x, 0f, 1.45f, 0.06f, 0.72f, "Gold"));
            Cyl("StoolSeat", d, x, 0.72f, 1.45f, 0.42f, 0.08f, "HotPink");
            NoCol(Cyl("Glass", d, x, 1.1f, 0.7f, 0.07f, 0.16f, "Glass"));
            NoCol(Cyl("Bottle", d, x + 0.3f, 1.1f, 0.5f, 0.09f, 0.3f, i == 1 ? "HotPink" : "Gold"));
        }
        NoCol(RBox("SignPanel", d, 29.3f, 1.45f, 0.18f, 31.6f, 2.35f, 0.26f, 0.05f, "White", false));
        var sign = new GameObject("RiriNeonSign"); sign.transform.SetParent(d, false);
        sign.transform.localPosition = new Vector3(30.45f, 1.9f, 0.28f); sign.transform.localRotation = Quaternion.Euler(0, 180f, 0);
        var tm = sign.AddComponent<TextMesh>(); tm.text = "RIRI"; tm.fontSize = 100; tm.characterSize = 0.06f;
        tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center; tm.fontStyle = FontStyle.Bold; tm.color = new Color(1f, 0.2f, 0.6f);
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font != null) { tm.font = font; sign.GetComponent<MeshRenderer>().sharedMaterial = font.material; }
        // jacuzzi (back right) with bubbles and two poufs
        Vector3 jc = new Vector3(36.2f, 0, 22.25f);
        Lathe("JacuzziRim", d, "JacuzziRim", new[] { new Vector2(1.0f, 0), new Vector2(1.25f, 0), new Vector2(1.25f, 0.55f), new Vector2(1.0f, 0.55f), new Vector2(1.0f, 0) }, jc, Vector3.one, "White", true, 40);
        NoCol(Lathe("JacuzziRimTop", d, "JacuzziRimTop", new[] { new Vector2(0.98f, 0.55f), new Vector2(1.27f, 0.55f), new Vector2(1.27f, 0.6f), new Vector2(0.98f, 0.6f), new Vector2(0.98f, 0.55f) }, jc, Vector3.one, "HotPink", false, 40));
        NoCol(Lathe("JacuzziWater", d, "UnitDisc", UnitDiscProfile, jc + Vector3.up * 0.45f, new Vector3(1.0f, 0.02f, 1.0f), "Water", false, 40));
        var rb = new System.Random(3);
        for (int i = 0; i < 26; i++)
        {
            float a = (float)rb.NextDouble() * Mathf.PI * 2f, r = (float)rb.NextDouble() * 0.85f;
            NoCol(Prim(PrimitiveType.Sphere, "Bubble", d, jc + new Vector3(Mathf.Cos(a) * r, 0.48f, Mathf.Sin(a) * r), Vector3.one * (0.06f + (float)rb.NextDouble() * 0.06f), "White"));
        }
        foreach (var pz in new[] { 20.4f }) { Lathe("Pouf", d, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(35.4f, 0, pz), Vector3.one * 0.8f, "HotPink"); }
        Lathe("Pouf", d, "Pouf", new[] { new Vector2(0, 0), new Vector2(0.33f, 0), new Vector2(0.37f, 0.2f), new Vector2(0.33f, 0.42f), new Vector2(0, 0.45f) }, new Vector3(37.2f, 0, 20.5f), Vector3.one * 0.8f, "Lilac");
        // flower arch over the start of the runway (Riri walks through it)
        RoseArch(d, new Vector3(33.5f, 0, 2.05f), false);
        // flower boxes along the railings, palms in gold pots, gold lanterns
        FlowerBed(d, 28.72f, 29.15f, 3.6f, 20.4f);
        FlowerBed(d, 37.35f, 37.78f, 2.2f, 20.0f);
        foreach (var pp in new[] { new Vector3(32.05f, 0, 23.45f), new Vector3(34.95f, 0, 23.45f) })
        {
            Cyl("PalmPot", d, pp.x, 0f, pp.z, 0.7f, 0.6f, "Gold");
            var sc = Local(d, "RoofPalm", pp + Vector3.up * 0.55f, 0f); sc.localScale = Vector3.one * 0.45f;   // small palm in a pot
            Palm(sc, "Palm", Vector3.zero, 6f);
        }
        foreach (float z in new[] { 4.5f, 9f, 13.5f, 18f })
            foreach (float x in new[] { 29.42f, 37.1f })
            {
                NoCol(Cyl("LanternBody", d, x, 0f, z, 0.26f, 0.42f, "Gold"));
                NoCol(Prim(PrimitiveType.Sphere, "LanternGlow", d, new Vector3(x, 0.26f, z), Vector3.one * 0.16f, "Bulb"));
                NoCol(Cyl("LanternTop", d, x, 0.42f, z, 0.3f, 0.05f, "Gold"));
            }
        var ex = Group("RooftopDecorExplore", d);
        RoundTable(ex, new Vector3(30.7f, 0, 6.3f), "HotPink", true);
        Lounger(ex, new Vector3(30.2f, 0, 11.2f), "White"); Lounger(ex, new Vector3(31.35f, 0, 11.2f), "HotPink");
        BlossomTree(ex, new Vector3(30.6f, 0, 16.6f), 2.8f, "Flower1");
        Lounger(ex, new Vector3(35.8f, 0, 7.6f), "Lilac"); Lounger(ex, new Vector3(36.95f, 0, 7.6f), "White");
        RoundTable(ex, new Vector3(36.3f, 0, 13.0f), "Lilac", true);
        BlossomTree(ex, new Vector3(36.3f, 0, 18.2f), 2.8f, "SoftPink");
        foreach (var lp in new[] { new Vector3(30.5f, 2.3f, 22.2f), new Vector3(36.2f, 2.0f, 22.2f), new Vector3(30.4f, 2.2f, 1.6f) })
        {
            var lg = new GameObject("RoofDecorLight"); lg.transform.SetParent(d, false); lg.transform.localPosition = lp;
            var l = lg.AddComponent<Light>(); l.type = LightType.Point; l.range = 5f; l.intensity = 1.6f; l.color = new Color(1f, 0.75f, 0.6f);
        }
    }

    // city around the garden: tall towers with lit windows and stars (only active during the NY show)
    static void BuildSkyline()
    {
        var s = Group("NYSkyline");
        // a texture of lit windows, made in code
        var tex = new Texture2D(64, 128, TextureFormat.RGBA32, false);
        var rnd = new System.Random(11);
        for (int y = 0; y < 128; y++) for (int x = 0; x < 64; x++)
            {
                bool win = (x % 8 > 1 && x % 8 < 6) && (y % 8 > 2 && y % 8 < 7);
                bool lit = win && rnd.NextDouble() < 0.55;
                tex.SetPixel(x, y, lit ? new Color(1f, 0.85f, 0.5f) : win ? new Color(0.12f, 0.14f, 0.25f) : new Color(0.06f, 0.07f, 0.13f));
            }
        tex.filterMode = FilterMode.Point; tex.Apply();
        AssetDatabase.CreateAsset(tex, GenFolder + "/CityWindows.asset");
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.SetTexture("_BaseMap", tex); m.SetColor("_BaseColor", Color.white);
        m.EnableKeyword("_EMISSION"); m.SetTexture("_EmissionMap", tex); m.SetColor("_EmissionColor", Color.white * 1.3f);
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        AssetDatabase.CreateAsset(m, GenFolder + "/CityWindows.mat");
        var r = new System.Random(5);
        Vector3 c = new Vector3(22f, 0, 6f);
        for (int i = 0; i < 70; i++)
        {
            float ang = i / 70f * Mathf.PI * 2f + (float)r.NextDouble() * 0.05f;
            float dist = 85f + (float)r.NextDouble() * 40f;
            float w = 8f + (float)r.NextDouble() * 10f, hh = 25f + (float)r.NextDouble() * 70f;
            var b = GameObject.CreatePrimitive(PrimitiveType.Cube); b.name = "Tower"; Object.DestroyImmediate(b.GetComponent<Collider>());
            b.transform.SetParent(s, false);
            b.transform.position = c + new Vector3(Mathf.Cos(ang) * dist, hh / 2f - 1f, Mathf.Sin(ang) * dist);
            b.transform.localScale = new Vector3(w, hh, w);
            b.transform.rotation = Quaternion.LookRotation(new Vector3(-Mathf.Cos(ang), 0, -Mathf.Sin(ang)));
            var mr = b.GetComponent<MeshRenderer>(); mr.sharedMaterial = m;
            var mf = b.GetComponent<MeshFilter>(); var mesh = Object.Instantiate(mf.sharedMesh);   // tile the windows by the size of the tower
            var uv = mesh.uv; for (int k = 0; k < uv.Length; k++) uv[k] = new Vector2(uv[k].x * w / 6f, uv[k].y * hh / 12f); mesh.uv = uv;
            AssetDatabase.CreateAsset(mesh, GenFolder + "/Tower" + i + ".asset"); mf.sharedMesh = mesh;
        }
        for (int i = 0; i < 260; i++)   // stars
        {
            float az = (float)r.NextDouble() * Mathf.PI * 2f, el = 0.25f + (float)r.NextDouble() * 1.2f;
            var st = NoCol(Prim(PrimitiveType.Sphere, "Star", s, c + new Vector3(Mathf.Cos(az) * Mathf.Cos(el), Mathf.Sin(el), Mathf.Sin(az) * Mathf.Cos(el)) * 230f, Vector3.one * (0.5f + (float)r.NextDouble() * 0.6f), "Bulb"));
        }
        s.gameObject.SetActive(false);
    }

    // rose-gold elevator door in the lobby (on the wall next to the library door): it takes you to the rooftop
    static void BuildElevator()
    {
        var e = Group("RooftopElevator");
        float x = 22.88f, zc = 13.3f;
        NoCol(RBox("ElevatorFrame", e, x - 0.06f, 0, zc - 0.85f, x + 0.02f, 2.7f, zc + 0.85f, 0.03f, "Gold", false));
        NoCol(Box("ElevatorDoorL", e, x - 0.09f, 0.05f, zc - 0.7f, x - 0.05f, 2.55f, zc - 0.01f, "SoftPink"));
        NoCol(Box("ElevatorDoorR", e, x - 0.09f, 0.05f, zc + 0.01f, x - 0.05f, 2.55f, zc + 0.7f, "SoftPink"));
        NoCol(Prim(PrimitiveType.Sphere, "ElevatorHeart", e, new Vector3(x - 0.1f, 2.85f, zc), new Vector3(0.05f, 0.25f, 0.25f), "Neon"));
        // v8 round 10: the elevator also stops on the first floor (balcony at the back of the lobby)
        float y = FloorY;
        NoCol(RBox("ElevatorFrame1", e, x - 0.06f, y, zc - 0.85f, x + 0.02f, y + 2.6f, zc + 0.85f, 0.03f, "Gold", false));
        NoCol(Box("ElevatorDoorL1", e, x - 0.09f, y + 0.05f, zc - 0.7f, x - 0.05f, y + 2.45f, zc - 0.01f, "SoftPink"));
        NoCol(Box("ElevatorDoorR1", e, x - 0.09f, y + 0.05f, zc + 0.01f, x - 0.05f, y + 2.45f, zc + 0.7f, "SoftPink"));
        NoCol(Prim(PrimitiveType.Sphere, "ElevatorHeart1", e, new Vector3(x - 0.1f, y + 2.75f, zc), new Vector3(0.05f, 0.22f, 0.22f), "Neon"));
        // v8 round 10: one more elevator door in the closet upstairs (east wall, between the window and the wardrobes)
        float cx = 37.82f, cz = 17.0f;
        NoCol(RBox("ClosetElevatorFrame", e, cx - 0.06f, y, cz - 0.85f, cx + 0.02f, y + 2.6f, cz + 0.85f, 0.03f, "Gold", false));
        NoCol(Box("ClosetElevatorDoorL", e, cx - 0.09f, y + 0.05f, cz - 0.7f, cx - 0.05f, y + 2.45f, cz - 0.01f, "SoftPink"));
        NoCol(Box("ClosetElevatorDoorR", e, cx - 0.09f, y + 0.05f, cz + 0.01f, cx - 0.05f, y + 2.45f, cz + 0.7f, "SoftPink"));
        NoCol(Prim(PrimitiveType.Sphere, "ClosetElevatorHeart", e, new Vector3(cx - 0.1f, y + 2.75f, cz), new Vector3(0.05f, 0.22f, 0.22f), "Neon"));
        // the same closet elevator downstairs (the closet on the ground floor): it only goes between the two closets
        NoCol(RBox("ClosetElevatorFrame0", e, cx - 0.06f, 0, cz - 0.85f, cx + 0.02f, 2.6f, cz + 0.85f, 0.03f, "Gold", false));
        NoCol(Box("ClosetElevatorDoorL0", e, cx - 0.09f, 0.05f, cz - 0.7f, cx - 0.05f, 2.45f, cz - 0.01f, "SoftPink"));
        NoCol(Box("ClosetElevatorDoorR0", e, cx - 0.09f, 0.05f, cz + 0.01f, cx - 0.05f, 2.45f, cz + 0.7f, "SoftPink"));
        NoCol(Prim(PrimitiveType.Sphere, "ClosetElevatorHeart0", e, new Vector3(cx - 0.1f, 2.75f, cz), new Vector3(0.05f, 0.22f, 0.22f), "Neon"));
    }
}
