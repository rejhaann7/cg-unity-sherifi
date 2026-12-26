// Riri's Dream House - the world around the house (Malibu): the ocean with a sandy beach on the east side,
// green hills and mountains all around the other sides, so the view never ends in an empty grey horizon.
// The mountains are one procedural mesh: a ring of vertices around the house, lifted with Perlin noise.
using UnityEngine;
using UnityEditor;

public static partial class DreamHouseBuilder
{
    const float BeachX0 = 64f;   // the garden wall on the east side; the beach starts behind it

    static void BuildSurroundings()
    {
        var g = Group("Surroundings");
        Mat("Sand", new Color(0.93f, 0.84f, 0.67f), 0f, 0.15f);
        Mat("Mountain", new Color(0.43f, 0.56f, 0.40f), 0f, 0.1f);
        var cau = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/PoolCaustics.png");
        if (cau != null) TexMatAsset("SeaWater", cau, new Color(0.25f, 0.55f, 0.85f), 0.93f);
        else Mat("SeaWater", new Color(0.2f, 0.5f, 0.8f), 0f, 0.93f);

        // grass around the garden (four strips, so nothing covers the pool hole inside the garden)
        FloorQuad("OuterGrass", g, -700f, -700f, -20f, 700f, -0.12f, "GrassTex", 3f);
        FloorQuad("OuterGrass", g, -20f, -700f, BeachX0, -40f, -0.12f, "GrassTex", 3f);
        FloorQuad("OuterGrass", g, -20f, 52f, BeachX0, 700f, -0.12f, "GrassTex", 3f);

        // beach: a sloping strip of sand from the garden wall down under the water
        var mb = new MB();
        float zA = -700f, zB = 700f;
        mb.Quad(new Vector3(BeachX0, -0.12f, zA), new Vector3(BeachX0, -0.12f, zB), new Vector3(80f, -0.5f, zB), new Vector3(80f, -0.5f, zA), Vector3.up);
        mb.Quad(new Vector3(80f, -0.5f, zA), new Vector3(80f, -0.5f, zB), new Vector3(140f, -4f, zB), new Vector3(140f, -4f, zA), Vector3.up);
        string key = NextKey("Beach");
        MeshObj("Beach", g, SaveMesh(mb.ToMesh(key), key), "Sand", 0, Vector3.zero, Vector3.one, Quaternion.identity);

        // the ocean: one big flat quad with the moving water texture (WaterFlow scrolls the UVs = animated UV)
        var sea = FloorQuad("Ocean", g, 74f, -1500f, 1600f, 1500f, -0.42f, "SeaWater", 12f);
        if (sea != null) sea.AddComponent<WaterFlow>().speed = new Vector2(0.004f, 0.002f);

        BuildMountains(g);

        // see far enough: the player camera used to stop drawing at 300 m
        foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (cam.farClipPlane < 1200f) { cam.farClipPlane = 1200f; EditorUtility.SetDirty(cam); }
    }

    // a ring of mountains around the house, open towards the sea (east)
    static void BuildMountains(Transform g)
    {
        int NA = 140, NR = 26;                       // segments around and outwards
        float r0 = 230f, r1 = 560f;                  // inner and outer radius (metres from the house)
        float a0 = 60f * Mathf.Deg2Rad, a1 = 300f * Mathf.Deg2Rad;   // angle 0 = east (the sea) -> leave that side open
        Vector3 c = new Vector3(20f, 0f, 6f);        // centre of the ring (middle of the garden)
        var verts = new Vector3[(NA + 1) * (NR + 1)];
        var uvs = new Vector2[verts.Length];
        for (int i = 0; i <= NA; i++)
            for (int j = 0; j <= NR; j++)
            {
                float a = Mathf.Lerp(a0, a1, i / (float)NA), r = Mathf.Lerp(r0, r1, j / (float)NR);
                // height: rises from 0 at the inner edge, peaks are Perlin noise (smooth random), lower near the open side
                float rise = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(r0, r0 + 140f, r));
                float sideFade = Mathf.SmoothStep(0f, 1f, Mathf.Min(a - a0, a1 - a) / (40f * Mathf.Deg2Rad));
                float noise = Mathf.PerlinNoise(i * 0.09f + 3.1f, j * 0.12f + 7.7f);
                float ridge = 1f - Mathf.Abs(Mathf.PerlinNoise(i * 0.045f, j * 0.06f + 20f) * 2f - 1f);   // sharper ridges
                float h = rise * sideFade * (25f + 110f * noise + 70f * ridge * ridge);
                verts[i * (NR + 1) + j] = c + new Vector3(Mathf.Cos(a) * r, h - 1f, Mathf.Sin(a) * r);
                uvs[i * (NR + 1) + j] = new Vector2(i / 8f, j / 4f);
            }
        var tris = new int[NA * NR * 6]; int k = 0;
        for (int i = 0; i < NA; i++)
            for (int j = 0; j < NR; j++)
            {
                int v00 = i * (NR + 1) + j, v01 = v00 + 1, v10 = v00 + NR + 1, v11 = v10 + 1;
                // winding chosen so the faces look up/inwards (towards the house)
                tris[k++] = v00; tris[k++] = v11; tris[k++] = v01;
                tris[k++] = v00; tris[k++] = v10; tris[k++] = v11;
            }
        string key = NextKey("Mountains");
        var m = new Mesh { name = key, vertices = verts, uv = uvs, triangles = tris };
        m.RecalculateNormals(); m.RecalculateBounds();
        MeshObj("Mountains", g, SaveMesh(m, key), "Mountain", 0, Vector3.zero, Vector3.one, Quaternion.identity);
    }
}
