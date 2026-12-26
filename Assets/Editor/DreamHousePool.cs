// Riri's Dream House - version 8, round 4
// File 7: the pool exactly in the shape of the Sims picture, now a REAL pool with depth
//   - the terrace and the grass have a hole where the pool is; walls and floor with blue tiles, 1.3 m deep
//   - see-through water with moving light patterns (texture PoolCaustics + script WaterFlow)
//   - two pools like in the picture (a big one and a second one on the right with a wooden bridge), steps, handrails
//   - a paved path from the side of the house to the pool, with pink blossom trees and lamps
//   - the loggia in front of the living room: white columns instead of the pink arches, sofas, swing chair
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using System.Collections.Generic;

public static partial class DreamHouseBuilder
{
    // the pool EXACTLY like the Sims picture: a girl's head seen from the side with the face looking to the left,
    // a PONYTAIL joined at the top (under the wooden bridge) and the neck and shoulders at the bottom.
    // Traced on a 10-pixel grid over the picture: x = 31.1 - 0.02 * px, z = 27.32 + 0.015 * py
    // (turned 180 degrees, because in the picture the house is at the top).
    static readonly Vector2[] PoolOutline = {
        new Vector2(29.9f, 31.07f), new Vector2(27.1f, 29.42f), new Vector2(22.1f, 29.42f), new Vector2(19.9f, 28.82f), new Vector2(18.3f, 28.445f),
        new Vector2(14.1f, 28.445f), new Vector2(12.9f, 29.195f), new Vector2(12.9f, 32.27f), new Vector2(13.9f, 33.02f), new Vector2(12.5f, 36.17f),
        new Vector2(13.5f, 36.62f), new Vector2(14.7f, 36.02f), new Vector2(17.7f, 34.07f), new Vector2(17.8f, 30.47f), new Vector2(18.9f, 31.07f),
        new Vector2(19.1f, 32.27f), new Vector2(19.3f, 36.32f), new Vector2(19.9f, 36.62f), new Vector2(21.7f, 37.82f), new Vector2(21.9f, 39.17f),
        new Vector2(17.7f, 42.02f), new Vector2(18.1f, 42.92f), new Vector2(28.1f, 42.92f), new Vector2(28.7f, 42.17f), new Vector2(24.7f, 39.32f),
        new Vector2(24.5f, 37.97f), new Vector2(27.4f, 37.97f), new Vector2(28.7f, 37.07f), new Vector2(28.7f, 35.12f), new Vector2(29.7f, 34.745f),
        new Vector2(28.7f, 34.37f), new Vector2(28.7f, 31.97f), new Vector2(29.9f, 31.67f) };
    // rectangle where the ground has a hole (the pool is inside it)
    const float HoleX1 = 12.0f, HoleX2 = 30.8f, HoleZ1 = 28.0f, HoleZ2 = 43.6f;
    const float PoolDepth = 1.3f, WaterY = -0.2f, DeckY = -0.095f;

