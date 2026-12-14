// Riri's Dream House - version 7
// File 2 of 4: helpers for furniture, stairs, chandeliers and doors (the rooms are in DreamHouseLayout.cs)
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public static partial class DreamHouseBuilder
{
    // =====================================================================
    // FLOORS
    // =====================================================================

    // =====================================================================
    // WALLS
    // =====================================================================

    // skirting (bottom) and crown (top) around a room; they are thin and have no collider
    // openZ1 = true: no moulding on the z1 side (that side of the room is open, e.g. the hall)
    static void Skirting(Transform p, float x1, float z1, float x2, float z2, float y0, float y1, bool openZ1 = false)
    {
        float i = 0.12f, d = 0.04f;
        foreach (var yy in new[] { y1 - 0.22f })   // v8 round 8: only the crown here; the bottom skirting is made per wall (BuildSkirting)
        {
            float h = yy == y0 ? 0.16f : 0.22f;
            if (!openZ1) NoCol(Box("Mould", p, x1 + i, yy, z1 + i, x2 - i, yy + h, z1 + i + d, "Trim"));
            NoCol(Box("Mould", p, x1 + i, yy, z2 - i - d, x2 - i, yy + h, z2 - i, "Trim"));
            NoCol(Box("Mould", p, x1 + i, yy, z1 + i, x1 + i + d, yy + h, z2 - i, "Trim"));
            NoCol(Box("Mould", p, x2 - i - d, yy, z1 + i, x2 - i, yy + h, z2 - i, "Trim"));
        }
    }

    // =====================================================================
    // LOBBY
    // =====================================================================

    // vertical stripes on one wall. holes = groups of 4 numbers (u1, u2, y1, y2) where no stripe is drawn
    static void Stripes(Transform p, bool alongX, float w, float u1, float u2, float[] holes)
    {
        float y0 = 0.18f, y1 = LobbyH - 0.25f, width = 0.32f, gap = 0.78f;
        for (float u = u1 + 0.2f; u < u2 - 0.1f; u += gap)
        {
            var segs = new List<Vector2> { new Vector2(y0, y1) };
            if (holes != null)
                for (int i = 0; i + 3 < holes.Length; i += 4)
                {
                    if (u + width / 2f < holes[i] || u - width / 2f > holes[i + 1]) continue;
                    var next = new List<Vector2>();
                    foreach (var sgm in segs)
                    {
                        if (holes[i + 2] > sgm.x) next.Add(new Vector2(sgm.x, Mathf.Min(sgm.y, holes[i + 2])));
                        if (holes[i + 3] < sgm.y) next.Add(new Vector2(Mathf.Max(sgm.x, holes[i + 3]), sgm.y));
                    }
                    segs = next;
                }
            foreach (var sgm in segs)
            {
                if (sgm.y - sgm.x < 0.1f) continue;
                if (alongX) NoCol(Box("Stripe", p, u - width / 2f, sgm.x, w - 0.008f, u + width / 2f, sgm.y, w + 0.008f, "Stripe"));
                else NoCol(Box("Stripe", p, w - 0.008f, sgm.x, u - width / 2f, w + 0.008f, sgm.y, u + width / 2f, "Stripe"));
            }
        }
    }

    // ---------- curved staircase (polar coordinates) ----------
    static void CurvedStair(Transform parent, string name, Vector3 c, float rIn, float rOut, float fromDeg, float toDeg, int steps)
    {
        var st = Group(name, parent);
        float rMid = (rIn + rOut) / 2f;
        float rise = FloorY / steps;
        float dAng = (toDeg - fromDeg) / steps;
        float stepWidth = Mathf.Abs(dAng) * Mathf.Deg2Rad * rOut + 0.08f;
        Mesh stepMesh = RoundedBoxMesh(new Vector3(rOut - rIn, 0.24f, stepWidth), 0.03f);
        Vector3 prevOut = Vector3.zero, prevIn = Vector3.zero;
        for (int i = 0; i < steps; i++)
        {
            float ang = fromDeg + dAng * (i + 0.5f);
            float rad = ang * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Cos(rad), 0, Mathf.Sin(rad));
            float top = (i + 1) * rise;
            var step = MeshObj("Step_" + i, st, stepMesh, "White", 0, c + dir * rMid + Vector3.up * (top - 0.12f), Vector3.one, Quaternion.Euler(0, -ang, 0));
            step.AddComponent<BoxCollider>();
            var runner = NoCol(Prim(PrimitiveType.Cube, "Runner_" + i, st, c + dir * rMid + Vector3.up * (top + 0.006f), new Vector3(0.85f, 0.012f, stepWidth), "Carpet"));
            runner.transform.localRotation = Quaternion.Euler(0, -ang, 0);
            Vector3 pOut = c + dir * (rOut - 0.08f) + Vector3.up * top;
            Vector3 pIn = c + dir * (rIn + 0.08f) + Vector3.up * top;
            MeshObj("BalOut_" + i, st, BalusterMesh(), "White", 0, pOut, Vector3.one, Quaternion.identity);
            MeshObj("BalIn_" + i, st, BalusterMesh(), "White", 0, pIn, Vector3.one, Quaternion.identity);
            Vector3 tOut = pOut + Vector3.up * 0.95f, tIn = pIn + Vector3.up * 0.95f;
            if (i > 0) { Beam(st, "RailOut_" + i, prevOut, tOut, 0.09f, "HotPink"); Beam(st, "RailIn_" + i, prevIn, tIn, 0.09f, "HotPink"); }
            prevOut = tOut; prevIn = tIn;
        }
        Vector3 d0 = new Vector3(Mathf.Cos(fromDeg * Mathf.Deg2Rad), 0, Mathf.Sin(fromDeg * Mathf.Deg2Rad));
        Newel(st, c + d0 * rOut); Newel(st, c + d0 * rIn);
    }

    static void Newel(Transform p, Vector3 pos)
    {
        Lathe("Newel", p, "Newel", new[] { new Vector2(0, 0), new Vector2(0.17f, 0), new Vector2(0.17f, 0.12f), new Vector2(0.11f, 0.2f), new Vector2(0.08f, 0.9f), new Vector2(0.13f, 1.0f), new Vector2(0.13f, 1.12f), new Vector2(0, 1.12f) }, pos, Vector3.one, "White");
        NoCol(Prim(PrimitiveType.Sphere, "NewelBall", p, pos + Vector3.up * 1.27f, Vector3.one * 0.3f, "Gold"));
    }

    static Mesh BalusterMesh()
    {
        return LatheMesh("Baluster", new[] { new Vector2(0, 0), new Vector2(0.06f, 0), new Vector2(0.06f, 0.07f), new Vector2(0.035f, 0.12f), new Vector2(0.03f, 0.35f), new Vector2(0.065f, 0.55f), new Vector2(0.03f, 0.75f), new Vector2(0.03f, 0.85f), new Vector2(0.055f, 0.9f), new Vector2(0.055f, 0.95f), new Vector2(0, 0.95f) }, 10);
    }

    static void BalustradeX(Transform p, float x1, float x2, float z, float y, string rail = "HotPink", string bal = "White")
    {
        RBox("Handrail", p, x1, y + 0.93f, z - 0.07f, x2, y + 1.05f, z + 0.07f, 0.04f, rail);
        for (float x = x1; x <= x2 + 0.01f; x += 0.3f)
            MeshObj("Baluster", p, BalusterMesh(), bal, 0, new Vector3(x, y, z), Vector3.one, Quaternion.identity);
    }

    static void BalustradeZ(Transform p, float z1, float z2, float x, float y, string rail = "HotPink", string bal = "White")
    {
        RBox("Handrail", p, x - 0.07f, y + 0.93f, z1, x + 0.07f, y + 1.05f, z2, 0.04f, rail);
        for (float z = z1; z <= z2 + 0.01f; z += 0.3f)
            MeshObj("Baluster", p, BalusterMesh(), bal, 0, new Vector3(x, y, z), Vector3.one, Quaternion.identity);
    }

    // ---------- crystal chandelier ----------
    static void Chandelier(Transform parent, Vector3 top, float s, float drop)
    {
        var ch = Group("CrystalChandelier", parent);
        Vector3 centre = top + Vector3.down * drop;
        NoCol(Beam(ch, "Chain", top, centre + Vector3.up * 0.5f * s, 0.05f, "Gold"));
        MeshObj("Body", ch, LatheMesh("ChBody", new[] { new Vector2(0, -0.55f), new Vector2(0.1f, -0.52f), new Vector2(0.22f, -0.38f), new Vector2(0.2f, -0.22f), new Vector2(0.07f, -0.1f), new Vector2(0.09f, 0.12f), new Vector2(0.05f, 0.35f), new Vector2(0.1f, 0.48f), new Vector2(0, 0.52f) }, 20), "Gold", 0, centre, Vector3.one * s, Quaternion.identity);
        Diamond(ch, centre + Vector3.down * 0.66f * s, 0.16f * s);
        CandleRing(ch, centre + Vector3.down * 0.15f * s, 1.05f * s, 8, s);
        CandleRing(ch, centre + Vector3.up * 0.3f * s, 0.6f * s, 6, s);
        int strands = 32;
        for (int i = 0; i < strands; i++)
        {
            float a = i * Mathf.PI * 2f / strands;
            float rr = (i % 2 == 0 ? 0.95f : 0.75f) * s;
            Vector3 hang = centre + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * rr + Vector3.down * 0.12f * s;
            int n = 3 + (i % 3);
            for (int k = 0; k < n; k++) Diamond(ch, hang + Vector3.down * (0.1f + k * 0.11f) * s, (k == n - 1 ? 0.075f : 0.05f) * s);
        }
        for (int i = 0; i < 8; i++)
        {
            float a1 = i * Mathf.PI * 2f / 8, a2 = (i + 1) * Mathf.PI * 2f / 8;
            for (int k = 1; k < 8; k++)
            {
                float t = k / 8f;
                float a = Mathf.Lerp(a1, a2, t);
                float sag = Mathf.Sin(t * Mathf.PI) * 0.28f * s;
                Diamond(ch, centre + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 1.12f * s + Vector3.down * (0.08f * s + sag), 0.045f * s);
            }
        }
        var lightGo = new GameObject("ChandelierLight");
        lightGo.transform.SetParent(ch, false);
        lightGo.transform.localPosition = centre + Vector3.down * 0.3f * s;
        var l = lightGo.AddComponent<Light>();
        l.type = LightType.Point; l.range = 9f * s; l.intensity = 6f; l.color = new Color(1f, 0.88f, 0.7f);
    }

    static void CandleRing(Transform ch, Vector3 c, float radius, int arms, float s)
    {
        for (int i = 0; i < arms; i++)
        {
            float a = i * Mathf.PI * 2f / arms;
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 tip = c + dir * radius + Vector3.up * 0.12f * s;
            Vector3 elbow = c + dir * radius * 0.6f + Vector3.down * 0.1f * s;
            NoCol(Beam(ch, "Arm", c, elbow, 0.045f * s, "Gold"));
            NoCol(Beam(ch, "ArmCurve", elbow, tip, 0.045f * s, "Gold"));
            MeshObj("CandleCup", ch, LatheMesh("CandleCup", new[] { new Vector2(0, 0), new Vector2(0.03f, 0), new Vector2(0.09f, 0.05f), new Vector2(0.08f, 0.07f), new Vector2(0, 0.06f) }, 14), "Gold", 0, tip, Vector3.one * s, Quaternion.identity);
            NoCol(Prim(PrimitiveType.Cylinder, "Candle", ch, tip + Vector3.up * 0.15f * s, new Vector3(0.055f * s, 0.1f * s, 0.055f * s), "White"));
            NoCol(Prim(PrimitiveType.Sphere, "Flame", ch, tip + Vector3.up * 0.3f * s, new Vector3(0.045f, 0.09f, 0.045f) * s, "Flame"));
            Diamond(ch, tip + Vector3.down * 0.1f * s, 0.06f * s);
        }
    }

    static void Diamond(Transform p, Vector3 pos, float size)
    {
        MeshObj("Crystal", p, DiamondMesh(), "Crystal", 0, pos, new Vector3(size, size, size), Quaternion.Euler(0, 22.5f, 0));
    }

    // =====================================================================
    // FURNITURE PIECES
    // =====================================================================
    static Transform Local(Transform p, string name, Vector3 pos, float rotY)
    {
        var t = new GameObject(name).transform;
        t.SetParent(p, false); t.localPosition = pos; t.localRotation = Quaternion.Euler(0, rotY, 0);
        return t;
    }

    // upholstered chair facing +z (rotY turns it)
    static void Chair(Transform p, Vector3 pos, float rotY, string mat)
    {
        var c = Local(p, "Chair", pos, rotY);
        RBox("Seat", c, -0.25f, 0.4f, -0.25f, 0.25f, 0.53f, 0.26f, 0.05f, mat);
        RBox("Back", c, -0.24f, 0.5f, -0.31f, 0.24f, 1.15f, -0.2f, 0.06f, mat);
        RBox("BackTrim", c, -0.26f, 1.1f, -0.32f, 0.26f, 1.18f, -0.19f, 0.03f, "Gold", false);
        foreach (var lx in new[] { -0.21f, 0.21f }) foreach (var lz in new[] { -0.21f, 0.21f })
            NoCol(Cyl("Leg", c, lx, 0, lz, 0.045f, 0.41f, "Gold"));
    }

    // sofa facing +z; arms can be left out where two pieces join (L-shape)
    static void Sofa(Transform p, Vector3 pos, float rotY, float width, string mat, string cushion, bool armL = true, bool armR = true)
    {
        var s = Local(p, "Sofa", pos, rotY);
        float w = width / 2f;
        RBox("Base", s, -w, 0.1f, -0.5f, w, 0.45f, 0.5f, 0.07f, mat);
        RBox("Back", s, -w, 0.45f, -0.5f, w, 1.0f, -0.22f, 0.09f, mat);
        if (armL) RBox("Arm_L", s, -w, 0.45f, -0.5f, -w + 0.22f, 0.75f, 0.5f, 0.09f, mat);
        if (armR) RBox("Arm_R", s, w - 0.22f, 0.45f, -0.5f, w, 0.75f, 0.5f, 0.09f, mat);
        float x1 = armL ? -w + 0.22f : -w, x2 = armR ? w - 0.22f : w;
        int n = Mathf.Max(1, Mathf.RoundToInt((x2 - x1) / 0.75f));
        for (int i = 0; i < n; i++)
        {
            float a = x1 + (x2 - x1) * i / n + 0.02f, b = x1 + (x2 - x1) * (i + 1) / n - 0.02f;
            RBox("SeatCushion", s, a, 0.45f, -0.22f, b, 0.6f, 0.48f, 0.07f, cushion, false);
            RBox("BackCushion", s, a, 0.58f, -0.24f, b, 1.0f, -0.06f, 0.08f, cushion, false);
        }
        foreach (var lx in new[] { -w + 0.08f, w - 0.08f }) foreach (var lz in new[] { -0.42f, 0.42f })
            NoCol(Cyl("Leg", s, lx, 0, lz, 0.06f, 0.1f, "Gold"));
    }

    static void Armchair(Transform p, Vector3 pos, float rotY, string mat)
    {
        var a = Local(p, "Armchair", pos, rotY);
        RBox("Base", a, -0.45f, 0.12f, -0.42f, 0.45f, 0.45f, 0.42f, 0.1f, mat);
        RBox("Back", a, -0.45f, 0.45f, -0.42f, 0.45f, 1.05f, -0.18f, 0.12f, mat);
        RBox("Arm_L", a, -0.45f, 0.45f, -0.42f, -0.27f, 0.72f, 0.42f, 0.08f, mat);
        RBox("Arm_R", a, 0.27f, 0.45f, -0.42f, 0.45f, 0.72f, 0.42f, 0.08f, mat);
        RBox("Cushion", a, -0.27f, 0.45f, -0.18f, 0.27f, 0.58f, 0.4f, 0.06f, "SoftPink", false);
        foreach (var lx in new[] { -0.38f, 0.38f }) foreach (var lz in new[] { -0.35f, 0.35f })
            NoCol(Cyl("Leg", a, lx, 0, lz, 0.05f, 0.12f, "Gold"));
    }

    static void Table(Transform p, float x1, float z1, float x2, float z2, float h, string top, string legs)
    {
        RBox("TableTop", p, x1, h - 0.06f, z1, x2, h, z2, 0.025f, top);
        foreach (var lx in new[] { x1 + 0.12f, x2 - 0.12f }) foreach (var lz in new[] { z1 + 0.12f, z2 - 0.12f })
            Cyl("TableLeg", p, lx, 0, lz, 0.07f, h - 0.06f, legs);
    }

    static void Plant(Transform p, Vector3 basePos, float h = 1f)
    {
        Lathe("Pot", p, "Pot", new[] { new Vector2(0, 0), new Vector2(0.17f, 0), new Vector2(0.27f, 0.4f), new Vector2(0.3f, 0.48f), new Vector2(0.3f, 0.52f), new Vector2(0.25f, 0.52f), new Vector2(0, 0.5f) }, basePos, Vector3.one * h, "White");
        NoCol(Lathe("PotRim", p, "PotRim", new[] { new Vector2(0.29f, 0.46f), new Vector2(0.31f, 0.46f), new Vector2(0.31f, 0.52f), new Vector2(0.29f, 0.52f), new Vector2(0.29f, 0.46f) }, basePos, Vector3.one * h, "Gold", false));
        Vector3 c = basePos + Vector3.up * 0.75f * h;
        NoCol(Prim(PrimitiveType.Sphere, "Leaves", p, c + Vector3.up * 0.2f * h, new Vector3(0.6f, 0.75f, 0.6f) * h, "Plant"));
        for (int i = 0; i < 6; i++)
        {
            float a = i * 60f + (i % 2) * 15f;
            var leaf = NoCol(Prim(PrimitiveType.Sphere, "Leaf", p, c + Quaternion.Euler(0, a, 0) * new Vector3(0, 0.12f, 0.3f) * h, new Vector3(0.22f, 0.08f, 0.7f) * h, i % 2 == 0 ? "Plant" : "Plant2"));
            leaf.transform.localRotation = Quaternion.Euler(0, a, 0) * Quaternion.Euler(-30f, 0, 0);
        }
    }

    // painting of a palm tree on the beach, in a gold frame, hung on a wall facing "facing"
    static void Frame(Transform p, Vector3 centre, Vector3 facing, float w, float h)
    {
        var f = new GameObject("Painting").transform;
        f.SetParent(p, false); f.localPosition = centre; f.localRotation = Quaternion.LookRotation(facing);
        RBox("Frame", f, -w / 2 - 0.08f, -h / 2 - 0.08f, 0, w / 2 + 0.08f, h / 2 + 0.08f, 0.06f, 0.03f, "Gold", false);
        NoCol(Box("Sky", f, -w / 2, -h / 2 + h * 0.35f, 0.06f, w / 2, h / 2, 0.07f, "Sky"));
        NoCol(Box("Sea", f, -w / 2, -h / 2 + h * 0.22f, 0.06f, w / 2, -h / 2 + h * 0.35f, 0.07f, "Water"));
        NoCol(Box("Sand", f, -w / 2, -h / 2, 0.06f, w / 2, -h / 2 + h * 0.22f, 0.07f, "Cream"));
        NoCol(Box("PalmTrunk", f, -0.05f * w, -h * 0.35f, 0.07f, 0.02f * w, h * 0.22f, 0.08f, "Trunk"));
        for (int i = 0; i < 5; i++)
        {
            var leaf = NoCol(Prim(PrimitiveType.Sphere, "PalmLeaf", f, new Vector3(-0.015f * w, h * 0.22f, 0.08f), new Vector3(w * 0.42f, h * 0.06f, 0.01f), "Plant"));
            leaf.transform.localRotation = Quaternion.Euler(0, 0, -60f + i * 30f);
            leaf.transform.localPosition += leaf.transform.localRotation * new Vector3(w * 0.18f, 0, 0);
        }
        NoCol(Prim(PrimitiveType.Sphere, "Sun", f, new Vector3(w * 0.28f, h * 0.3f, 0.075f), new Vector3(0.16f, 0.16f, 0.01f) * w, "HotPink"));
    }

    // oval mirror in a gold frame; "facing" = direction it looks at
    static void OvalMirror(Transform p, Vector3 centre, Vector3 facing, float w, float h)
    {
        Quaternion rot = Quaternion.LookRotation(facing) * Quaternion.Euler(90f, 0, 0);
        Mesh disc = LatheMesh("Disc", new[] { new Vector2(0, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 1f), new Vector2(0, 1f) }, 36);
        MeshObj("MirrorFrame", p, disc, "Gold", 0, centre, new Vector3(w + 0.16f, 0.04f, h + 0.16f), rot);
        MeshObj("Mirror", p, disc, "Mirror", 0, centre + facing * 0.03f, new Vector3(w, 0.02f, h), rot);
    }

    // Hollywood mirror with light bulbs, on a wall facing -z
    static void HollywoodMirror(Transform p, float cx, float y, float z, float w, float h)
    {
        RBox("MirrorFrame", p, cx - w / 2 - 0.1f, y - 0.1f, z - 0.05f, cx + w / 2 + 0.1f, y + h + 0.1f, z, 0.03f, "Gold", false);
        NoCol(Box("MirrorGlass", p, cx - w / 2, y, z - 0.07f, cx + w / 2, y + h, z - 0.05f, "Mirror"));
        for (int i = 0; i <= 4; i++)
        {
            float yy = y + h * i / 4f;
            NoCol(Prim(PrimitiveType.Sphere, "Bulb", p, new Vector3(cx - w / 2 - 0.02f, yy, z - 0.09f), Vector3.one * 0.1f, "Bulb"));
            NoCol(Prim(PrimitiveType.Sphere, "Bulb", p, new Vector3(cx + w / 2 + 0.02f, yy, z - 0.09f), Vector3.one * 0.1f, "Bulb"));
        }
        for (int i = 1; i < 4; i++)
            NoCol(Prim(PrimitiveType.Sphere, "Bulb", p, new Vector3(cx - w / 2 + w * i / 4f, y + h + 0.02f, z - 0.09f), Vector3.one * 0.1f, "Bulb"));
    }

    // =====================================================================
    // KITCHEN (like the Sims photo): pink cabinets, white tops, oval island, range with hood
    // =====================================================================
    static void Cabinets(Transform p, float x1, float z1, float x2, float z2, Vector3 front)
    {
        RBox("Cabinet", p, x1, 0, z1, x2, 0.88f, z2, 0.03f, "SoftPink");
        RBox("Countertop", p, x1 - 0.02f, 0.88f, z1 - 0.02f, x2 + 0.02f, 0.95f, z2 + 0.02f, 0.02f, "White", false);
        bool alongX = Mathf.Abs(front.z) > 0.5f;
        float len = alongX ? x2 - x1 : z2 - z1;
        int n = Mathf.Max(1, Mathf.RoundToInt(len / 0.6f));
        for (int i = 0; i < n; i++)
        {
            float u = (alongX ? x1 : z1) + len * (i + 0.5f) / n;
            Vector3 face = alongX ? new Vector3(u, 0.45f, front.z > 0 ? z2 : z1) : new Vector3(front.x > 0 ? x2 : x1, 0.45f, u);
            // door panel and a gold knob on each cabinet
            Vector3 size = alongX ? new Vector3(len / n - 0.08f, 0.7f, 0.03f) : new Vector3(0.03f, 0.7f, len / n - 0.08f);
            MeshObj("CabDoor", p, RoundedBoxMesh(size, 0.012f), "HotPink", 0, face + front * 0.01f, Vector3.one, Quaternion.identity);
            NoCol(Prim(PrimitiveType.Sphere, "Knob", p, face + front * 0.04f + Vector3.up * 0.25f, Vector3.one * 0.05f, "Gold"));
        }
    }

    static void GlassCabinet(Transform p, float x1, float x2, float y1, float y2, float zWall)
    {
        RBox("WallCabinet", p, x1, y1, zWall - 0.35f, x2, y2, zWall, 0.03f, "White", false);
        int n = Mathf.Max(1, Mathf.RoundToInt((x2 - x1) / 0.6f));
        for (int i = 0; i < n; i++)
        {
            float a = x1 + (x2 - x1) * i / n + 0.06f, b = x1 + (x2 - x1) * (i + 1) / n - 0.06f;
            NoCol(Box("GlassDoor", p, a, y1 + 0.08f, zWall - 0.37f, b, y2 - 0.08f, zWall - 0.35f, "Glass"));
            NoCol(Box("Muntin", p, (a + b) / 2f - 0.015f, y1 + 0.08f, zWall - 0.38f, (a + b) / 2f + 0.015f, y2 - 0.08f, zWall - 0.36f, "Trim"));
            NoCol(Box("Muntin", p, a, (y1 + y2) / 2f - 0.015f, zWall - 0.38f, b, (y1 + y2) / 2f + 0.015f, zWall - 0.36f, "Trim"));
            NoCol(Lathe("Plate", p, "Plate", new[] { new Vector2(0, 0), new Vector2(0.13f, 0), new Vector2(0.15f, 0.02f), new Vector2(0, 0.015f) }, new Vector3((a + b) / 2f, y1 + 0.05f, zWall - 0.18f), Vector3.one, "SoftPink", false));
        }
    }


    // =====================================================================
    // LIVING ROOM (like the Sims photo): cut corners, white L-sofa, black round table, pink armchairs
    // =====================================================================
    static void CornerWall(Transform p, Vector3 a, Vector3 b, float h)
    {
        var go = Prim(PrimitiveType.Cube, "CornerWall", p, (a + b) / 2f + Vector3.up * h / 2f, new Vector3(0.2f, h, Vector3.Distance(a, b)), "PinkWall");
        go.transform.localRotation = Quaternion.LookRotation(b - a);
        var sk = NoCol(Prim(PrimitiveType.Cube, "CornerSkirting", p, (a + b) / 2f + Vector3.up * 0.08f, new Vector3(0.26f, 0.16f, Vector3.Distance(a, b)), "Trim"));
        sk.transform.localRotation = Quaternion.LookRotation(b - a);
    }


    // =====================================================================
    // DINING ROOM + BATHROOM (ground floor of the back wing)
    // =====================================================================

    // =====================================================================
    // CLOSET ON THE GROUND FLOOR (like the long Barbie closet: pink runner, shelves both sides, mirror at the end)
    // =====================================================================
    // every colour of the rainbow for clothes (like the closet in the Barbie cartoon)
    static readonly string[] Rainbow = { "HotPink", "Cloth5", "Cloth6", "Lilac", "Cloth8", "Cloth7", "Cloth1", "Cloth11", "Cloth9", "Cloth3", "Cloth10", "Cloth2", "SoftPink", "Cloth4" };

    static void ShelfUnits(Transform p, float x1, float x2, float zWall, float dirZ)
    {
        // version 8 round 3: a row of PINK and GOLD closet units against a wall along x (dirZ = +1 if they face +z).
        // Every second unit has hanging clothes (open, with gold arch frame); the others are closed with
        // glass doors in gold frames, full of folded clothes in all colours, with a light strip on top.
        float depth = 0.6f, H = 3.4f;
        float zb = zWall, zf = zWall + dirZ * depth;
        float za = Mathf.Min(zb, zf), zc = Mathf.Max(zb, zf);
        RBox("ShelfBack", p, x1, 0, Mathf.Min(zb, zb + dirZ * 0.04f), x2, H, Mathf.Max(zb, zb + dirZ * 0.04f), 0.01f, "SoftPink", false);
        RBox("Plinth", p, x1, 0, za, x2, 0.12f, zc, 0.02f, "HotPink", false);
        NoCol(Box("Top", p, x1, H - 0.05f, za, x2, H, zc, "HotPink"));
        Blocker(p, x1, 0, za, x2, H, zc);
        int units = Mathf.Max(1, Mathf.RoundToInt((x2 - x1) / 1.0f));
        float uw = (x2 - x1) / units;
        float zFace = zf - dirZ * 0.02f;
        float zi1 = Mathf.Min(zb, zFace), zi2 = Mathf.Max(zb, zFace);
        string[] cloth = Rainbow;
        for (int u = 0; u <= units; u++)
        {
            // white dividers with a gold strip on the front edge
            float ux0 = x1 + u * uw;
            NoCol(Box("Divider", p, ux0 - 0.035f, 0, Mathf.Min(zb, zf), ux0 + 0.035f, H, Mathf.Max(zb, zf), "White"));
            NoCol(Box("DividerGold", p, ux0 - 0.04f, 0.12f, Mathf.Min(zf, zf + dirZ * 0.015f), ux0 + 0.04f, H - 0.12f, Mathf.Max(zf, zf + dirZ * 0.015f), "Gold"));
        }
        for (int u = 0; u < units; u++)
        {
            float ux = x1 + u * uw;
            // light strip under the top of every unit
            NoCol(Box("LightStrip", p, ux + 0.08f, H - 0.2f, Mathf.Min(zFace, zFace - dirZ * 0.06f), ux + uw - 0.08f, H - 0.17f, Mathf.Max(zFace, zFace - dirZ * 0.06f), "Bulb"));
            if (u % 2 == 0)
            {
                // hanging clothes: long dresses below, tops and jackets above, both on gold rails
                float rz = (zb + zf) / 2f;
                NoCol(Box("Rail", p, ux + 0.05f, 1.75f, rz - 0.02f, ux + uw - 0.05f, 1.79f, rz + 0.02f, "Gold"));
                for (int k = 0; k < 9; k++)
                {
                    float cx = ux + 0.11f + k * (uw - 0.22f) / 8f;
                    float len = 0.8f + (k % 3) * 0.25f;
                    NoCol(RBox("Dress", p, cx - 0.045f, 1.75f - len, rz - 0.22f, cx + 0.045f, 1.73f, rz + 0.22f, 0.035f, cloth[(k + u * 3) % cloth.Length], false));
                }
                NoCol(Box("Rail", p, ux + 0.05f, 3.0f, rz - 0.02f, ux + uw - 0.05f, 3.04f, rz + 0.02f, "Gold"));
                for (int k = 0; k < 9; k++)
                {
                    float cx = ux + 0.11f + k * (uw - 0.22f) / 8f;
                    NoCol(RBox("Top", p, cx - 0.04f, 2.38f, rz - 0.2f, cx + 0.04f, 2.99f, rz + 0.2f, 0.035f, cloth[(k * 2 + u + 5) % cloth.Length], false));
                }
                // shoes on the floor of the unit
                for (int k = 0; k < 4; k++)
                {
                    float cx = ux + 0.15f + k * (uw - 0.3f) / 3f;
                    NoCol(RBox("Shoe", p, cx - 0.05f, 0.12f, rz - 0.13f, cx + 0.05f, 0.2f, rz + 0.13f, 0.03f, cloth[(k + u + 9) % cloth.Length], false));
                }
                // gold arch frame at the front
                NoCol(Box("ArchTop", p, ux + 0.04f, H - 0.32f, Mathf.Min(zf, zf + dirZ * 0.02f), ux + uw - 0.04f, H - 0.24f, Mathf.Max(zf, zf + dirZ * 0.02f), "Gold"));
                NoCol(Prim(PrimitiveType.Sphere, "ArchCrest", p, new Vector3(ux + uw / 2f, H - 0.28f, zf + dirZ * 0.02f), new Vector3(0.22f, 0.16f, 0.04f), "Gold"));
            }
            else
            {
                // closed unit: shelves with folded clothes in every colour behind glass doors
                for (int s = 0; s < 6; s++)
                {
                    float y = 0.3f + s * 0.45f;
                    NoCol(Box("Shelf", p, ux + 0.05f, y, zi1, ux + uw - 0.05f, y + 0.03f, zi2, "White"));
                    NoCol(Box("ShelfGold", p, ux + 0.05f, y, Mathf.Min(zFace, zFace - dirZ * 0.02f), ux + uw - 0.05f, y + 0.03f, Mathf.Max(zFace, zFace - dirZ * 0.02f), "Gold"));
                    if (s == 5)
                    {
                        // top shelf: hat box and handbag
                        NoCol(Lathe("HatBox", p, "UnitDisc", new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) }, new Vector3(ux + uw * 0.3f, y + 0.03f, (zb + zf) / 2f), new Vector3(0.17f, 0.24f, 0.17f), cloth[(u + 2) % cloth.Length], false, 20));
                        NoCol(RBox("Handbag", p, ux + uw * 0.55f, y + 0.03f, (zb + zf) / 2f - 0.07f, ux + uw * 0.85f, y + 0.25f, (zb + zf) / 2f + 0.07f, 0.05f, cloth[(u + 6) % cloth.Length], false));
                        continue;
                    }
                    for (int k = 0; k < 3; k++)
                    {
                        float cx = ux + 0.1f + k * (uw - 0.2f) / 3f;
                        float w = (uw - 0.3f) / 3f;
                        // two folded piles of different colours on top of each other
                        NoCol(RBox("Folded", p, cx, y + 0.03f, zi1 + 0.08f, cx + w, y + 0.16f, zi2 - 0.08f, 0.03f, cloth[(k + s * 3 + u) % cloth.Length], false));
                        NoCol(RBox("Folded", p, cx + 0.01f, y + 0.16f, zi1 + 0.09f, cx + w - 0.01f, y + 0.28f, zi2 - 0.09f, 0.03f, cloth[(k + s * 3 + u + 7) % cloth.Length], false));
                    }
                }
                // glass doors in gold frames with gold knobs
                float gz1 = Mathf.Min(zf, zf + dirZ * 0.01f), gz2 = Mathf.Max(zf, zf + dirZ * 0.01f);
                float fz1 = Mathf.Min(zf, zf + dirZ * 0.03f), fz2 = Mathf.Max(zf, zf + dirZ * 0.03f);
                float mid = ux + uw / 2f, y1 = 0.16f, y2 = H - 0.24f;
                NoCol(Box("GlassDoor", p, ux + 0.05f, y1, gz1, ux + uw - 0.05f, y2, gz2, "Glass"));
                NoCol(Box("DoorFrame", p, ux + 0.05f, y1, fz1, ux + uw - 0.05f, y1 + 0.05f, fz2, "Gold"));
                NoCol(Box("DoorFrame", p, ux + 0.05f, y2 - 0.05f, fz1, ux + uw - 0.05f, y2, fz2, "Gold"));
                NoCol(Box("DoorFrame", p, mid - 0.02f, y1, fz1, mid + 0.02f, y2, fz2, "Gold"));
                foreach (float kx in new[] { mid - 0.07f, mid + 0.07f })
                    NoCol(Prim(PrimitiveType.Sphere, "Knob", p, new Vector3(kx, 1.35f, zf + dirZ * 0.05f), Vector3.one * 0.06f, "Gold"));
            }
        }
        NoCol(Box("Cornice", p, x1, H - 0.12f, Mathf.Min(zb, zf) - 0.02f, x2, H, Mathf.Max(zb, zf) + 0.02f, "Gold"));
    }

    // invisible wall so the player cannot walk into furniture with an open front
    static void Blocker(Transform p, float x1, float y1, float z1, float x2, float y2, float z2)
    {
        var go = new GameObject("Blocker");
        go.transform.SetParent(p, false);
        var bc = go.AddComponent<BoxCollider>();
        bc.center = new Vector3((x1 + x2) / 2f, (y1 + y2) / 2f, (z1 + z2) / 2f);
        bc.size = new Vector3(Mathf.Abs(x2 - x1), Mathf.Abs(y2 - y1), Mathf.Abs(z2 - z1));
    }


    // =====================================================================
    // SECOND FLOOR: glam room, bedroom, closet
    // =====================================================================

    static void ClothesWall(Transform p, float from, float at, float to, bool alongX, float y)
    {
        float railY = y + 1.9f;
        Vector3 a = alongX ? new Vector3(from, railY, at - 0.3f) : new Vector3(at - 0.3f, railY, from);
        Vector3 b = alongX ? new Vector3(to, railY, at - 0.3f) : new Vector3(at - 0.3f, railY, to);
        NoCol(Beam(p, "ClothesRail", a, b, 0.05f, "Gold"));
        if (alongX) Box("TopShelf", p, from, railY + 0.3f, at - 0.55f, to, railY + 0.35f, at, "White");
        else Box("TopShelf", p, at - 0.55f, railY + 0.3f, from, at, railY + 0.35f, to, "White");
        int n = Mathf.FloorToInt((to - from) / 0.28f);
        for (int i = 0; i < n; i++)
        {
            float u = from + 0.14f + i * 0.28f;
            float len = 0.8f + (i % 3) * 0.3f;
            string m = "Cloth" + (1 + i % 4);
            if (alongX) NoCol(RBox("Outfit", p, u - 0.1f, railY - len, at - 0.55f, u + 0.1f, railY - 0.05f, at - 0.05f, 0.05f, m, false));
            else NoCol(RBox("Outfit", p, at - 0.55f, railY - len, u - 0.1f, at - 0.05f, railY - 0.05f, u + 0.1f, 0.05f, m, false));
        }
    }

    // =====================================================================
    // SPIRAL STAIR: from the ground-floor closet up to the second-floor closet
    // 24 steps, 22.5 degrees each (one and a half turns), 0.1875 m high each
    // =====================================================================

    // =====================================================================
    // DOORS that open by themselves (script AutoDoor)
    // =====================================================================

    static void DoubleDoor(Transform p, string name, bool alongX, float w, float u1, float u2, float y0, float h, float intoSign, int style, float dist)
    {
        float lw = (u2 - u1) / 2f;
        Vector3 along = alongX ? Vector3.right : Vector3.forward;
        Vector3 into = alongX ? new Vector3(0, 0, intoSign) : new Vector3(intoSign, 0, 0);
        Vector3 h1 = alongX ? new Vector3(u1, y0, w) : new Vector3(w, y0, u1);
        Vector3 h2 = alongX ? new Vector3(u2, y0, w) : new Vector3(w, y0, u2);
        Vector3 centre = (h1 + h2) / 2f;
        Leaf(p, name + "_A", h1, along, lw, h, into, style, centre, dist);
        Leaf(p, name + "_B", h2, -along, lw, h, into, style, centre, dist);
    }

    static void Leaf(Transform p, string name, Vector3 hinge, Vector3 along, float wd, float h, Vector3 into, int style, Vector3 centre, float dist)
    {
        var pivot = new GameObject(name + "_Hinge").transform;
        pivot.SetParent(p, false);
        pivot.localPosition = hinge;
        Vector3 zw = Vector3.Cross(along, Vector3.up);          // where the leaf's local +z points
        pivot.localRotation = Quaternion.LookRotation(zw, Vector3.up);
        float ang = Vector3.Dot(into, zw) < 0 ? 95f : -95f;    // swing towards "into"
        float t = 0.05f;
        if (style == 1)
        {
            RBox("Stile", pivot, 0.01f, 0, -t, 0.11f, h, t, 0.02f, "Trim");
            RBox("Stile", pivot, wd - 0.11f, 0, -t, wd - 0.01f, h, t, 0.02f, "Trim");
            RBox("Rail", pivot, 0.11f, 0, -t, wd - 0.11f, 0.3f, t, 0.02f, "Trim");
            RBox("Rail", pivot, 0.11f, h - 0.11f, -t, wd - 0.11f, h, t, 0.02f, "Trim");
            Box("Glass", pivot, 0.11f, 0.3f, -0.012f, wd - 0.11f, h - 0.11f, 0.012f, "Glass");
            int cols = 2, rows = Mathf.Max(3, Mathf.RoundToInt((h - 0.41f) / 0.42f));
            for (int c = 1; c < cols; c++)
            {
                float x = 0.11f + (wd - 0.22f) * c / cols;
                NoCol(Box("Muntin", pivot, x - 0.02f, 0.3f, -0.03f, x + 0.02f, h - 0.11f, 0.03f, "Trim"));
            }
            for (int r = 1; r < rows; r++)
            {
                float yy = 0.3f + (h - 0.41f) * r / rows;
                NoCol(Box("Muntin", pivot, 0.11f, yy - 0.02f, -0.03f, wd - 0.11f, yy + 0.02f, 0.03f, "Trim"));
            }
        }
        else
        {
            string body = style == 2 ? "HotPink" : "White", panel = style == 2 ? "SoftPink" : "Trim";
            RBox("Leaf", pivot, 0.01f, 0, -t, wd - 0.01f, h, t, 0.03f, body);
            foreach (float s in new[] { -1f, 1f })
            {
                float z1 = s * t, z2 = s * (t + 0.025f);
                NoCol(RBox("Panel", pivot, 0.16f, 0.25f, Mathf.Min(z1, z2), wd - 0.16f, h * 0.42f, Mathf.Max(z1, z2), 0.01f, panel, false));
                NoCol(RBox("Panel", pivot, 0.16f, h * 0.5f, Mathf.Min(z1, z2), wd - 0.16f, h - 0.25f, Mathf.Max(z1, z2), 0.01f, panel, false));
            }
        }
        foreach (float s in new[] { -1f, 1f })
            NoCol(Cyl("Handle", pivot, wd - 0.14f, 0.95f, s * (t + 0.05f), 0.05f, 0.25f, "Gold"));
        var door = pivot.gameObject.AddComponent<AutoDoor>();
        door.openAngle = ang;
        door.checkPoint = centre;
        door.openDistance = dist;
        door.speed = 5f;
    }
}
