// Riri's Dream House - version 8
// File 4 of 4: outside of the house (like the Barbie Life in the Dreamhouse picture):
// ROUND tower with a cone roof, round portico with a balcony, arched loggia, round-top windows,
// hall with tall arched windows, garage with three doors and a round dormer,
// front yard with fountain and low pink wall, Sims-style pool with slide, bridge and hot tub behind the house.
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public static partial class DreamHouseBuilder
{
    // =====================================================================
    // WINDOWS AND MOULDINGS
    // =====================================================================

    // cornice on top of an outside wall, and a white base ONLY on the outside face (outSign = which side is outside).
    // gaps = (from, to) pairs where there is no base (doors). Version 8: before, the base was on both faces
    // and made a white step across the hall and around the rooms.
    static void TrimX(Transform p, float x1, float x2, float z, float h, float outSign, params float[] gaps)
    {
        NoCol(Box("Cornice", p, x1 - 0.1f, h - 0.4f, z - Ext / 2 - 0.14f, x2 + 0.1f, h, z + Ext / 2 + 0.14f, "Trim"));
        float f = z + outSign * Ext / 2;
        foreach (var seg in Pieces(x1, x2, gaps))
            NoCol(Box("Base", p, seg.x, 0, Mathf.Min(f, f + outSign * 0.06f), seg.y, 0.45f, Mathf.Max(f, f + outSign * 0.06f), "Trim"));
    }

    static void TrimZ(Transform p, float z1, float z2, float x, float h, float outSign, params float[] gaps)
    {
        NoCol(Box("Cornice", p, x - Ext / 2 - 0.14f, h - 0.4f, z1 - 0.1f, x + Ext / 2 + 0.14f, h, z2 + 0.1f, "Trim"));
        float f = x + outSign * Ext / 2;
        foreach (var seg in Pieces(z1, z2, gaps))
            NoCol(Box("Base", p, Mathf.Min(f, f + outSign * 0.06f), 0, seg.x, Mathf.Max(f, f + outSign * 0.06f), 0.45f, seg.y, "Trim"));
    }

    // the parts of [a, b] that are not inside one of the gaps
    static List<Vector2> Pieces(float a, float b, float[] gaps)
    {
        var res = new List<Vector2> { new Vector2(a, b) };
        for (int i = 0; i + 1 < gaps.Length; i += 2)
        {
            var next = new List<Vector2>();
            foreach (var r in res)
            {
                if (gaps[i] > r.x) next.Add(new Vector2(r.x, Mathf.Min(r.y, gaps[i])));
                if (gaps[i + 1] < r.y) next.Add(new Vector2(Mathf.Max(r.x, gaps[i + 1]), r.y));
            }
            res = next;
        }
        res.RemoveAll(v => v.y - v.x < 0.01f);
        return res;
    }

    // half circle (for fan lights over doors); flat side down, facing "outward"
    static GameObject HalfDisc(Transform p, string name, Vector3 centre, float R, Vector3 outward, string mat)
    {
        var mb = new MB();
        Vector3 side = Vector3.Cross(Vector3.up, outward).normalized;
        int N = 20;
        for (int i = 0; i < N; i++)
        {
            float a0 = Mathf.PI * i / N, a1 = Mathf.PI * (i + 1) / N;
            Vector3 p0 = centre + (side * Mathf.Cos(a0) + Vector3.up * Mathf.Sin(a0)) * R;
            Vector3 p1 = centre + (side * Mathf.Cos(a1) + Vector3.up * Mathf.Sin(a1)) * R;
            mb.Tri(centre, p0, p1, outward);
        }
        string key = NextKey("HalfDisc");
        return MeshObj(name, p, SaveMesh(mb.ToMesh(key), key), mat, 0, Vector3.zero, Vector3.one, Quaternion.identity);
    }

    static void FanLight(Transform p, Vector3 centre, float R, Vector3 outward)
    {
        HalfDisc(p, "FanFrame", centre + outward * 0.02f, R + 0.18f, outward, "Trim");
        HalfDisc(p, "FanGlass", centre + outward * 0.04f, R, outward, "Sky");
        Vector3 side = Vector3.Cross(Vector3.up, outward).normalized;
        for (int i = 1; i < 6; i++)
        {
            float a = Mathf.PI * i / 6f;
            NoCol(Beam(p, "FanBar", centre + outward * 0.06f, centre + outward * 0.06f + (side * Mathf.Cos(a) + Vector3.up * Mathf.Sin(a)) * R, 0.05f, "Trim"));
        }
        NoCol(Beam(p, "FanBase", centre + outward * 0.06f - side * (R + 0.18f), centre + outward * 0.06f + side * (R + 0.18f), 0.09f, "Trim"));
    }

    static void Column(Transform p, Vector3 basePos, float h, float r)
    {
        Lathe("Column", p, "Column_" + h.ToString("0.0"), new[] {
            new Vector2(0, 0), new Vector2(r * 1.5f, 0), new Vector2(r * 1.5f, 0.18f), new Vector2(r * 1.25f, 0.25f), new Vector2(r * 1.15f, 0.35f),
            new Vector2(r, 0.45f), new Vector2(r * 0.88f, h - 0.45f), new Vector2(r * 1.1f, h - 0.35f), new Vector2(r * 1.25f, h - 0.2f),
            new Vector2(r * 1.5f, h - 0.15f), new Vector2(r * 1.5f, h), new Vector2(0, h) }, basePos, Vector3.one, "Trim", true, 32);
    }


    // =====================================================================
    // ROUND SHAPES (new in version 7)
    // =====================================================================
    static Vector3 Dir(float deg) { float r = deg * Mathf.Deg2Rad; return new Vector3(Mathf.Cos(r), 0, Mathf.Sin(r)); }

    static bool AngleIn(float a, float from, float to)
    {
        a = Mathf.Repeat(a, 360f); from = Mathf.Repeat(from, 360f); to = Mathf.Repeat(to, 360f);
        return from <= to ? (a >= from && a <= to) : (a >= from || a <= to);
    }

    // a round wall (part of a tube) from y0 to y1, cut into "seg" slices. holes = (angleFrom, angleTo, yBottom, yTop).
    // The outside and inside get smooth normals, so the wall looks perfectly round.
    static void RoundWall(Transform p, string name, Vector3 c, float rIn, float rOut, float y0, float y1, List<Vector4> holes, string mat, bool collider, int seg = 72)
    {
        var mb = new MB();
        var pieces = new List<List<Vector2>>();
        for (int s = 0; s < seg; s++)
        {
            float am = 360f * (s + 0.5f) / seg;
            var segs = new List<Vector2> { new Vector2(y0, y1) };
            foreach (var hl in holes)
            {
                if (!AngleIn(am, hl.x, hl.y)) continue;
                var next = new List<Vector2>();
                foreach (var sg in segs)
                {
                    if (hl.z > sg.x) next.Add(new Vector2(sg.x, Mathf.Min(sg.y, hl.z)));
                    if (hl.w < sg.y) next.Add(new Vector2(Mathf.Max(sg.x, hl.w), sg.y));
                }
                segs = next;
            }
            segs.RemoveAll(v => v.y - v.x < 0.005f);
            pieces.Add(segs);
        }
        void SmoothQuad(Vector3 a, Vector3 b, Vector3 cc, Vector3 d, Vector3 na, Vector3 nb, Vector3 outDir)
        {
            // a,d use normal na; b,cc use normal nb
            Vector3 cr = Vector3.Cross(b - a, cc - a);
            int i = mb.v.Count;
            mb.v.Add(a); mb.v.Add(b); mb.v.Add(cc); mb.v.Add(d);
            mb.n.Add(na); mb.n.Add(nb); mb.n.Add(nb); mb.n.Add(na);
            mb.uv.Add(new Vector2(0, a.y)); mb.uv.Add(new Vector2(1, b.y)); mb.uv.Add(new Vector2(1, cc.y)); mb.uv.Add(new Vector2(0, d.y));
            if (Vector3.Dot(cr, outDir) >= 0) { mb.t.Add(i); mb.t.Add(i + 1); mb.t.Add(i + 2); mb.t.Add(i); mb.t.Add(i + 2); mb.t.Add(i + 3); }
            else { mb.t.Add(i); mb.t.Add(i + 2); mb.t.Add(i + 1); mb.t.Add(i); mb.t.Add(i + 3); mb.t.Add(i + 2); }
        }
        bool Same(List<Vector2> A, Vector2 v) { foreach (var x in A) if (Mathf.Abs(x.x - v.x) < 0.001f && Mathf.Abs(x.y - v.y) < 0.001f) return true; return false; }
        for (int s = 0; s < seg; s++)
        {
            float a0 = 360f * s / seg, a1 = 360f * (s + 1) / seg;
            Vector3 d0 = Dir(a0), d1 = Dir(a1), dm = Dir((a0 + a1) / 2f);
            foreach (var sg in pieces[s])
            {
                Vector3 b0 = Vector3.up * sg.x, t0 = Vector3.up * sg.y;
                Vector3 o0 = c + d0 * rOut, o1 = c + d1 * rOut, i0 = c + d0 * rIn, i1 = c + d1 * rIn;
                SmoothQuad(o0 + b0, o1 + b0, o1 + t0, o0 + t0, d0, d1, dm);
                SmoothQuad(i0 + b0, i1 + b0, i1 + t0, i0 + t0, -d0, -d1, -dm);
                mb.Quad(i0 + t0, i1 + t0, o1 + t0, o0 + t0, Vector3.up);
                mb.Quad(i0 + b0, i1 + b0, o1 + b0, o0 + b0, Vector3.down);
                Vector3 tan0 = new Vector3(-d0.z, 0, d0.x), tan1 = new Vector3(-d1.z, 0, d1.x);
                if (!Same(pieces[(s + seg - 1) % seg], sg)) mb.Quad(i0 + b0, o0 + b0, o0 + t0, i0 + t0, -tan0);
                if (!Same(pieces[(s + 1) % seg], sg)) mb.Quad(i1 + b0, o1 + b0, o1 + t0, i1 + t0, tan1);
            }
        }
        string key = NextKey(name);
        MeshObj(name, p, SaveMesh(mb.ToMesh(key), key), mat, collider ? 2 : 0, Vector3.zero, Vector3.one, Quaternion.identity);
    }

    // see-through half circle on top of a round-top window or door, with three white bars
    static void ArchGlass(Transform p, Vector3 centre, Vector3 outward, float R)
    {
        foreach (float sgn in new[] { -1f, 1f })
        {
            var hd = HalfDisc(p, "ArchGlass", centre + outward * 0.006f * sgn, R, outward * sgn, "Glass");
            hd.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        Vector3 side = Vector3.Cross(Vector3.up, outward).normalized;
        for (int i = 1; i < 4; i++)
        {
            float a = Mathf.PI * i / 4f;
            NoCol(Beam(p, "ArchBar", centre, centre + (side * Mathf.Cos(a) + Vector3.up * Mathf.Sin(a)) * R, 0.05f, "Trim"));
        }
    }

    // flat slab shaped like a slice of a circle (from angle a0 to a1), between heights y1 and y2
    static GameObject SectorSlab(Transform p, string name, Vector3 c, float R, float a0, float a1, float y1, float y2, string mat, bool collider)
    {
        var mb = new MB();
        int N = 40;
        for (int i = 0; i < N; i++)
        {
            Vector3 d0 = Dir(Mathf.Lerp(a0, a1, (float)i / N)), d1 = Dir(Mathf.Lerp(a0, a1, (float)(i + 1) / N));
            Vector3 lo = c + Vector3.up * y1, hi = c + Vector3.up * y2;
            mb.Tri(hi, hi + d0 * R, hi + d1 * R, Vector3.up);
            mb.Tri(lo, lo + d0 * R, lo + d1 * R, Vector3.down);
            mb.Quad(lo + d0 * R, lo + d1 * R, hi + d1 * R, hi + d0 * R, (d0 + d1));
        }
        Vector3 e0 = Dir(a0), e1 = Dir(a1);
        mb.Quad(c + Vector3.up * y1, c + e0 * R + Vector3.up * y1, c + e0 * R + Vector3.up * y2, c + Vector3.up * y2, new Vector3(e0.z, 0, -e0.x));
        mb.Quad(c + Vector3.up * y1, c + e1 * R + Vector3.up * y1, c + e1 * R + Vector3.up * y2, c + Vector3.up * y2, new Vector3(-e1.z, 0, e1.x));
        string key = NextKey(name);
        return MeshObj(name, p, SaveMesh(mb.ToMesh(key), key), mat, collider ? 2 : 0, Vector3.zero, Vector3.one, Quaternion.identity);
    }

    // curved railing (balusters every ~0.3 m, handrail pieces that you cannot walk through)
    static void ArcBalustrade(Transform p, Vector3 c, float r, float a0, float a1, float y, string rail = "HotPink", string bal = "White")
    {
        int n = Mathf.Max(2, Mathf.CeilToInt(Mathf.Abs(a1 - a0) * Mathf.Deg2Rad * r / 0.3f));
        Vector3 prev = Vector3.zero;
        for (int i = 0; i <= n; i++)
        {
            Vector3 pt = c + Dir(Mathf.Lerp(a0, a1, (float)i / n)) * r + Vector3.up * y;
            MeshObj("Baluster", p, BalusterMesh(), bal, 0, pt, Vector3.one, Quaternion.identity);
            Vector3 top = pt + Vector3.up * 0.99f;
            if (i > 0) Beam(p, "Handrail", prev, top, 0.12f, rail);
            prev = top;
        }
    }

    // half of a cylinder lying along x (round top of a dormer)
    static void HalfCylinderX(Transform p, string name, float x1, float x2, float yc, float zc, float R, string mat)
    {
        var mb = new MB();
        int N = 18;
        for (int i = 0; i < N; i++)
        {
            float a0 = Mathf.PI * i / N, a1 = Mathf.PI * (i + 1) / N;
            Vector3 p0 = new Vector3(0, yc + R * Mathf.Sin(a0), zc + R * Mathf.Cos(a0)), p1 = new Vector3(0, yc + R * Mathf.Sin(a1), zc + R * Mathf.Cos(a1));
            Vector3 o = new Vector3(0, Mathf.Sin((a0 + a1) / 2f), Mathf.Cos((a0 + a1) / 2f));
            mb.Quad(p0 + Vector3.right * x1, p1 + Vector3.right * x1, p1 + Vector3.right * x2, p0 + Vector3.right * x2, o);
        }
        string key = NextKey(name);
        MeshObj(name, p, SaveMesh(mb.ToMesh(key), key), mat, 0, Vector3.zero, Vector3.one, Quaternion.identity);
    }

    // flat shape from any outline (points in x,z), cut into triangles by "ear clipping"
    static List<int> EarClip(List<Vector2> P)
    {
        var idx = new List<int>(); for (int i = 0; i < P.Count; i++) idx.Add(i);
        float area = 0; for (int i = 0; i < P.Count; i++) { var a = P[i]; var b = P[(i + 1) % P.Count]; area += a.x * b.y - b.x * a.y; }
        bool ccw = area > 0;
        var tris = new List<int>();
        int guard = 0;
        while (idx.Count > 3 && guard++ < 2000)
        {
            bool found = false;
            for (int i = 0; i < idx.Count; i++)
            {
                int i0 = idx[(i + idx.Count - 1) % idx.Count], i1 = idx[i], i2 = idx[(i + 1) % idx.Count];
                Vector2 a = P[i0], b = P[i1], cc = P[i2];
                float cr = (b.x - a.x) * (cc.y - a.y) - (b.y - a.y) * (cc.x - a.x);
                if (ccw ? cr <= 1e-6f : cr >= -1e-6f) continue;
                bool inside = false;
                foreach (int j in idx)
                {
                    if (j == i0 || j == i1 || j == i2) continue;
                    if (InTri(P[j], a, b, cc)) { inside = true; break; }
                }
                if (inside) continue;
                tris.Add(i0); tris.Add(i1); tris.Add(i2); idx.RemoveAt(i); found = true; break;
            }
            if (!found) break;
        }
        if (idx.Count == 3) tris.AddRange(idx);
        return tris;
    }

    static bool InTri(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
    {
        float d1 = (p.x - b.x) * (a.y - b.y) - (a.x - b.x) * (p.y - b.y);
        float d2 = (p.x - c.x) * (b.y - c.y) - (b.x - c.x) * (p.y - c.y);
        float d3 = (p.x - a.x) * (c.y - a.y) - (c.x - a.x) * (p.y - a.y);
        bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
        return !(neg && pos);
    }

    static GameObject FlatShape(Transform p, string name, List<Vector2> P, float y, string mat)
    {
        var mb = new MB();
        var tr = EarClip(P);
        for (int i = 0; i + 2 < tr.Count; i += 3)
            mb.Tri(new Vector3(P[tr[i]].x, y, P[tr[i]].y), new Vector3(P[tr[i + 1]].x, y, P[tr[i + 1]].y), new Vector3(P[tr[i + 2]].x, y, P[tr[i + 2]].y), Vector3.up);
        string key = NextKey(name);
        return MeshObj(name, p, SaveMesh(mb.ToMesh(key), key), mat, 0, Vector3.zero, Vector3.one, Quaternion.identity);
    }

    // small arched window painted on the outside of the round tower (above the roofs)
    static void TowerWindow(Transform p, float ang, float y1, float y2)
    {
        Vector3 d = Dir(ang);
        var w = Local(p, "TowerUpperWindow", TowerC + d * (TowerROut + 0.01f), 0f);
        w.localRotation = Quaternion.LookRotation(d);
        float hw = 0.36f;
        NoCol(Box("Frame", w, -hw - 0.12f, y1 - 0.12f, 0, hw + 0.12f, y2, 0.05f, "Trim"));
        NoCol(Box("Glass", w, -hw, y1, 0.05f, hw, y2, 0.07f, "Sky"));
        NoCol(Box("Bar", w, -0.025f, y1, 0.07f, 0.025f, y2, 0.09f, "Trim"));
        HalfDisc(w, "ArchFrame", new Vector3(0, y2, 0.03f), hw + 0.12f, Vector3.forward, "Trim");
        HalfDisc(w, "ArchGlass", new Vector3(0, y2, 0.06f), hw, Vector3.forward, "Sky");
        NoCol(RBox("Sill", w, -hw - 0.2f, y1 - 0.22f, 0, hw + 0.2f, y1 - 0.1f, 0.18f, 0.02f, "Trim", false));
    }

    static void RoundTable(Transform p, Vector3 pos, string chairMat, bool umbrella)
    {
        var disc = new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) };
        Lathe("RoundTableTop", p, "UnitDisc", disc, pos + Vector3.up * 0.74f, new Vector3(0.65f, 0.04f, 0.65f), "White", true, 40);
        NoCol(Cyl("RoundTableLeg", p, pos.x, 0, pos.z, 0.1f, 0.74f, "Gold"));
        Chair(p, pos + new Vector3(0, 0, -0.95f), 0f, chairMat);
        Chair(p, pos + new Vector3(0, 0, 0.95f), 180f, chairMat);
        Chair(p, pos + new Vector3(-0.95f, 0, 0), 90f, chairMat);
        Chair(p, pos + new Vector3(0.95f, 0, 0), -90f, chairMat);
        if (umbrella) Umbrella(p, pos);
    }

    // =====================================================================
    // ROUND TOWER, GARAGE, CUPOLAS
    // =====================================================================
    static void Cupola(Transform p, Vector3 basePos, float r)
    {
        var c = Group("Cupola", p);
        Lathe("CupolaBody", c, "CupolaBody", new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1.4f), new Vector2(0, 1.4f) }, basePos, new Vector3(r, 1, r), "PinkWall", false, 8);
        Lathe("CupolaRing", c, "CupolaRing", new[] { new Vector2(0, 0), new Vector2(1.15f, 0), new Vector2(1.15f, 0.18f), new Vector2(0, 0.18f) }, basePos + Vector3.up * 1.4f, new Vector3(r, 1, r), "Trim", false, 8);
        Lathe("CupolaRoof", c, "CupolaRoof", new[] { new Vector2(0, 0), new Vector2(1.3f, 0), new Vector2(0.15f, 1.6f), new Vector2(0, 1.7f) }, basePos + Vector3.up * 1.58f, new Vector3(r, 1, r), "Roof", false, 8);
        for (int i = 0; i < 8; i++)
        {
            float a = (i + 0.5f) * Mathf.PI * 2f / 8f;
            Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            var w = NoCol(Prim(PrimitiveType.Cube, "CupolaWindow", c, basePos + d * r * 0.93f + Vector3.up * 0.75f, new Vector3(0.3f * r, 0.75f, 0.05f), "Sky"));
            w.transform.localRotation = Quaternion.LookRotation(d);
        }
        Finial(c, basePos + Vector3.up * 3.25f, 0.8f);
    }

    static void Finial(Transform p, Vector3 pos, float s)
    {
        NoCol(Lathe("Finial", p, "Finial", new[] { new Vector2(0, 0), new Vector2(0.08f, 0), new Vector2(0.05f, 0.3f), new Vector2(0.12f, 0.42f), new Vector2(0.03f, 0.6f), new Vector2(0.02f, 0.9f), new Vector2(0, 0.95f) }, pos, Vector3.one * s, "Gold", false, 12));
    }


    // =====================================================================
    // ROOFS (hip roofs with tile texture, made from triangles in code)
    // =====================================================================

    static void HipRoof(Transform parent, string name, float x1, float z1, float x2, float z2, float y, float h, float o, bool fascia = true)
    {
        if (x2 - x1 < 0.01f) return;
        float bx1 = x1 - o, bx2 = x2 + o, bz1 = z1 - o, bz2 = z2 + o;
        float X = bx2 - bx1, Z = bz2 - bz1;
        Vector3 A = new Vector3(bx1, y, bz1), B = new Vector3(bx2, y, bz1), C = new Vector3(bx2, y, bz2), D = new Vector3(bx1, y, bz2);
        Vector3 R1, R2;
        if (X >= Z) { float zc = (bz1 + bz2) / 2; R1 = new Vector3(bx1 + Z / 2, y + h, zc); R2 = new Vector3(bx2 - Z / 2, y + h, zc); }
        else { float xc = (bx1 + bx2) / 2; R1 = new Vector3(xc, y + h, bz1 + X / 2); R2 = new Vector3(xc, y + h, bz2 - X / 2); }
        Vector3 centre = new Vector3((bx1 + bx2) / 2, y, (bz1 + bz2) / 2);
        var mb = new MB();
        void T(Vector3 a, Vector3 b, Vector3 c) { mb.Tri(a, b, c, (a + b + c) / 3f - centre + Vector3.up * 0.01f); }
        if (X >= Z) { T(A, R1, R2); T(A, R2, B); T(C, R2, R1); T(C, R1, D); T(D, R1, A); T(B, R2, C); }
        else { T(A, R1, D); T(D, R1, R2); T(B, C, R2); T(B, R2, R1); T(A, B, R1); T(C, D, R2); }
        // texture coordinates: rows of tiles follow the eaves on every side of the roof
        for (int i = 0; i + 2 < mb.v.Count; i += 3)
        {
            Vector3 n = mb.n[i]; Vector3 hz = new Vector3(n.x, 0, n.z).normalized;
            Vector3 along = new Vector3(-hz.z, 0, hz.x);
            for (int k = 0; k < 3; k++)
            {
                Vector3 pnt = mb.v[i + k];
                mb.uv[i + k] = new Vector2(Vector3.Dot(pnt, along) / 2.4f, pnt.y / 1.2f - Vector3.Dot(pnt, hz) / 2.4f);
            }
        }
        string key = NextKey(name);
        MeshObj(name, parent, SaveMesh(mb.ToMesh(key), key), "RoofTex", 0, Vector3.zero, Vector3.one, Quaternion.identity);
        // white fascia board around the eaves (not for roofs that touch each other: it would cut through rooms)
        if (!fascia) return;
        NoCol(Box("Fascia", parent, bx1, y - 0.25f, bz1 - 0.05f, bx2, y, bz1 + 0.05f, "Trim"));
        NoCol(Box("Fascia", parent, bx1, y - 0.25f, bz2 - 0.05f, bx2, y, bz2 + 0.05f, "Trim"));
        NoCol(Box("Fascia", parent, bx1 - 0.05f, y - 0.25f, bz1, bx1 + 0.05f, y, bz2, "Trim"));
        NoCol(Box("Fascia", parent, bx2 - 0.05f, y - 0.25f, bz1, bx2 + 0.05f, y, bz2, "Trim"));
        NoCol(Box("Soffit", parent, bx1, y - 0.06f, bz1, bx2, y - 0.02f, bz2, "Trim"));
    }

    // =====================================================================
    // FRONT YARD
    // =====================================================================

    static void Topiary(Transform p, Vector3 pos)
    {
        Lathe("TopiaryPot", p, "Pot", new[] { new Vector2(0, 0), new Vector2(0.17f, 0), new Vector2(0.27f, 0.4f), new Vector2(0.3f, 0.48f), new Vector2(0.3f, 0.52f), new Vector2(0.25f, 0.52f), new Vector2(0, 0.5f) }, pos, Vector3.one * 1.1f, "White");
        NoCol(Cyl("TopiaryStem", p, pos.x, 0.5f, pos.z, 0.06f, 0.9f, "Trunk"));
        NoCol(Prim(PrimitiveType.Sphere, "TopiaryBall", p, pos + Vector3.up * 1.0f, Vector3.one * 0.5f, "Plant"));
        NoCol(Prim(PrimitiveType.Sphere, "TopiaryBall", p, pos + Vector3.up * 1.6f, Vector3.one * 0.75f, "Plant"));
    }

    static void FlowerBed(Transform p, float x1, float x2, float z1, float z2)
    {
        NoCol(RBox("Bed", p, x1, -0.1f, z1, x2, 0.15f, z2, 0.05f, "Soil", false));
        string[] f = { "Flower1", "Flower2", "Flower3", "Flower1" };
        int i = 0;
        for (float x = x1 + 0.2f; x < x2 - 0.1f; x += 0.38f)
            for (float z = z1 + 0.2f; z < z2 - 0.1f; z += 0.38f)
            {
                NoCol(Prim(PrimitiveType.Sphere, "Leaves", p, new Vector3(x, 0.2f, z), new Vector3(0.36f, 0.22f, 0.36f), "Plant"));
                NoCol(Prim(PrimitiveType.Sphere, "Flower", p, new Vector3(x + 0.05f, 0.33f, z - 0.04f), Vector3.one * 0.16f, f[i++ % f.Length]));
            }
    }

    static void Palm(Transform parent, string name, Vector3 basePos, float height)
    {
        var p = Group(name, parent);
        int seg = 7; float segH = height / seg;
        Vector3 pos = basePos;
        for (int i = 0; i < seg; i++)
        {
            Vector3 next = pos + new Vector3(0.14f, segH, 0.06f);
            NoCol(Lathe("Trunk", p, "PalmTrunk", new[] { new Vector2(0, 0), new Vector2(0.2f, 0), new Vector2(0.24f, 0.15f), new Vector2(0.17f, 1f), new Vector2(0, 1f) }, pos, new Vector3(1f - i * 0.06f, segH, 1f - i * 0.06f), "Trunk", false, 12));
            pos = next;
        }
        var col = p.gameObject.AddComponent<CapsuleCollider>();
        col.center = basePos + Vector3.up * height / 2f; col.radius = 0.25f; col.height = height;
        for (int i = 0; i < 9; i++)
        {
            Quaternion r = Quaternion.Euler(0, i * 40f, 0) * Quaternion.Euler(25f + (i % 2) * 15f, 0, 0);
            var leaf = NoCol(Prim(PrimitiveType.Sphere, "Leaf", p, pos + r * new Vector3(0, 0, 1.5f), new Vector3(0.7f, 0.06f, 3.2f), i % 2 == 0 ? "Plant" : "Plant2"));
            leaf.transform.localRotation = r;
        }
        NoCol(Prim(PrimitiveType.Sphere, "Coconuts", p, pos + Vector3.down * 0.25f, Vector3.one * 0.45f, "Trunk"));
    }

    // =====================================================================
    // BACK YARD: terracotta terrace, pool with a pink slide, loungers and umbrellas
    // =====================================================================

    // sun lounger: white frame on gold legs, a soft cushion in two parts (flat seat + tilted back),
    // a round pillow at the top and a rolled towel at the foot. Long side along z, the head end at +z.
    static void Lounger(Transform p, Vector3 pos, string mat)
    {
        var lo = Local(p, "Lounger", pos, 0f);
        string frame = mat == "White" ? "SoftPink" : "White";
        foreach (var lx in new[] { -0.33f, 0.33f }) foreach (var lz in new[] { -0.92f, 0.38f })
            NoCol(Cyl("Leg", lo, lx, 0f, lz, 0.045f, 0.24f, "Gold"));
        RBox("LoungerFrame", lo, -0.38f, 0.22f, -1.0f, 0.38f, 0.29f, 0.45f, 0.03f, frame);
        RBox("SeatCushion", lo, -0.34f, 0.29f, -0.97f, 0.34f, 0.39f, 0.43f, 0.05f, mat, false);
        // back rest: hinged at the end of the seat, tilted 35 degrees up
        Quaternion tilt = Quaternion.Euler(-35f, 0f, 0f);
        Vector3 hinge = new Vector3(0f, 0.3f, 0.43f), along = tilt * Vector3.forward, up = tilt * Vector3.up;
        MeshObj("BackFrame", lo, RoundedBoxMesh(new Vector3(0.76f, 0.07f, 0.8f), 0.03f), frame, 1, hinge + along * 0.4f, Vector3.one, tilt);
        MeshObj("BackCushion", lo, RoundedBoxMesh(new Vector3(0.68f, 0.1f, 0.74f), 0.045f), mat, 0, hinge + along * 0.39f + up * 0.08f, Vector3.one, tilt);
        MeshObj("Pillow", lo, RoundedBoxMesh(new Vector3(0.5f, 0.09f, 0.2f), 0.045f), "White", 0, hinge + along * 0.66f + up * 0.17f, Vector3.one, tilt);
        // rolled towel across the foot end
        var towel = NoCol(Cyl("TowelRoll", lo, 0f, 0f, 0f, 0.12f, 0.6f, mat == "HotPink" ? "White" : "HotPink")).transform;
        towel.localPosition = new Vector3(0f, 0.45f, -0.8f); towel.localRotation = Quaternion.Euler(0f, 0f, 90f);
    }

    static void Umbrella(Transform p, Vector3 pos)
    {
        Cyl("UmbrellaPole", p, pos.x, 0, pos.z, 0.07f, 2.6f, "White");
        NoCol(Lathe("UmbrellaTop", p, "Umbrella", new[] { new Vector2(0, 0.45f), new Vector2(1.7f, -0.05f), new Vector2(1.7f, 0f), new Vector2(0, 0.5f) }, new Vector3(pos.x, 2.4f, pos.z), Vector3.one, "SoftPink", false, 10));
        NoCol(Prim(PrimitiveType.Sphere, "UmbrellaTip", p, new Vector3(pos.x, 2.95f, pos.z), Vector3.one * 0.12f, "Gold"));
    }

    // =====================================================================
    // SIDE PATIO (left of the living room): grill, table, loungers
    // =====================================================================

    // =====================================================================
    // WINDOW: white frame, arched top, mullions, flower box.
    // real = true: the wall has an opening behind it, with see-through glass and a frame inside too.
    // =====================================================================
    static void ArchWindow(Transform p, Vector3 wallPoint, Vector3 outward, float sill, float w, float h, bool real)
    {
        var win = new GameObject("Window").transform;
        win.SetParent(p, false); win.localPosition = wallPoint; win.localRotation = Quaternion.LookRotation(outward);
        // local axes: x along the wall, y up, z out of the wall (outer face at z = 0, inner face at z = -Ext)
        Mesh disc = LatheMesh("Disc", new[] { new Vector2(0, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 1f), new Vector2(0, 1f) }, 36);
        Quaternion flat = Quaternion.Euler(90f, 0, 0);
        float f = 0.12f;
        void FrameAt(float z1, float z2, string n)
        {
            NoCol(Box(n, win, -w / 2 - f, sill - 0.05f, z1, -w / 2, sill + h, z2, "Trim"));
            NoCol(Box(n, win, w / 2, sill - 0.05f, z1, w / 2 + f, sill + h, z2, "Trim"));
            NoCol(Box(n, win, -w / 2 - f, sill + h - 0.02f, z1, w / 2 + f, sill + h + 0.08f, z2, "Trim"));
            NoCol(Box(n, win, -w / 2 - f, sill - 0.08f, z1, w / 2 + f, sill, z2, "Trim"));
        }
        FrameAt(0, 0.07f, "Frame");
        if (!real)
        {
            MeshObj("ArchFrame", win, disc, "Trim", 0, new Vector3(0, sill + h, 0), new Vector3(w + 0.24f, 0.07f, w + 0.24f), flat);
            MeshObj("ArchGlass", win, disc, "Sky", 0, new Vector3(0, sill + h, 0.02f), new Vector3(w, 0.07f, w), flat);
        }
        if (real)
        {
            // the wall has a round opening on top (see WallY), so the top half circle is see-through glass too
            ArchGlass(win, new Vector3(0, sill + h, -Ext / 2), Vector3.forward, w / 2);
            var glass = Box("Glass", win, -w / 2, sill, -Ext / 2 - 0.01f, w / 2, sill + h, -Ext / 2 + 0.01f, "Glass");
            glass.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            FrameAt(-Ext - 0.06f, -Ext, "InnerFrame");
            NoCol(RBox("InnerSill", win, -w / 2 - 0.15f, sill - 0.06f, -Ext - 0.2f, w / 2 + 0.15f, sill, -Ext + 0.01f, 0.02f, "Trim", false));
            // reveals: the inside of the opening
            NoCol(Box("Reveal", win, -w / 2 - 0.01f, sill, -Ext, -w / 2, sill + h, 0, "Trim"));
            NoCol(Box("Reveal", win, w / 2, sill, -Ext, w / 2 + 0.01f, sill + h, 0, "Trim"));
        }
        else NoCol(Box("Glass", win, -w / 2, sill, 0.07f, w / 2, sill + h, 0.09f, "Sky"));
        // cross bars
        NoCol(Box("Mullion", win, -0.025f, sill, -Ext / 2 - 0.03f, 0.025f, sill + h, -Ext / 2 + 0.03f, "Trim"));
        int rows = Mathf.Max(1, Mathf.RoundToInt(h / 1.0f));
        for (int i = 1; i < rows; i++)
            NoCol(Box("Transom", win, -w / 2, sill + h * i / rows - 0.025f, -Ext / 2 - 0.03f, w / 2, sill + h * i / rows + 0.025f, -Ext / 2 + 0.03f, "Trim"));
        NoCol(RBox("Sill", win, -w / 2 - 0.22f, sill - 0.16f, 0, w / 2 + 0.22f, sill - 0.04f, 0.2f, 0.03f, "Trim", false));
        NoCol(RBox("Keystone", win, -0.12f, sill + h + w / 2f - 0.02f, 0, 0.12f, sill + h + w / 2f + 0.3f, 0.12f, 0.02f, "Trim", false));
        if (h < 4f && sill > 0.5f)
        {
            NoCol(RBox("FlowerBox", win, -w / 2 - 0.1f, sill - 0.45f, 0.02f, w / 2 + 0.1f, sill - 0.16f, 0.3f, 0.03f, "HotPink", false));
            for (int i = 0; i < 5; i++)
                NoCol(Prim(PrimitiveType.Sphere, "Flower", win, new Vector3(-w / 2 + w * (i + 0.5f) / 5f, sill - 0.12f, 0.16f), Vector3.one * 0.2f, i % 2 == 0 ? "Flower1" : "Flower2"));
        }
    }

    // =====================================================================
    // EXTERIOR OF THE HOUSE
    // =====================================================================
    static void BuildExterior()
    {
        var g = Group("Exterior");
        float o = Ext / 2f;
        // cornices on top of the walls and white bases
        TrimX(g, 0, 38, 24, LobbyH, 1f, 14.86f, 17.14f); TrimZ(g, 0, 24, 0, LobbyH, -1f, 4.86f, 8.14f); TrimZ(g, 0, 24, 38, LobbyH, 1f);
        TrimX(g, 0, 9, 0, LobbyH, -1f);
        TrimX(g, 9, 23, LobbyZ0, LobbyH, -1f, LobbyCX - 1.45f, LobbyCX + 1.45f);
        TrimZ(g, LobbyZ0, 0, 9, LobbyH, -1f); TrimZ(g, LobbyZ0, 0, 23, LobbyH, 1f);
        NoCol(Box("Cornice", g, 28.4f, LobbyH - 0.4f, -o - 0.14f, 38.1f, LobbyH, o + 0.14f, "Trim"));
        NoCol(Box("Base", g, 28.5f, 0, -o - 0.06f, 33.5f, 0.45f, -o, "Trim"));
        // ROUND TOWER: white rings (base, two bands, cornice), the tall front window and small windows above the roofs
        var tw = Group("RoundTower", g);
        var winHole = new Vector4(257f, 283f, 0.8f, 11.9f);
        var doorUp = new Vector4(150f, 210f, FloorY - 0.3f, FloorY + 2.6f);
        RoundWall(tw, "TowerBase", TowerC, TowerROut - 0.02f, TowerROut + 0.1f, 0, 0.45f, new List<Vector4> { new Vector4(150f, 210f, -1f, 3.5f) }, "Trim", false);
        RoundWall(tw, "TowerBand", TowerC, TowerROut - 0.02f, TowerROut + 0.08f, FloorY - 0.15f, FloorY + 0.12f, new List<Vector4> { winHole, doorUp }, "Trim", false);
        RoundWall(tw, "TowerBand", TowerC, TowerROut - 0.02f, TowerROut + 0.08f, LobbyH - 0.15f, LobbyH + 0.12f, new List<Vector4> { winHole }, "Trim", false);
        RoundWall(tw, "TowerCornice", TowerC, TowerROut - 0.02f, TowerROut + 0.22f, TowerH - 0.45f, TowerH, new List<Vector4>(), "Trim", false);
        RoundWall(tw, "TowerCornice2", TowerC, TowerROut - 0.02f, TowerROut + 0.12f, TowerH - 0.75f, TowerH - 0.45f, new List<Vector4>(), "Trim", false);
        {
            float wx = TowerC.x, zo = TowerC.z - TowerROut;           // front of the round wall
            var gl = Box("TowerGlass", tw, wx - 0.46f, 1.0f, TowerC.z - 2.61f, wx + 0.46f, 11.0f, TowerC.z - 2.59f, "Glass");
            gl.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            NoCol(Box("TowerMullion", tw, wx - 0.025f, 1.0f, TowerC.z - 2.65f, wx + 0.025f, 11.0f, TowerC.z - 2.55f, "Trim"));
            for (float yy = 2.25f; yy < 11f; yy += 1.25f)
                NoCol(Box("TowerTransom", tw, wx - 0.46f, yy - 0.025f, TowerC.z - 2.65f, wx + 0.46f, yy + 0.025f, TowerC.z - 2.55f, "Trim"));
            foreach (float a in new[] { 259.5f, 280.5f })
            {
                Vector3 e = TowerC + Dir(a) * (TowerROut + 0.04f);
                NoCol(Beam(tw, "TowerWinFrame", e + Vector3.up * 0.9f, e + Vector3.up * 11.0f, 0.14f, "Trim"));
            }
            NoCol(RBox("TowerSill", tw, wx - 0.65f, 0.82f, zo - 0.25f, wx + 0.65f, 0.98f, zo + 0.15f, 0.03f, "Trim", false));
            HalfDisc(tw, "TowerArchFrame", new Vector3(wx, 11.0f, zo - 0.06f), 0.66f, Vector3.back, "Trim");
            HalfDisc(tw, "TowerArchGlass", new Vector3(wx, 11.0f, zo - 0.08f), 0.48f, Vector3.back, "Sky");
            NoCol(RBox("TowerKeystone", tw, wx - 0.13f, 11.55f, zo - 0.2f, wx + 0.13f, 11.95f, zo, 0.02f, "Trim", false));
            NoCol(Prim(PrimitiveType.Sphere, "TowerHeart", tw, new Vector3(wx, 12.6f, zo - 0.08f), new Vector3(0.5f, 0.5f, 0.08f), "HotPink"));
        }
        foreach (float a in new[] { 0f, 90f, 180f, 225f, 315f }) TowerWindow(tw, a, 9.9f, 11.5f);
        // white band between the floors
        NoCol(Box("Band_Front", g, -0.1f, FloorY - 0.15f, -o - 0.12f, 9, FloorY + 0.12f, -o, "Trim"));
        NoCol(Box("Band_LobbyFront", g, 9 - o - 0.12f, FloorY - 0.15f, LobbyZ0 - o - 0.12f, 23 + o + 0.12f, FloorY + 0.12f, LobbyZ0 - o, "Trim"));
        NoCol(Box("Band_LobbySide", g, 9 - o - 0.12f, FloorY - 0.15f, LobbyZ0 - o, 9 - o, FloorY + 0.12f, 0, "Trim"));
        NoCol(Box("Band_LobbySide", g, 23 + o, FloorY - 0.15f, LobbyZ0 - o, 23 + o + 0.12f, FloorY + 0.12f, 0, "Trim"));
        NoCol(Box("Band_FrontR", g, 28.5f, FloorY - 0.15f, -o - 0.12f, 38.1f, FloorY + 0.12f, -o, "Trim"));
        NoCol(Box("Band_Back", g, -0.1f, FloorY - 0.15f, 24 + o, 38.1f, FloorY + 0.12f, 24 + o + 0.12f, "Trim"));
        NoCol(Box("Band_Left", g, -o - 0.12f, FloorY - 0.15f, -0.1f, -o, FloorY + 0.12f, 24.1f, "Trim"));
        NoCol(Box("Band_Right", g, 38 + o, FloorY - 0.15f, -0.1f, 38 + o + 0.12f, FloorY + 0.12f, 24.1f, "Trim"));
        // corner stones, only on the outside faces of the corners (sx, sz = which way is outside)
        var corners = new List<Vector4> { new Vector4(0, 0, -1, -1), new Vector4(38, 0, 1, -1), new Vector4(0, 24, -1, 1), new Vector4(38, 24, 1, 1),
                                          new Vector4(9, LobbyZ0, -1, -1), new Vector4(23, LobbyZ0, 1, -1) };
        for (int ci = 0; ci < corners.Count; ci++)
        {
            var cp = corners[ci];
            float top = LobbyH;
            float cx = cp.x + cp.z * o, cz = cp.y + cp.w * o;   // outer corner point
            for (float y = 0.6f; y + 0.4f < top - 0.45f; y += 0.75f)
            {
                float ww = Mathf.RoundToInt(y / 0.75f) % 2 == 0 ? 0.7f : 0.45f;
                if (!(ci == 1 && y < FloorY)) NoCol(Box("Quoin", g, cx - cp.z * ww, y, cz, cx + cp.z * 0.06f, y + 0.4f, cz + cp.w * 0.06f, "Trim"));
                NoCol(Box("Quoin", g, cx, y, cz - cp.w * ww, cx + cp.z * 0.06f, y + 0.4f, cz + cp.w * 0.06f, "Trim"));
            }
        }
        // all windows from the list (the walls already have the openings)
        foreach (var wn in wins)
        {
            Vector3 wp = wn.alongX ? new Vector3(wn.u, 0, wn.w + wn.outSign * o) : new Vector3(wn.w + wn.outSign * o, 0, wn.u);
            Vector3 outv = wn.alongX ? new Vector3(0, 0, wn.outSign) : new Vector3(wn.outSign, 0, 0);
            ArchWindow(g, wp, outv, wn.sill, wn.width, wn.h, true);
        }
        // grand entrance: frame and a half-round fan light ABOVE the door
        float lz0 = LobbyZ0;
        NoCol(Box("DoorJamb_L", g, LobbyCX - 1.6f, 0, lz0 - o - 0.14f, LobbyCX - 1.3f, 3.35f, lz0 - o + 0.02f, "Trim"));
        NoCol(Box("DoorJamb_R", g, LobbyCX + 1.3f, 0, lz0 - o - 0.14f, LobbyCX + 1.6f, 3.35f, lz0 - o + 0.02f, "Trim"));
        FanLight(g, new Vector3(LobbyCX, 3.3f, lz0 - o - 0.02f), 0.85f, Vector3.back);

        // ROUND portico: half circle on columns, with a round balcony on top (the French door upstairs opens onto it)
        var por = Group("Portico", g);
        Vector3 pc = new Vector3(LobbyCX, 0, lz0 - o);
        float PR = 3.6f;
        SectorSlab(por, "PorticoStep", pc, PR + 0.55f, 180f, 360f, 0f, 0.08f, "Trim", true);
        SectorSlab(por, "PorticoFloor", pc, PR, 180f, 360f, 0.08f, 0.16f, "MarbleTex", true);
        foreach (float a in new[] { 200f, 232f, 308f, 340f }) Column(por, pc + Dir(a) * (PR - 0.45f) + Vector3.up * 0.16f, 4.24f, 0.22f);
        SectorSlab(por, "PorticoTop", pc, PR, 180f, 360f, 4.4f, 4.7f, "Trim", true);
        SectorSlab(por, "PorticoCornice", pc, PR + 0.12f, 180f, 360f, 4.4f, 4.52f, "Trim", false);
        SectorSlab(por, "BalconyFloor", pc, PR - 0.05f, 180f, 360f, 4.7f, 4.71f, "MarbleTex", false);
        ArcBalustrade(por, pc, PR - 0.15f, 181f, 359f, 4.7f);
        for (int i = 0; i < 2; i++)
        {
            float x = LobbyCX + (i == 0 ? -1.6f : 1.6f);
            NoCol(Prim(PrimitiveType.Sphere, "PorticoLantern", por, new Vector3(x, 3.6f, lz0 - 1.6f), Vector3.one * 0.3f, "Bulb"));
            NoCol(Box("LanternChain", por, x - 0.015f, 3.75f, lz0 - 1.615f, x + 0.015f, 4.4f, lz0 - 1.585f, "Gold"));
        }
        Topiary(por, new Vector3(LobbyCX - 1.9f, 0.16f, lz0 - 0.8f)); Topiary(por, new Vector3(LobbyCX + 1.9f, 0.16f, lz0 - 0.8f));
        FanLight(g, new Vector3(LobbyCX, FloorY + 2.6f, lz0 - o - 0.025f), 1.0f, Vector3.back);
        FanLight(g, new Vector3(4.5f, FloorY + 2.6f, -o - 0.025f), 1.0f, Vector3.back);

        // LOGGIA in front of the living room: white columns, drapes and a sofa corner (see DreamHousePool.cs)
        BuildLoggia(g, o);

        // long balcony along the back, on slim columns (looks onto the pool)
        var back = Group("BackBalcony", g);
        Box("BackBalconySlab", back, 9f, FloorY - 0.25f, 24 + o, 37f, FloorY, 25.9f, "Trim");
        BalustradeX(back, 9f, 37f, 25.83f, FloorY);
        BalustradeZ(back, 24 + o, 25.83f, 9.07f, FloorY);
        BalustradeZ(back, 24 + o, 25.83f, 36.93f, FloorY);
        foreach (float x in new[] { 9.4f, 13f, 19f, 23f, 27f, 31f, 36.6f }) Column(back, new Vector3(x, 0, 25.55f), FloorY - 0.25f, 0.14f);
    }

    // =====================================================================
    // HALL AND THE THREE GARAGES (in front, on the right, like in Riri's plan)
    // =====================================================================
    static void Car(Transform p, Vector3 pos, float rotY, string mat)
    {
        var c = Local(p, "PinkCar", pos, rotY);
        RBox("Body", c, -0.9f, 0.35f, -2.1f, 0.9f, 0.95f, 2.1f, 0.25f, mat);
        RBox("Cabin", c, -0.8f, 0.9f, -0.9f, 0.8f, 1.35f, 0.6f, 0.2f, "White", false);
        NoCol(Box("Windscreen", c, -0.7f, 0.95f, 0.55f, 0.7f, 1.3f, 0.62f, "Glass"));
        foreach (var x in new[] { -0.85f, 0.85f })
            foreach (var z in new[] { -1.35f, 1.35f })
                NoCol(Lathe("Wheel", c, "Wheel", new[] { new Vector2(0, 0), new Vector2(0.36f, 0), new Vector2(0.36f, 0.22f), new Vector2(0, 0.22f) }, new Vector3(x > 0 ? x + 0.1f : x + 0.12f, 0.36f, z), Vector3.one, "Dark", false, 20)).transform.localRotation = Quaternion.Euler(0, 0, 90f);
        foreach (var x in new[] { -0.6f, 0.6f })
        {
            NoCol(Prim(PrimitiveType.Sphere, "Headlight", c, new Vector3(x, 0.7f, 2.08f), Vector3.one * 0.22f, "Bulb"));
        }
    }

    static void BuildGarageAndHall()
    {
        var g = Group("HallAndGarages");
        float o = Ext / 2f;
        // ----- hall (corridor from the house to the garages) -----
        Box("HallFloor", g, 33.5f, -0.1f, -13f, 38f, 0f, 0f, "Floor");
        FloorQuad("HallMarble", g, 33.5f, -13f, 38f, 0f, 0.002f, "MarbleTex", 1f);
        // hall: taller, with four round-top windows on each side (they are in the window list, see DefineWindows)
        Wall(g, "Hall_West", 33.5f, -13f, 33.5f, 0f, Ext, 4.4f);   // v8 round 10: same height as the garage, so the roof edges line up
        Wall(g, "Hall_East", 38f, -13f, 38f, 0f, Ext, 4.4f);
        Box("Hall_Ceiling", g, 33.5f, 4.4f, -13f, 38f, 4.5f, 0f, "White");
        TrimZ(g, -13f, 0f, 33.5f, 4.4f, -1f); TrimZ(g, -13f, 0f, 38f, 4.4f, 1f);
        Chandelier(g, new Vector3(35.75f, 4.4f, -3.8f), 0.5f, 1.0f);
        Chandelier(g, new Vector3(35.75f, 4.4f, -9.8f), 0.5f, 1.0f);
        foreach (var z in new[] { -3.8f, -7.0f, -10.2f })
        {
            Frame(g, new Vector3(33.7f, 2.0f, z), Vector3.right, 0.8f, 1.0f);
            Plant(g, new Vector3(37.5f, 0, z), 1.0f);
            // version 8: small console table with roses under every painting, candle lights above the plants
            RBox("HallConsole", g, 33.7f, 0.78f, z - 0.55f, 34.1f, 0.84f, z + 0.55f, 0.02f, "White");
            foreach (var lz in new[] { z - 0.45f, z + 0.45f }) NoCol(Beam(g, "ConsoleLeg", new Vector3(34.0f, 0, lz), new Vector3(34.0f, 0.78f, lz), 0.04f, "Gold"));
            Vase(g, new Vector3(33.9f, 0.84f, z + 0.25f));
            CandleSconce(g, new Vector3(37.825f, 2.35f, z), Vector3.left);
        }
        // tall flower stands at both ends of the hall
        foreach (var fp in new[] { new Vector3(34.05f, 0, -0.7f), new Vector3(37.45f, 0, -0.7f), new Vector3(34.05f, 0, -12.3f), new Vector3(37.45f, 0, -12.3f) })
            FlowerStand(g, fp);
        RoomLight(g, new Vector3(35.75f, 3.6f, -6.5f), 10f, 3f);

        // ----- garage building: 3 bays, doors facing the driveway (west) -----
        var ga = Group("Garages", g);
        float gx1 = 25.5f, gx2 = 38f, gz1 = -32f, gz2 = -13f, gh = 4.4f;
        Box("GarageFloor", ga, gx1, -0.1f, gz1, gx2, 0.0f, gz2, "Stone");
        // v8 round 6: REAL garage windows (the walls get an opening, glass and inner frame, so you see them from inside too)
        int winCount = wins.Count;
        foreach (var x in new[] { 34.5f, 36.7f }) AddWin(true, gz1, x, 1.1f, 1.3f, 1.8f, -1);
        foreach (var z in new[] { -22.5f, -14.8f }) AddWin(false, gx2, z, 1.1f, 1.3f, 1.8f, 1);
        doorH = 2.4f; arch = false;
        Wall(ga, "Garage_Back", gx1, gz2, gx2, gz2, Ext, gh, 34.8f, 36.8f);
        Wall(ga, "Garage_Front", gx1, gz1, gx2, gz1, Ext, gh);
        Wall(ga, "Garage_East", gx2, gz1, gx2, gz2, Ext, gh);
        doorH = 2.7f;
        Wall(ga, "Garage_West", gx1, gz1, gx1, gz2, Ext, gh, -30f, -27f, -24f, -21f, -18f, -15f);
        doorH = 2.4f;
        Box("Garage_Ceiling", ga, gx1, gh, gz1, gx2, gh + 0.1f, gz2, "White");
        TrimX(ga, gx1, gx2, gz1, gh, -1f); TrimX(ga, gx1, gx2, gz2, gh, 1f, 33.3f, 38.2f);
        TrimZ(ga, gz1, gz2, gx1, gh, -1f, -30f, -27f, -24f, -21f, -18f, -15f); TrimZ(ga, gz1, gz2, gx2, gh, 1f);
        // version 8: garage doors that tilt up and slide under the ceiling when the player comes close (GarageDoor.cs)
        foreach (var dz in new[] { -30f, -24f, -18f })
        {
            var dp = new GameObject("GarageDoor").transform;
            dp.SetParent(ga, false);
            dp.localPosition = new Vector3(gx1, 1.35f, dz + 1.5f);
            Box("DoorPanel", dp, -0.05f, -1.35f, -1.48f, 0.05f, 1.35f, 1.48f, "White");
            for (int i = 1; i < 6; i++)
            {
                NoCol(Box("Groove", dp, -0.08f, i * 0.45f - 1.37f, -1.43f, -0.05f, i * 0.45f - 1.33f, 1.43f, "Stone"));
                NoCol(Box("Groove", dp, 0.05f, i * 0.45f - 1.37f, -1.43f, 0.08f, i * 0.45f - 1.33f, 1.43f, "Stone"));
            }
            for (int i = 0; i < 4; i++)
                NoCol(Box("DoorWindow", dp, -0.07f, 0.65f, -1.35f + i * 0.7f, -0.05f, 1.05f, -0.8f + i * 0.7f, "Sky"));
            NoCol(Box("DoorHandle", dp, -0.1f, -0.9f, -0.2f, -0.05f, -0.85f, 0.2f, "Gold"));
            var gd = dp.gameObject.AddComponent<GarageDoor>();
            gd.openPos = new Vector3(gx1 + 1.45f, 2.95f, dz + 1.5f);
            gd.openEuler = new Vector3(0, 0, 90f);
            gd.checkPoint = new Vector3(gx1, 1f, dz + 1.5f);
            gd.openDistance = 5f;
        }
        FanLight(ga, new Vector3(gx1 - o - 0.02f, 3.0f, -22.5f), 0.95f, Vector3.left);
        foreach (var lz in new[] { -30.4f, -24.5f, -18.5f, -14.6f })
        {
            NoCol(Prim(PrimitiveType.Sphere, "GarageLamp", ga, new Vector3(gx1 - 0.3f, 2.95f, lz), Vector3.one * 0.2f, "Bulb"));
            NoCol(Box("LampArm", ga, gx1 - 0.3f, 2.9f, lz - 0.03f, gx1 - o, 2.96f, lz + 0.03f, "Gold"));
        }
        foreach (var x in new[] { 34.5f, 36.7f }) ArchWindow(ga, new Vector3(x, 0, gz1 - o), Vector3.back, 1.1f, 1.3f, 1.8f, true);
        foreach (var z in new[] { -22.5f, -14.8f }) ArchWindow(ga, new Vector3(gx2 + o, 0, z), Vector3.right, 1.1f, 1.3f, 1.8f, true);
        wins.RemoveRange(winCount, wins.Count - winCount);
        Car(ga, new Vector3(21.5f, 0, -22.5f), -90f, "HotPink");
        // round dormer on the roof, with a half-round window (like the Barbie garage)
        Box("DormerBody", ga, 26.0f, 4.4f, -23.6f, 29.6f, 5.1f, -21.4f, "PinkWall");
        HalfCylinderX(ga, "DormerRoof", 26.0f, 29.6f, 5.1f, -22.5f, 1.12f, "Roof");
        HalfDisc(ga, "DormerFront", new Vector3(26.0f, 5.1f, -22.5f), 1.1f, Vector3.left, "PinkWall");
        FanLight(ga, new Vector3(25.98f, 5.1f, -22.5f), 0.72f, Vector3.left);
        NoCol(Box("DormerSill", ga, 25.85f, 5.0f, -23.6f, 26.0f, 5.12f, -21.4f, "Trim"));
        Finial(ga, new Vector3(26.3f, 6.2f, -22.5f), 0.8f);
    }

    // =====================================================================
    // ROOFS
    // =====================================================================
    static void BuildRoofs()
    {
        var g = Group("Roofs");
        Box("Ceiling_A", g, 0, LobbyH, 0, 23, LobbyH + 0.1f, 24, "Floor");
        Box("Ceiling_LobbyFront", g, 9, LobbyH, LobbyZ0, 23, LobbyH + 0.1f, 0, "Floor");
        Box("Ceiling_B", g, 23, LobbyH, 5.5f, 38, LobbyH + 0.1f, 24, "Floor");
        Box("Ceiling_C", g, 28.5f, LobbyH, 0, 38, LobbyH + 0.1f, 5.5f, "Floor");
        Box("Ceiling_Alcove", g, 23, LobbyH, TowerC.z + 2.75f, 28.5f, LobbyH + 0.1f, 5.5f, "Floor");
        var disc = new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) };
        Lathe("Ceiling_Tower", g, "UnitDisc", disc, new Vector3(TowerC.x, TowerH, TowerC.z), new Vector3(TowerRIn + 0.05f, 0.1f, TowerRIn + 0.05f), "Floor", false, 40);
        HipRoof(g, "Roof_Left", 0, 0, 9, 24, LobbyH, 2.8f, 0.7f, false);
        HipRoof(g, "Roof_Centre", 9, LobbyZ0, 23, 24, LobbyH, 3.8f, 0.7f, false);
        // v8 round 9: the right wing has a flat rooftop terrace now (New York show), see BuildNYShow
        HipRoof(g, "Roof_RightB", 23, TowerC.z + 2.75f, 28.5f, 24, LobbyH, 2.6f, 0.4f, false);
        // cone roof on the round tower
        Lathe("Roof_TowerCone", g, "TowerCone", new[] { new Vector2(0, 0), new Vector2(3.4f, 0), new Vector2(3.4f, 0.15f), new Vector2(0.14f, 5.6f), new Vector2(0, 5.7f) }, new Vector3(TowerC.x, TowerH, TowerC.z), Vector3.one, "Roof", false, 48);
        Lathe("Roof_TowerRing", g, "TowerRoofRing", new[] { new Vector2(3.0f, 0), new Vector2(3.45f, 0), new Vector2(3.45f, 0.2f), new Vector2(3.0f, 0.2f), new Vector2(3.0f, 0) }, new Vector3(TowerC.x, TowerH - 0.05f, TowerC.z), Vector3.one, "Trim", false, 48);
        Finial(g, new Vector3(TowerC.x, TowerH + 5.6f, TowerC.z), 1.5f);
        HipRoof(g, "Roof_Garage", 25.5f, -32f, 38f, -13f, 4.4f, 2.6f, 0.6f);
        HipRoof(g, "Roof_Hall", 33.5f, -13f, 38f, 0f, 4.4f, 1.4f, 0.6f);
        Cupola(g, new Vector3(LobbyCX, 12.1f, 12f), 0.9f);
        Cupola(g, new Vector3(31.75f, 6.3f, -22.5f), 0.7f);
    }

    // =====================================================================
    // FRONT YARD
    // =====================================================================
    static void BuildFrontYard()
    {
        var g = Group("FrontYard");
        Vector3 fc = new Vector3(LobbyCX, 0, -16.5f);   // version 8: further out, because the lobby comes forward
        var disc = new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) };
        Lathe("Driveway", g, "UnitDisc", disc, fc + Vector3.up * -0.098f, new Vector3(8.5f, 0.005f, 8.5f), "Stone", false, 48);
        Lathe("DrivewayEdge", g, "Ring", new[] { new Vector2(0.97f, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0.97f, 1f), new Vector2(0.97f, 0) }, fc + Vector3.up * -0.1f, new Vector3(8.6f, 0.12f, 8.6f), "Trim", false, 64);
        Lathe("Island", g, "UnitDisc", disc, fc + Vector3.up * -0.09f, new Vector3(4f, 0.12f, 4f), "Grass", false, 48);
        FloorQuad("GarageApron", g, 18f, -30.5f, 25.5f, -14.5f, -0.094f, "PavingTex", 1f);
        FloorQuad("DriveToGate", g, LobbyCX - 2f, -36f, LobbyCX + 2f, -24.8f, -0.095f, "PavingTex", 1f);

        var f = Group("Fountain", g);
        Lathe("Basin", f, "FountainBasin", new[] { new Vector2(0, 0), new Vector2(2.0f, 0), new Vector2(2.05f, 0.1f), new Vector2(2.05f, 0.65f), new Vector2(1.85f, 0.7f), new Vector2(1.8f, 0.3f), new Vector2(0, 0.3f) }, fc, Vector3.one, "Trim", true, 48);
        Lathe("BasinWater", f, "UnitDisc", disc, fc + Vector3.up * 0.55f, new Vector3(1.8f, 0.01f, 1.8f), "Water", false, 48);
        Lathe("FountainColumn", f, "FountainColumn", new[] { new Vector2(0, 0), new Vector2(0.4f, 0), new Vector2(0.25f, 0.3f), new Vector2(0.18f, 1.4f), new Vector2(0.3f, 1.6f), new Vector2(0, 1.6f) }, fc + Vector3.up * 0.3f, Vector3.one, "Trim", false);
        Lathe("Bowl1", f, "FountainBowl", new[] { new Vector2(0, 0), new Vector2(0.2f, 0), new Vector2(1f, 0.35f), new Vector2(0.95f, 0.38f), new Vector2(0, 0.25f) }, fc + Vector3.up * 1.85f, Vector3.one, "Trim", false);
        Lathe("Column2", f, "FountainColumn", new[] { new Vector2(0, 0), new Vector2(0.4f, 0), new Vector2(0.25f, 0.3f), new Vector2(0.18f, 1.4f), new Vector2(0.3f, 1.6f), new Vector2(0, 1.6f) }, fc + Vector3.up * 2.1f, Vector3.one * 0.45f, "Trim", false);
        Lathe("Bowl2", f, "FountainBowl", new[] { new Vector2(0, 0), new Vector2(0.2f, 0), new Vector2(1f, 0.35f), new Vector2(0.95f, 0.38f), new Vector2(0, 0.25f) }, fc + Vector3.up * 2.75f, Vector3.one * 0.55f, "Trim", false);
        NoCol(Prim(PrimitiveType.Sphere, "Water1", f, fc + Vector3.up * 2.12f, new Vector3(1.75f, 0.05f, 1.75f), "Water"));
        NoCol(Prim(PrimitiveType.Sphere, "Spout", f, fc + Vector3.up * 3.25f, new Vector3(0.25f, 0.6f, 0.25f), "Water"));
        for (int i = 0; i < 6; i++)
        {
            float a = (i * 60f + 30f) * Mathf.Deg2Rad;
            Topiary(g, fc + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 3.2f);
        }
        for (int i = 0; i < 36; i++)
        {
            float a = i * 10f * Mathf.Deg2Rad;
            NoCol(Prim(PrimitiveType.Sphere, "Flower", g, fc + new Vector3(Mathf.Cos(a) * 3.75f, 0.12f, Mathf.Sin(a) * 3.75f), Vector3.one * 0.35f, i % 3 == 0 ? "Flower2" : (i % 3 == 1 ? "Flower1" : "Flower3")));
        }
        FlowerBed(g, 0.0f, 9.0f, -4.4f, -3.4f);      // in front of the loggia
        FlowerBed(g, 9.6f, 12.0f, LobbyZ0 - 1.3f, LobbyZ0 - 0.3f);
        FlowerBed(g, 19.6f, 22.6f, LobbyZ0 - 1.3f, LobbyZ0 - 0.3f);
        FlowerBed(g, 28.8f, 33.2f, -1.3f, -0.3f);

        // low pink wall with pillars, white balls and flowers; gate in the middle
        var fence = Group("Fence", g);
        float fz = -36f, gl = LobbyCX - 2f, gr = LobbyCX + 2f;
        foreach (var seg in new[] { new Vector2(-20f, gl - 0.35f), new Vector2(gr + 0.35f, 64f) })
        {
            Box("LowWall", fence, seg.x, 0, fz - 0.2f, seg.y, 0.8f, fz + 0.2f, "PinkWall");
            NoCol(RBox("WallCap", fence, seg.x, 0.8f, fz - 0.26f, seg.y, 0.92f, fz + 0.26f, 0.03f, "Trim", false));
            for (float x = seg.x; x <= seg.y + 0.01f; x += 4.5f)
            {
                RBox("Pillar", fence, x - 0.3f, 0, fz - 0.3f, x + 0.3f, 1.3f, fz + 0.3f, 0.04f, "PinkWall");
                NoCol(RBox("PillarCap", fence, x - 0.36f, 1.3f, fz - 0.36f, x + 0.36f, 1.42f, fz + 0.36f, 0.03f, "Trim", false));
                NoCol(Prim(PrimitiveType.Sphere, "Ball", fence, new Vector3(x, 1.62f, fz), Vector3.one * 0.4f, "Trim"));
            }
            FlowerBed(fence, seg.x + 0.5f, seg.y - 0.5f, fz + 0.4f, fz + 1.2f);
        }
        foreach (var px in new[] { gl - 0.35f, gr + 0.35f })
        {
            RBox("GatePillar", fence, px - 0.4f, 0, fz - 0.4f, px + 0.4f, 2.2f, fz + 0.4f, 0.05f, "PinkWall");
            NoCol(RBox("GatePillarCap", fence, px - 0.48f, 2.2f, fz - 0.48f, px + 0.48f, 2.35f, fz + 0.48f, 0.03f, "Trim", false));
            NoCol(Lathe("Urn", fence, "FenceUrn", new[] { new Vector2(0, 0), new Vector2(0.15f, 0), new Vector2(0.1f, 0.1f), new Vector2(0.3f, 0.35f), new Vector2(0.25f, 0.55f), new Vector2(0.3f, 0.6f), new Vector2(0, 0.6f) }, new Vector3(px, 2.35f, fz), Vector3.one, "Trim", false));
            NoCol(Prim(PrimitiveType.Sphere, "UrnFlowers", fence, new Vector3(px, 3.0f, fz), new Vector3(0.6f, 0.4f, 0.6f), "Flower1"));
        }
        for (int i = 0; i < 2; i++)
        {
            float x1 = i == 0 ? gl : LobbyCX + 0.03f, x2 = i == 0 ? LobbyCX - 0.03f : gr;
            Box("GateRail", fence, x1, 0.15f, fz - 0.03f, x2, 0.22f, fz + 0.03f, "HotPink");
            NoCol(Box("GateRail", fence, x1, 1.45f, fz - 0.03f, x2, 1.52f, fz + 0.03f, "HotPink"));
            for (float x = x1 + 0.1f; x < x2; x += 0.18f)
            {
                Box("GateBar", fence, x - 0.02f, 0.15f, fz - 0.02f, x + 0.02f, 1.6f, fz + 0.02f, "HotPink");
                NoCol(Prim(PrimitiveType.Sphere, "GateTip", fence, new Vector3(x, 1.65f, fz), Vector3.one * 0.07f, "Gold"));
            }
        }
        var palms = Group("PalmTrees", g);
        Vector3[] spots = { new Vector3(4f, 0, -7f), new Vector3(-9.5f, 0, -3f), new Vector3(3f, 0, -24f), new Vector3(-9f, 0, -15f),
                            new Vector3(44f, 0, -6f), new Vector3(44f, 0, -26f), new Vector3(30f, 0, -7f), new Vector3(52f, 0, 8f),
                            new Vector3(-13f, 0, 30f), new Vector3(44f, 0, 24.5f), new Vector3(-2f, 0, 47f), new Vector3(40f, 0, 46f), new Vector3(10f, 0, -30f) };
        for (int i = 0; i < spots.Length; i++) Palm(palms, "Palm_" + i, spots[i], 6.5f + (i % 3) * 0.9f);
    }

    // =====================================================================
    // BACK YARD: terracotta terrace, pool with a pink slide
    // =====================================================================
    static void BuildBackYard()
    {
        var g = Group("BackYard");
        // ----- terrace and the POOL like the Sims picture, with real depth (see DreamHousePool.cs)
        BuildPool(g);

        // ----- pink water slide (on the top left, sliding into the big part of the pool)
        var sl = Local(g, "WaterSlide", new Vector3(29.6f, 0, 29.2f), 32.7f);   // like in the picture: at the top of the head
        foreach (var dx in new[] { -0.6f, 0.6f }) foreach (var dz in new[] { -0.6f, 0.6f })
                Cyl("SlidePost", sl, dx, 0, dz, 0.14f, 3.6f, "HotPink");
        RBox("SlidePlatform", sl, -0.75f, 2.6f, -0.75f, 0.75f, 2.72f, 0.75f, 0.03f, "HotPink");
        BalustradeZ(sl, -0.7f, 0.7f, 0.7f, 2.72f, "HotPink", "White");
        for (int i = 0; i < 8; i++)
            NoCol(Box("Rung", sl, 0.65f, 0.3f + i * 0.3f, -0.45f, 0.72f, 0.34f + i * 0.3f, 0.45f, "White"));
        Vector3 prev = new Vector3(-0.6f, 2.72f, 0);
        for (int i = 1; i <= 10; i++)
        {
            float t = i / 10f;
            Vector3 pnt = new Vector3(-0.6f - 3.4f * t, 2.72f * (1f - t) * (1f - t * 0.25f) + 0.1f, Mathf.Sin(t * Mathf.PI) * 1.0f);
            MeshObj("SlidePiece", sl, RoundedBoxMesh(new Vector3(0.8f, 0.1f, Vector3.Distance(prev, pnt) + 0.08f), 0.04f), "HotPink", 0, (prev + pnt) / 2f, Vector3.one, Quaternion.LookRotation(pnt - prev));
            NoCol(MeshObj("SlideEdge", sl, RoundedBoxMesh(new Vector3(0.9f, 0.25f, Vector3.Distance(prev, pnt) + 0.08f), 0.05f), "SoftPink", 0, (prev + pnt) / 2f + Vector3.up * 0.05f, Vector3.one, Quaternion.LookRotation(pnt - prev)));
            prev = pnt;
        }

        // ----- hot tub under a pyramid roof (right of the pool)
        var tub = Group("HotTub", g);
        Vector3 tc = new Vector3(34.2f, 0, 34.5f);
        Lathe("HotTubWall", tub, "HotTubWall", new[] { new Vector2(0, 0), new Vector2(1.6f, 0), new Vector2(1.6f, 0.55f), new Vector2(1.38f, 0.55f), new Vector2(1.38f, 0.2f), new Vector2(0, 0.2f) }, tc, Vector3.one, "Trim", true, 6);
        Lathe("HotTubWater", tub, "HotTubWater", new[] { new Vector2(0, 0), new Vector2(1.38f, 0), new Vector2(1.38f, 0.02f), new Vector2(0, 0.02f) }, tc + Vector3.up * 0.43f, Vector3.one, "PoolWater", false, 6).AddComponent<WaterFlow>();
        foreach (var dx in new[] { -1.9f, 1.9f }) foreach (var dz in new[] { -1.9f, 1.9f })
                Column(tub, tc + new Vector3(dx, 0, dz), 2.7f, 0.12f);
        HipRoof(tub, "GazeboRoof", tc.x - 2.0f, tc.z - 2.0f, tc.x + 2.0f, tc.z + 2.0f, 2.7f, 1.6f, 0.35f);
        Finial(tub, tc + Vector3.up * 4.25f, 0.8f);

        // ----- wooden deck with loungers on the right, loungers and umbrellas along the back of the pool
        Box("Deck", g, 31.3f, -0.1f, 39.2f, 39.8f, 0.03f, 45.0f, "Wood");
        // furniture next to the LA catwalk: hidden by FashionGame during the LA show (group name "HideInLAShow")
        var deckF = Group("HideInLAShow", g);
        for (int i = 0; i < 4; i++) Lounger(deckF, new Vector3(32.4f + i * 2.1f, 0.03f, 42.0f), i % 2 == 0 ? "HotPink" : "White");
        Umbrella(deckF, new Vector3(35.6f, 0.03f, 43.8f));
        for (int i = 0; i < 6; i++)
        {
            float x = 15.5f + i * 2.4f;
            Lounger(g, new Vector3(x, 0, 44.75f), i % 2 == 0 ? "HotPink" : "White");
            if (i % 2 == 1) Umbrella(g, new Vector3(x + 1.2f, 0, 44.9f));
        }

        // ----- left side: round tables with pink chairs, a fire pit with pink sofas, outdoor dining table
        RoundTable(g, new Vector3(6.5f, 0, 33.5f), "HotPink", true);
        RoundTable(deckF, new Vector3(38.6f, 0, 28.4f), "HotPink", true);   // moved to the side: more room to walk
        Vector3 fp = new Vector3(5.2f, 0, 40.8f);
        Lathe("FirePit", g, "FirePit", new[] { new Vector2(0, 0), new Vector2(0.9f, 0), new Vector2(0.9f, 0.4f), new Vector2(0.7f, 0.4f), new Vector2(0.7f, 0.15f), new Vector2(0, 0.15f) }, fp, Vector3.one, "Stone", true, 24);
        NoCol(Lathe("FirePitCoals", g, "UnitDisc", new[] { new Vector2(0, 0), new Vector2(1f, 0), new Vector2(1f, 1f), new Vector2(0, 1f) }, fp + Vector3.up * 0.15f, new Vector3(0.7f, 0.05f, 0.7f), "Dark", false, 24));
        for (int i = 0; i < 5; i++)
        {
            float a = i * 72f * Mathf.Deg2Rad;
            NoCol(Prim(PrimitiveType.Sphere, "Fire", g, fp + new Vector3(Mathf.Cos(a) * 0.25f, 0.35f, Mathf.Sin(a) * 0.25f), new Vector3(0.18f, 0.4f, 0.18f), "Flame"));
        }
        Sofa(g, fp + new Vector3(0, 0, -2.0f), 0f, 2.4f, "HotPink", "SoftPink");
        Sofa(g, fp + new Vector3(0, 0, 2.0f), 180f, 2.4f, "HotPink", "SoftPink");
        Sofa(g, fp + new Vector3(-2.0f, 0, 0), 90f, 2.0f, "White", "SoftPink");
        Table(g, 2.4f, 27.4f, 6.6f, 28.8f, 0.76f, "White", "Gold");
        for (int i = 0; i < 4; i++) { Chair(g, new Vector3(2.9f + i * 1.1f, 0, 26.8f), 0f, "HotPink"); Chair(g, new Vector3(2.9f + i * 1.1f, 0, 29.4f), 180f, "HotPink"); }
        Plant(g, new Vector3(8.8f, 0, 26.5f), 1.3f); Plant(g, new Vector3(39.6f, 0, 25.6f), 1.3f);
        Plant(g, new Vector3(11.2f, 0, 26.6f), 1.0f); Plant(g, new Vector3(20.8f, 0, 26.6f), 1.0f);
        FlowerBed(g, -0.5f, 39.5f, 45.2f, 46.2f);
        var palms = Group("PoolPalms", g);
        Vector3[] spots = { new Vector3(3f, 0, 47f), new Vector3(9.5f, 0, 47f), new Vector3(24f, 0, 47.2f), new Vector3(31f, 0, 47f), new Vector3(38.5f, 0, 47.3f), new Vector3(42.5f, 0, 41.5f), new Vector3(-2.5f, 0, 37f) };
        for (int i = 0; i < spots.Length; i++) Palm(palms, "Palm_" + i, spots[i], 6.0f + (i % 3) * 0.8f);
    }

    static void BuildSidePatio()
    {
        // version 8 round 5: the side yard next to the living room, redesigned:
        // a light walkway in the middle (from the arcade to the path to the pool), an outdoor lounge with a fire table,
        // dining under a white pergola with string lights, loungers, a table with an umbrella, palms, lamps and flowers
        var g = Group("SidePatio");
        FloorQuad("PatioTiles", g, -9f, -0.5f, -0.2f, 24.2f, -0.095f, "TerracottaTex", 2.5f);
        FloorQuad("PatioWalk", g, -6f, -0.5f, -3f, 24.2f, -0.092f, "PavingTex", 1f);
        NoCol(Box("WalkEdge", g, -6.1f, -0.1f, -0.5f, -6f, -0.03f, 24.2f, "Trim"));
        NoCol(Box("WalkEdge", g, -3f, -0.1f, -0.5f, -2.9f, -0.03f, 24.2f, "Trim"));
        // ---- outdoor lounge: white sofas with pink cushions around a fire table, on a striped rug
        NoCol(Box("LoungeRug", g, -8.85f, -0.09f, 2.6f, -6.25f, -0.085f, 9.4f, "SoftPink"));
        for (float rz = 2.8f; rz < 9.3f; rz += 0.5f) NoCol(Box("RugStripe", g, -8.85f, -0.089f, rz, -6.25f, -0.084f, rz + 0.18f, "White"));
        Sofa(g, new Vector3(-8.45f, 0, 6.0f), 90f, 4.2f, "White", "HotPink");
        Sofa(g, new Vector3(-7.1f, 0, 3.35f), 0f, 1.8f, "White", "SoftPink", true, true);
        Sofa(g, new Vector3(-7.1f, 0, 8.65f), 180f, 1.8f, "White", "SoftPink", true, true);
        foreach (float cz in new[] { 4.6f, 6.0f, 7.4f })
            RBox("LoungePillow", g, -8.6f, 0.6f, cz - 0.22f, -8.45f, 0.92f, cz + 0.22f, 0.07f, cz == 6.0f ? "Cloth5" : "Lilac", false);
        Vector3 ft = new Vector3(-7.0f, 0, 6.0f);
        Lathe("FireTable", g, "FireTable", new[] { new Vector2(0, 0), new Vector2(0.6f, 0), new Vector2(0.6f, 0.4f), new Vector2(0.45f, 0.42f), new Vector2(0.45f, 0.3f), new Vector2(0, 0.3f) }, ft, Vector3.one, "Stone", true, 24);
        NoCol(Lathe("FireTableRim", g, "UnitDisc", UnitDiscProfile, ft + Vector3.up * 0.39f, new Vector3(0.62f, 0.03f, 0.62f), "Gold", false, 24));
        for (int i = 0; i < 6; i++)
            NoCol(Prim(PrimitiveType.Sphere, "Fire", g, ft + Dir(i * 60f) * 0.2f + Vector3.up * 0.42f, new Vector3(0.12f, 0.28f, 0.12f), "Flame"));
        var fl = new GameObject("FireLight"); fl.transform.SetParent(g, false); fl.transform.localPosition = ft + Vector3.up * 0.8f;
        var fli = fl.AddComponent<Light>(); fli.type = LightType.Point; fli.range = 5f; fli.intensity = 1.8f; fli.color = new Color(1f, 0.6f, 0.3f);
        // ---- dining under a white pergola with string lights and pink flowers on top
        Table(g, -8.3f, 13.4f, -7.0f, 18.6f, 0.76f, "White", "Gold");
        for (int i = 0; i < 4; i++)
        {
            float z = 14.1f + i * 1.25f;
            Chair(g, new Vector3(-8.85f, 0, z), 90f, "HotPink");
            Chair(g, new Vector3(-6.45f, 0, z), -90f, "HotPink");
            Vase(g, new Vector3(-7.65f, 0.76f, z + 0.6f));
        }
        Pergola(g, -9.0f, 12.6f, -6.25f, 19.4f);
        // ---- next to the house: two loungers, a table with an umbrella, palms and flower pots
        Lounger(g, new Vector3(-2.2f, 0, 2.2f), "HotPink");
        Lounger(g, new Vector3(-1.0f, 0, 2.2f), "White");
        RoundTable(g, new Vector3(-1.55f, 0, 11.6f), "HotPink", true);
        foreach (float z in new[] { 4.3f, 9.2f, 15.0f, 18.0f, 21.0f }) FlowerPot(g, new Vector3(-0.7f, 0, z));
        RBox("Grill", g, -8.7f, 0, 20.6f, -7.3f, 0.95f, 21.4f, 0.05f, "Dark");
        NoCol(Box("GrillTop", g, -8.6f, 0.95f, 20.7f, -7.4f, 0.98f, 21.3f, "Steel"));
        var palms = Group("PatioPalms", g);
        Palm(palms, "Palm_P1", new Vector3(-8.7f, 0, 10.9f), 5.5f);
        Palm(palms, "Palm_P2", new Vector3(-8.6f, 0, 23.5f), 6.2f);
        Palm(palms, "Palm_P3", new Vector3(-1.4f, 0, 23.3f), 5.0f);
        foreach (float z in new[] { 1.0f, 11.6f, 21.9f }) LampPost(g, new Vector3(-6.6f, 0, z));
        Plant(g, new Vector3(-1.6f, 0, 16.5f), 1.1f);
        FlowerBed(g, -9.8f, -9.0f, -0.5f, 24f);
    }

    // white pergola with slats, string lights and pink flowers growing over it
    static void Pergola(Transform p, float x1, float z1, float x2, float z2)
    {
        float h = 2.8f;
        foreach (float x in new[] { x1, x2 }) foreach (float z in new[] { z1, z2 })
                Cyl("PergolaPost", p, x, 0, z, 0.16f, h, "White");
        foreach (float x in new[] { x1, x2 }) NoCol(Box("PergolaBeam", p, x - 0.08f, h - 0.1f, z1 - 0.3f, x + 0.08f, h + 0.12f, z2 + 0.3f, "White"));
        for (float z = z1; z <= z2 + 0.01f; z += 0.55f) NoCol(Box("PergolaSlat", p, x1 - 0.3f, h + 0.12f, z - 0.04f, x2 + 0.3f, h + 0.22f, z + 0.04f, "White"));
        string[] fl = { "Flower1", "Flower2", "HotPink", "Plant" };
        for (int i = 0; i < 22; i++)
        {
            float t = i / 21f;
            Vector3 q = new Vector3(i % 2 == 0 ? x1 : x2, h + 0.25f, Mathf.Lerp(z1, z2, t));
            NoCol(Prim(PrimitiveType.Sphere, "Vine", p, q, new Vector3(0.45f, 0.25f, 0.5f), i % 3 == 0 ? "Plant" : "Plant2"));
            NoCol(Prim(PrimitiveType.Sphere, "VineFlower", p, q + Vector3.up * 0.12f, Vector3.one * 0.15f, fl[i % fl.Length]));
        }
        // string lights: three lines of little bulbs hanging in a curve across the pergola
        for (int k = 0; k < 3; k++)
        {
            float z = Mathf.Lerp(z1 + 0.6f, z2 - 0.6f, k / 2f);
            for (int i = 0; i <= 10; i++)
            {
                float t = i / 10f, x = Mathf.Lerp(x1, x2, t), y = h + 0.05f - 0.35f * Mathf.Sin(Mathf.PI * t);
                NoCol(Prim(PrimitiveType.Sphere, "StringBulb", p, new Vector3(x, y, z), Vector3.one * 0.08f, "Bulb"));
            }
        }
        var l = new GameObject("PergolaLight"); l.transform.SetParent(p, false); l.transform.localPosition = new Vector3((x1 + x2) / 2f, h - 0.3f, (z1 + z2) / 2f);
        var li = l.AddComponent<Light>(); li.type = LightType.Point; li.range = 6f; li.intensity = 1.2f; li.color = new Color(1f, 0.92f, 0.8f);
    }
}