    // materials for the pool: tiles and water (textures made in Python, saved in Assets/Textures)
    static void PoolMaterials()
    {
        var tile = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/PoolTile.png");
        var cau = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/PoolCaustics.png");
        if (tile != null) TexMatAsset("PoolTileTex", tile, Color.white, 0.85f); else Mat("PoolTileTex", new Color(0.40f, 0.78f, 0.88f), 0f, 0.85f);
        if (cau != null) TexMatAsset("PoolWater", cau, new Color(1f, 1f, 1f, 0.62f), 0.96f); else Mat("PoolWater", new Color(0.35f, 0.75f, 0.95f, 0.62f), 0f, 0.96f);
        var m = mats["PoolWater"];
        Color c = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.color; c.a = 0.62f;
        m.SetColor("_BaseColor", c); m.color = c;
        m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f);
        m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        m.SetOverrideTag("RenderType", "Transparent");
        m.SetTextureScale("_BaseMap", new Vector2(0.25f, 0.25f));
        EditorUtility.SetDirty(m);
    }

    // is the point q inside the polygon P? (count how many edges a ray to the right crosses)
    static bool InPoly(Vector2[] P, Vector2 q)
    {
        bool inside = false;
        for (int i = 0, j = P.Length - 1; i < P.Length; j = i++)
            if ((P[i].y > q.y) != (P[j].y > q.y) && q.x < (P[j].x - P[i].x) * (q.y - P[i].y) / (P[j].y - P[i].y) + P[i].x)
                inside = !inside;
        return inside;
    }
    static bool IsDeck(Vector2 q) { return !InPoly(PoolOutline, q); }

    static void BuildPool(Transform g)
    {
        var pg = Group("Pool", g);
        // ---- terrace: normal quads outside the hole, small cells inside it (skipping the water)
        FloorQuad("Terrace", g, -1f, 24.2f, 40f, HoleZ1, DeckY, "TerracottaTex", 2.5f);
        FloorQuad("Terrace", g, -1f, HoleZ2, 40f, 46f, DeckY, "TerracottaTex", 2.5f);
        FloorQuad("Terrace", g, -1f, HoleZ1, HoleX1, HoleZ2, DeckY, "TerracottaTex", 2.5f);
        FloorQuad("Terrace", g, HoleX2, HoleZ1, 40f, HoleZ2, DeckY, "TerracottaTex", 2.5f);
        float cs = 0.2f;
        int nx = Mathf.RoundToInt((HoleX2 - HoleX1) / cs), nz = Mathf.RoundToInt((HoleZ2 - HoleZ1) / cs);
        var mb = new MB();
        for (int j = 0; j < nz; j++)
        {
            float z1 = HoleZ1 + j * cs, z2 = z1 + cs;
            int start = -1;
            for (int i = 0; i <= nx; i++)
            {
                bool keep = i < nx && IsDeck(new Vector2(HoleX1 + (i + 0.5f) * cs, (z1 + z2) / 2f));
                if (keep && start < 0) start = i;
                if (!keep && start >= 0)
                {
                    float x1 = HoleX1 + start * cs, x2 = HoleX1 + i * cs;
                    mb.Quad(new Vector3(x1, DeckY, z1), new Vector3(x2, DeckY, z1), new Vector3(x2, DeckY, z2), new Vector3(x1, DeckY, z2), Vector3.up);
                    start = -1;
                }
            }
        }
        for (int i = 0; i < mb.uv.Count; i++) mb.uv[i] = mb.uv[i] / 2.5f;
        string key = NextKey("TerraceAroundPool");
        MeshObj("TerraceAroundPool", g, SaveMesh(mb.ToMesh(key), key), "TerracottaTex", 2, Vector3.zero, Vector3.one, Quaternion.identity);

        // ---- the basin: tiled walls and floor, white edge (coping) all around and around the island
        BasinWalls(pg, "PoolWalls", PoolOutline, true);
        foreach (var P in new[] { PoolOutline })
        {
            var floor = FlatShape(pg, "PoolFloor", new List<Vector2>(P), -PoolDepth, "PoolTileTex");
            floor.AddComponent<MeshCollider>().sharedMesh = floor.GetComponent<MeshFilter>().sharedMesh;
            // ---- see-through water with moving light patterns
            var water = FlatShape(pg, "PoolWater", new List<Vector2>(P), WaterY, "PoolWater");
            water.AddComponent<WaterFlow>();
        }
        // ---- steps into the pool at the bottom of the shoulders, with gold handrails
        float sz = 42.92f, sx1 = 22.2f, sx2 = 24.0f, smid = 23.1f;
        for (int k = 0; k < 4; k++)
        {
            float top = 0.04f - 0.27f * (k + 1);
            NoCol(Box("PoolStep", pg, sx1, -PoolDepth, sz - 0.7f * (k + 1), sx2, top, sz, "Trim"));
        }
        // invisible ramp along the front edges of the steps, so the player walks in and out smoothly
        Vector3 rampLow = new Vector3(smid, -PoolDepth, sz - 0.7f - 1.07f / 0.386f), rampHigh = new Vector3(smid, 0.04f, sz);
        var ramp = new GameObject("PoolStepsRamp");
        ramp.transform.SetParent(pg, false);
        ramp.transform.localRotation = Quaternion.LookRotation(rampHigh - rampLow);
        ramp.transform.localPosition = (rampLow + rampHigh) / 2f + ramp.transform.localRotation * Vector3.down * 0.05f;
        ramp.AddComponent<BoxCollider>().size = new Vector3(1.8f, 0.1f, Vector3.Distance(rampLow, rampHigh) + 0.3f);
        foreach (float hx in new[] { sx1 - 0.15f, sx2 + 0.15f })
        {
            NoCol(Beam(pg, "PoolRail", new Vector3(hx, 0.04f, sz + 0.52f), new Vector3(hx, 0.95f, sz + 0.52f), 0.05f, "Gold"));
            NoCol(Beam(pg, "PoolRail", new Vector3(hx, 0.95f, sz + 0.52f), new Vector3(hx, 0.95f, sz - 0.18f), 0.05f, "Gold"));
            NoCol(Beam(pg, "PoolRail", new Vector3(hx, 0.95f, sz - 0.18f), new Vector3(hx, -0.75f, sz - 2.5f), 0.05f, "Gold"));
        }
        // ---- floats on the water and lights under the water
        var ring = new List<Vector2>();
        for (int i = 0; i <= 16; i++) { float t = -90f + i * 22.5f; ring.Add(new Vector2(0.45f + 0.17f * Mathf.Cos(t * Mathf.Deg2Rad), 0.17f * Mathf.Sin(t * Mathf.Deg2Rad))); }
        NoCol(Lathe("PoolFloat", pg, "PoolFloat", ring.ToArray(), new Vector3(24.5f, WaterY - 0.05f, 33.0f), Vector3.one, "HotPink", false, 24));
        NoCol(Lathe("PoolFloat", pg, "PoolFloat", ring.ToArray(), new Vector3(15.8f, WaterY - 0.05f, 31.5f), Vector3.one * 0.8f, "Lilac", false, 24));
        NoCol(Lathe("PoolFloat", pg, "PoolFloat", ring.ToArray(), new Vector3(22.0f, WaterY - 0.05f, 41.4f), Vector3.one, "Cloth5", false, 24));
        foreach (var lp in new[] { new Vector3(24.1f, -0.9f, 33.3f), new Vector3(23.1f, -0.9f, 39f), new Vector3(15.5f, -0.9f, 31.1f) })
        {
            var light = new GameObject("PoolLight");
            light.transform.SetParent(pg, false); light.transform.localPosition = lp;
            var l = light.AddComponent<Light>(); l.type = LightType.Point; l.range = 7f; l.intensity = 2.5f; l.color = new Color(0.55f, 0.88f, 1f);
        }
        // ---- like in the picture: the wooden bridge where the ponytail joins the head,
        //      loungers in front of the face (the bridge goes across the neck) and a table with an umbrella
        // v8 round 8: the bridge goes across the ponytail (not over the head or the neck),
        //   from the deck on the outside to the deck strip between the ponytail and the head
        PoolBridge(pg, 12.5f, 18.7f, 33.0f, 1.2f);
        Lounger(pg, new Vector3(13.0f, DeckY, 25.6f), "HotPink");   // v8 round 9: moved, the LA catwalk is on the east deck
        Lounger(pg, new Vector3(14.2f, DeckY, 25.6f), "White");
        RoundTable(Group("HideInLAShow", pg), new Vector3(29.0f, 0, 40.6f), "HotPink", true);   // hidden during the LA show
    }

    // tiled walls of the basin, along the outline P. waterInside = true for the pool, false for the island.
    static void BasinWalls(Transform p, string name, Vector2[] P, bool waterInside)
    {
        var mb = new MB();
        float area = 0; for (int i = 0; i < P.Length; i++) { var a = P[i]; var b = P[(i + 1) % P.Length]; area += a.x * b.y - b.x * a.y; }
        float cum = 0;
        for (int i = 0; i < P.Length; i++)
        {
            Vector2 a = P[i], b = P[(i + 1) % P.Length];
            Vector2 d = (b - a).normalized;
            float len = Vector2.Distance(a, b);
            Vector2 nAway = ((area > 0) == waterInside) ? new Vector2(d.y, -d.x) : new Vector2(-d.y, d.x);   // points away from the water
            Vector3 faceN = new Vector3(-nAway.x, 0, -nAway.y);                                            // the wall looks at the water
            int s = mb.v.Count;
            mb.Quad(new Vector3(a.x, DeckY, a.y), new Vector3(b.x, DeckY, b.y), new Vector3(b.x, -PoolDepth, b.y), new Vector3(a.x, -PoolDepth, a.y), faceN);
            for (int k = s; k < mb.v.Count; k++)
            {
                Vector3 q = mb.v[k];
                mb.uv[k] = new Vector2(cum + Vector2.Dot(new Vector2(q.x, q.z) - a, d), q.y);
            }
            cum += len;
            // white coping stone on top of the wall
            Vector2 m = (a + b) / 2f + nAway * 0.2f;
            MeshObj("PoolEdge", p, RoundedBoxMesh(new Vector3(0.4f, 0.14f, len + 0.4f), 0.04f), "Trim", 0, new Vector3(m.x, -0.03f, m.y), Vector3.one, Quaternion.LookRotation(new Vector3(d.x, 0, d.y)));
        }
        string key = NextKey(name);
        MeshObj(name, p, SaveMesh(mb.ToMesh(key), key), "PoolTileTex", 2, Vector3.zero, Vector3.one, Quaternion.identity);
    }

    // arched wooden bridge along x, from x1 to x2 at z, width w (you can walk over it)
    static void PoolBridge(Transform p, float x1, float x2, float z, float w)
    {
        var br = Group("Bridge", p);
        int N = 12;
        System.Func<float, Vector3> BP = t => new Vector3(Mathf.Lerp(x1, x2, t), DeckY + 0.55f * Mathf.Sin(Mathf.PI * t), z);
        for (int i = 0; i < N; i++)
        {
            Vector3 p0 = BP((float)i / N), p1 = BP((float)(i + 1) / N);
            MeshObj("Plank", br, RoundedBoxMesh(new Vector3(w, 0.1f, Vector3.Distance(p0, p1) + 0.03f), 0.02f), "Wood", 1, (p0 + p1) / 2f, Vector3.one, Quaternion.LookRotation(p1 - p0));
        }
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 last = Vector3.zero;
            for (int i = 0; i <= N; i += 2)
            {
                Vector3 b0 = BP((float)i / N) + new Vector3(0, 0.05f, side * (w / 2f - 0.06f));
                NoCol(Beam(br, "BridgePost", b0, b0 + Vector3.up * 0.9f, 0.08f, "White"));
                if (i > 0) Beam(br, "BridgeRail", last, b0 + Vector3.up * 0.9f, 0.08f, "HotPink");
                last = b0 + Vector3.up * 0.9f;
            }
        }
    }

    // =====================================================================
    // PATH TO THE POOL with pink blossom trees and lamps
    // =====================================================================
    static void BuildPoolPath()
    {
        var g = Group("PathToPool");
        FloorQuad("PoolPath", g, -6f, 24.2f, -3f, 36.6f, -0.092f, "PavingTex", 1f);
        FloorQuad("PoolPath", g, -3f, 35.0f, 13.0f, 36.6f, -0.092f, "PavingTex", 1f);
        NoCol(Box("PathEdge", g, -6.1f, -0.1f, 24.2f, -6f, -0.03f, 36.7f, "Trim"));
        NoCol(Box("PathEdge", g, -3f, -0.1f, 24.2f, -2.9f, -0.03f, 35.0f, "Trim"));
        NoCol(Box("PathEdge", g, -6.1f, -0.1f, 36.6f, 13.0f, -0.03f, 36.7f, "Trim"));
        NoCol(Box("PathEdge", g, -2.9f, -0.1f, 34.9f, 13.0f, -0.03f, 35.0f, "Trim"));
        foreach (float z in new[] { 26.2f, 29.6f, 33.0f }) { BlossomTree(g, new Vector3(-7.4f, 0, z), 4.2f, "Flower1"); }
        foreach (float z in new[] { 26.2f, 29.6f }) { BlossomTree(g, new Vector3(-1.6f, 0, z), 3.8f, "SoftPink"); }
        BlossomTree(g, new Vector3(1.5f, 0, 38.0f), 4.0f, "SoftPink");
        BlossomTree(g, new Vector3(9.8f, 0, 38.0f), 4.0f, "Flower1");
        BlossomTree(g, new Vector3(0.6f, 0, 33.8f), 3.8f, "Flower1");
        BlossomTree(g, new Vector3(10.6f, 0, 33.6f), 3.8f, "SoftPink");
        foreach (var lp in new[] { new Vector3(-2.4f, 0, 31.5f), new Vector3(-6.6f, 0, 36.0f), new Vector3(4.6f, 0, 37.2f), new Vector3(12.4f, 0, 37.3f) })
            LampPost(g, lp);
    }

    // round tree with pink blossoms
    static void BlossomTree(Transform p, Vector3 pos, float h, string bloom)
    {
        var t = Group("BlossomTree", p);
        Lathe("TreeTrunk", t, "TreeTrunk", new[] { new Vector2(0, 0), new Vector2(0.17f, 0), new Vector2(0.12f, 0.35f), new Vector2(0.09f, 1f), new Vector2(0, 1f) }, pos, new Vector3(1f, h * 0.6f, 1f), "Trunk", false, 12);
        Blocker(t, pos.x - 0.2f, pos.y, pos.z - 0.2f, pos.x + 0.2f, pos.y + 2f, pos.z + 0.2f);
        Vector3 c = pos + Vector3.up * h * 0.68f;
        for (int i = 0; i < 6; i++)
        {
            Vector3 o = Quaternion.Euler(0, i * 60f, 0) * new Vector3(0.62f, (i % 2) * 0.28f, 0);
            NoCol(Prim(PrimitiveType.Sphere, "Blossom", t, c + o, Vector3.one * (1.15f + (i % 3) * 0.12f), i % 3 == 0 ? "Flower2" : bloom));
        }
        NoCol(Prim(PrimitiveType.Sphere, "Blossom", t, c + Vector3.up * 0.55f, Vector3.one * 1.3f, bloom));
        NoCol(Prim(PrimitiveType.Sphere, "Leaves", t, c + Vector3.down * 0.2f, new Vector3(1.4f, 0.7f, 1.4f), "Plant2"));
        for (int i = 0; i < 7; i++)
        {
            Vector3 d = Dir(i * 51f + 10f) * (0.5f + (i % 3) * 0.35f);
            NoCol(Prim(PrimitiveType.Sphere, "Petal", t, pos + d + Vector3.up * -0.08f, new Vector3(0.09f, 0.015f, 0.06f), bloom));
        }
    }

    // =====================================================================
    // LOGGIA in front of the living room: white columns, drapes, sofa corner, swing chair
    // =====================================================================
    static void BuildLoggia(Transform g, float o)
    {
        var lg = Group("Loggia", g);
        float lz = -2.8f;
        Box("LoggiaFloor", lg, -0.225f, -0.1f, lz - 0.225f, 9.225f, 0.08f, -o, "Trim");
        FloorQuad("LoggiaMarble", lg, -0.1f, lz - 0.1f, 8.9f, -o, 0.082f, "MarbleTex", 1f);
        // roof of the loggia = balcony of the bedroom
        Box("LoggiaRoof", lg, -0.3f, 4.0f, lz - 0.3f, 8.82f, 4.35f, -o, "Trim");
        NoCol(Box("LoggiaCornice", lg, -0.4f, 4.0f, lz - 0.4f, 8.82f, 4.12f, -o, "Trim"));
        FloorQuad("LoggiaBalconyMarble", lg, -0.25f, lz - 0.25f, 8.8f, -o, 4.352f, "MarbleTex", 1f);
        BalustradeX(lg, -0.2f, 8.7f, lz - 0.2f, 4.35f);
        // (no railing on the left side any more: from here you walk over to the terrace on top of the arcade)
        Lathe("BalconyTable", lg, "UnitDisc", UnitDiscProfile, new Vector3(6.8f, 4.35f + 0.72f, -1.8f), new Vector3(0.45f, 0.04f, 0.45f), "White");
        NoCol(Cyl("BalconyTableLeg", lg, 6.8f, 4.35f, -1.8f, 0.08f, 0.72f, "Gold"));
        Chair(lg, new Vector3(6.8f, 4.35f, -2.55f), 0f, "HotPink");
        Lounger(lg, new Vector3(2.6f, 4.35f, -1.0f), "HotPink");
        Plant(lg, new Vector3(8.3f, 4.35f, -0.6f), 0.9f);
        // white beam carried by white columns (like the columns of the portico), gold line under it
        Box("LoggiaBeam", lg, -0.3f, 3.6f, lz - 0.3f, 8.82f, 4.0f, lz + 0.25f, "Trim");
        NoCol(Box("LoggiaBeamGold", lg, -0.31f, 3.58f, lz - 0.31f, 8.82f, 3.62f, lz + 0.26f, "Gold"));
        Box("LoggiaBeamSide", lg, -0.3f, 3.6f, lz - 0.3f, 0.25f, 4.0f, -o, "Trim");
        float[] cols = { 0.05f, 1.75f, 3.45f, 5.15f, 6.85f, 8.55f };
        foreach (float x in cols) Column(lg, new Vector3(x, 0.08f, lz), 3.52f, 0.17f);
        Column(lg, new Vector3(0.05f, 0.08f, -1.45f), 3.52f, 0.17f);
        // soft pink drapes tied to every column, small swags under the beam
        foreach (float x in cols)
            foreach (float side in new[] { -1f, 1f })
            {
                if ((x < 0.1f && side < 0) || (x > 8.5f && side > 0)) continue;
                for (int k = 0; k < 2; k++)
                    NoCol(Cyl("Drape", lg, x + side * (0.32f + k * 0.08f), 0.1f, lz + 0.09f, 0.1f, 3.2f, k == 0 ? "SoftPink" : "Flower2"));
                NoCol(Prim(PrimitiveType.Sphere, "Tieback", lg, new Vector3(x + side * 0.36f, 1.3f, lz + 0.09f), new Vector3(0.28f, 0.1f, 0.12f), "Gold"));
            }
        // white round arches between the columns (like the arcade of the Barbie house)
        for (int i = 0; i + 1 < cols.Length; i++)
        {
            float r = (cols[i + 1] - cols[i] - 0.34f) / 2f;
            ArchWithSpandrel(lg, new Vector3(cols[i] + 0.17f, 3.6f - r, lz), new Vector3(cols[i + 1] - 0.17f, 3.6f - r, lz), 3.6f, 0.22f);
        }
        {
            float r = (-1.45f - lz - 0.34f) / 2f;
            ArchWithSpandrel(lg, new Vector3(0.05f, 3.6f - r, lz + 0.17f), new Vector3(0.05f, 3.6f - r, -1.45f - 0.17f), 3.6f, 0.22f);
        }
        // lanterns
        foreach (float x in new[] { 2.6f, 4.5f, 6.0f })
        {
            NoCol(Prim(PrimitiveType.Sphere, "LoggiaLantern", lg, new Vector3(x, 3.3f, -1.5f), Vector3.one * 0.25f, "Bulb"));
            NoCol(Box("LanternChain", lg, x - 0.015f, 3.42f, -1.515f, x + 0.015f, 4.0f, -1.485f, "Gold"));
        }
        // sofa corner: white sofa with pink cushions, two pink armchairs, round table, striped rug
        NoCol(Box("LoggiaRug", lg, 2.4f, 0.083f, -2.45f, 6.6f, 0.088f, -0.95f, "SoftPink"));
        for (float sx = 2.55f; sx < 6.5f; sx += 0.4f) NoCol(Box("RugStripe", lg, sx, 0.084f, -2.45f, sx + 0.15f, 0.089f, -0.95f, "White"));
        Sofa(lg, new Vector3(4.5f, 0.08f, -0.7f), 180f, 3.2f, "White", "HotPink");
        foreach (float cx in new[] { 3.5f, 4.5f, 5.5f })
            RBox("SofaPillow", lg, cx - 0.22f, 0.66f, -0.5f, cx + 0.22f, 0.98f, -0.36f, 0.07f, cx == 4.5f ? "Cloth5" : "Lilac", false);
        Armchair(lg, new Vector3(2.0f, 0.08f, -1.75f), 90f, "HotPink");
        Armchair(lg, new Vector3(7.0f, 0.08f, -1.75f), -90f, "HotPink");
        Lathe("LoggiaTable", lg, "UnitDisc", UnitDiscProfile, new Vector3(4.5f, 0.5f, -1.75f), new Vector3(0.5f, 0.04f, 0.5f), "White");
        NoCol(Cyl("LoggiaTableLeg", lg, 4.5f, 0.08f, -1.75f, 0.1f, 0.42f, "Gold"));
        Vase(lg, new Vector3(4.5f, 0.54f, -1.75f));
        for (int i = 0; i < 3; i++)
        {
            NoCol(Cyl("Candle", lg, 4.2f + i * 0.08f, 0.54f, -1.55f, 0.06f, 0.1f + i * 0.05f, "White"));
            NoCol(Prim(PrimitiveType.Sphere, "Flame", lg, new Vector3(4.2f + i * 0.08f, 0.68f + i * 0.05f, -1.55f), new Vector3(0.025f, 0.05f, 0.025f), "Flame"));
        }
        // hanging swing chair on the left
        SwingChair(lg, new Vector3(0.95f, 0.08f, -1.55f), 4.0f);
        Plant(lg, new Vector3(0.55f, 0.08f, -0.5f), 0.8f);
        Plant(lg, new Vector3(8.3f, 0.08f, -0.55f), 1.0f);
        foreach (float x in new[] { 0.9f, 8.0f }) FlowerPot(lg, new Vector3(x, 0.08f, lz + 0.05f));
    }

    // white round swing chair hanging on gold chains, with a pink cushion
    static void SwingChair(Transform p, Vector3 pos, float ceilingY)
    {
        float seatY = pos.y + 0.45f;
        NoCol(Lathe("SwingSeat", p, "SwingSeat", new[] { new Vector2(0, 0), new Vector2(0.45f, 0), new Vector2(0.5f, 0.12f), new Vector2(0.42f, 0.14f), new Vector2(0, 0.1f) }, new Vector3(pos.x, seatY, pos.z), Vector3.one, "White", false, 24));
        NoCol(Lathe("SwingCushion", p, "UnitDisc", UnitDiscProfile, new Vector3(pos.x, seatY + 0.1f, pos.z), new Vector3(0.4f, 0.1f, 0.4f), "HotPink", false, 24));
        // round frame behind the seat (vertical ring) and the chains
        int n = 18; Vector3 c = new Vector3(pos.x, seatY + 0.6f, pos.z);
        for (int i = 0; i < n; i++)
        {
            float a0 = i * 360f / n * Mathf.Deg2Rad, a1 = (i + 1) * 360f / n * Mathf.Deg2Rad;
            Vector3 q0 = c + new Vector3(0, Mathf.Sin(a0) * 0.6f, Mathf.Cos(a0) * 0.5f), q1 = c + new Vector3(0, Mathf.Sin(a1) * 0.6f, Mathf.Cos(a1) * 0.5f);
            NoCol(Beam(p, "SwingRing", q0, q1, 0.05f, "White"));
        }
        NoCol(Beam(p, "SwingChain", c + Vector3.up * 0.6f, new Vector3(pos.x, ceilingY, pos.z), 0.03f, "Gold"));
        NoCol(Prim(PrimitiveType.Sphere, "SwingPillow", p, new Vector3(pos.x - 0.1f, seatY + 0.35f, pos.z), new Vector3(0.15f, 0.35f, 0.45f), "SoftPink"));
        Blocker(p, pos.x - 0.5f, pos.y, pos.z - 0.5f, pos.x + 0.5f, pos.y + 1.7f, pos.z + 0.5f);
    }

    // small gold pot with roses
    static void FlowerPot(Transform p, Vector3 pos)
    {
        Lathe("FlowerPot", p, "FlowerPot", new[] { new Vector2(0, 0), new Vector2(0.18f, 0), new Vector2(0.24f, 0.4f), new Vector2(0.26f, 0.45f), new Vector2(0, 0.43f) }, pos, Vector3.one, "Gold");
        NoCol(Prim(PrimitiveType.Sphere, "Leaves", p, pos + Vector3.up * 0.55f, new Vector3(0.5f, 0.35f, 0.5f), "Plant"));
        for (int i = 0; i < 6; i++)
            NoCol(Prim(PrimitiveType.Sphere, "Rose", p, pos + Vector3.up * 0.66f + Dir(i * 60f) * 0.15f, Vector3.one * 0.12f, i % 2 == 0 ? "Flower1" : "Flower2"));
    }
    // white round arch from a to b (both at the springing height), with the wall filled up to yTop above it
    static void ArchWithSpandrel(Transform p, Vector3 a, Vector3 b, float yTop, float thick)
    {
        Vector3 c = (a + b) / 2f, d = (b - a).normalized, nrm = Vector3.Cross(d, Vector3.up).normalized;
        float r = Vector3.Distance(a, b) / 2f;
        int n = 14; Vector3 prev = a;
        for (int i = 1; i <= n; i++)
        {
            float t = Mathf.PI * i / n;
            Vector3 q = c - d * r * Mathf.Cos(t) + Vector3.up * r * Mathf.Sin(t);
            NoCol(Beam(p, "ArchRing", prev, q, thick * 0.75f, "Trim"));
            // fill between the arch and the beam above it (the "spandrel")
            Vector3 m = (prev + q) / 2f;
            float h = yTop - m.y, w = Mathf.Abs(Vector3.Dot(q - prev, d)) + 0.02f;
            if (h > 0.02f)
            {
                var f = NoCol(Prim(PrimitiveType.Cube, "Spandrel", p, new Vector3(m.x, m.y + h / 2f, m.z), new Vector3(w, h, thick * 0.55f), "Trim"));
                f.transform.localRotation = Quaternion.LookRotation(nrm);
            }
            prev = q;
        }
        // small keystone at the top
        var k = NoCol(Prim(PrimitiveType.Cube, "Keystone", p, c + Vector3.up * (r + 0.05f), new Vector3(0.16f, 0.22f, thick), "Trim"));
        k.transform.localRotation = Quaternion.LookRotation(nrm);
    }

    // =====================================================================
    // ARCADE: covered walk with white columns and round arches from the front garden to the back yard
    // (like in the Barbie house), with a TERRACE on top that you reach from the bedroom balcony
    // =====================================================================
    static void BuildArcade()
    {
        var g = Group("ArcadeToBackYard");
        float xL = -6.2f, xR = -2.75f, zs = -10.6f, step = 2.0f, top = 3.9f, deck = 4.35f;
        int n = 6;
        float ze = zs + step * (n - 1);
        foreach (float x in new[] { xL, xR })
            for (int i = 0; i < n; i++) Column(g, new Vector3(x, -0.09f, zs + i * step), top + 0.09f, 0.18f);
        float r = (step - 0.36f) / 2f;
        foreach (float x in new[] { xL, xR })
            for (int i = 0; i + 1 < n; i++)
                ArchWithSpandrel(g, new Vector3(x, top - r, zs + i * step + 0.18f), new Vector3(x, top - r, zs + (i + 1) * step - 0.18f), top, 0.26f);
        float r2 = (xR - xL - 0.36f) / 2f;
        foreach (float z in new[] { zs, ze })
            ArchWithSpandrel(g, new Vector3(xL + 0.18f, top - r2, z), new Vector3(xR - 0.18f, top - r2, z), top, 0.26f);
        // the roof is a terrace; a white slab joins it to the bedroom balcony on top of the loggia
        Box("ArcadeRoof", g, xL - 0.3f, top, zs - 0.3f, xR + 0.3f, deck, ze + 0.25f, "Trim");
        Box("TerraceBridge", g, xR + 0.3f, top, -3.1f, -0.3f, deck, ze + 0.25f, "Trim");
        NoCol(Box("ArcadeGold", g, xL - 0.31f, top - 0.04f, zs - 0.31f, xR + 0.31f, top, ze + 0.26f, "Gold"));
        FloorQuad("TerraceMarble", g, xL - 0.3f, zs - 0.3f, xR + 0.3f, ze + 0.25f, deck + 0.002f, "MarbleTex", 1f);
        FloorQuad("TerraceMarble", g, xR + 0.3f, -3.1f, -0.3f, ze + 0.25f, deck + 0.002f, "MarbleTex", 1f);
        BalustradeX(g, xL - 0.25f, xR + 0.25f, zs - 0.25f, deck);
        BalustradeZ(g, zs - 0.25f, ze + 0.2f, xL - 0.25f, deck);
        BalustradeZ(g, zs - 0.25f, -3.05f, xR + 0.25f, deck);
        BalustradeX(g, xR + 0.25f, -0.3f, -3.05f, deck);
        BalustradeX(g, xL - 0.25f, -0.3f, ze + 0.2f, deck);
        // on the terrace: flowers, a small table with two chairs, a lounger
        foreach (var fp in new[] { new Vector3(xL + 0.1f, deck, zs + 0.1f), new Vector3(xR - 0.1f, deck, zs + 0.1f), new Vector3(xL + 0.1f, deck, -3.4f), new Vector3(-0.8f, deck, -2.6f) })
            FlowerPot(g, fp);
        Lathe("TerraceTable", g, "UnitDisc", UnitDiscProfile, new Vector3(-4.5f, deck + 0.72f, -6.6f), new Vector3(0.4f, 0.04f, 0.4f), "White");
        NoCol(Cyl("TerraceTableLeg", g, -4.5f, deck, -6.6f, 0.07f, 0.72f, "Gold"));
        Chair(g, new Vector3(-4.5f, deck, -7.3f), 0f, "HotPink");
        Chair(g, new Vector3(-4.5f, deck, -5.9f), 180f, "HotPink");
        Vase(g, new Vector3(-4.5f, deck + 0.76f, -6.6f));
        Lounger(g, new Vector3(-4.5f, deck, -9.0f), "White");
        // lanterns hanging in the arcade
        for (int i = 0; i + 1 < n; i++)
        {
            float z = zs + (i + 0.5f) * step;
            NoCol(Box("LanternChain", g, -4.49f, top - 0.6f, z - 0.01f, -4.47f, top, z + 0.01f, "Gold"));
            NoCol(Prim(PrimitiveType.Sphere, "ArcadeLantern", g, new Vector3(-4.48f, top - 0.72f, z), Vector3.one * 0.26f, "Bulb"));
        }
        var l = new GameObject("ArcadeLight"); l.transform.SetParent(g, false); l.transform.localPosition = new Vector3(-4.5f, 3.0f, -5.6f);
        var li = l.AddComponent<Light>(); li.type = LightType.Point; li.range = 9f; li.intensity = 1.5f; li.color = new Color(1f, 0.9f, 0.8f);
    }
}
