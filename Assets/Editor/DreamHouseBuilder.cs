// Riri's Dream House - version 8 (bigger lobby for the fashion show, Sims kitchen, garage, stage, rose arches)
// File 1 of 5: constants, Build(), materials, textures, mesh helpers, walls, menu and cameras.
// The other parts of the same class are in DreamHouseRooms.cs and DreamHouseExterior.cs
// (a "partial class" lets one class be split over several files).
// 1 Unity unit = 1 metre. x: left wall (0) -> right (38), z: front door (0) -> back wall (24), y: height.
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;

public static partial class DreamHouseBuilder
{
    const float FloorY = 4.5f;   // ground-floor height = level of the second floor and the lobby balcony
    const float WallH = 4.5f;    // one-storey part (kitchen + living room)
    const float LobbyH = 9f;     // two-storey part (lobby + back wing)
    const float Ext = 0.35f;     // exterior wall thickness
    const float Int = 0.2f;      // interior wall thickness
    const float LobbyCX = 16f;   // centre line of the lobby
    const float LobbyZ0 = -4f;   // version 8: the lobby comes 4 m further forward (room for the fashion show chairs)
    static readonly Vector3 TowerC = new Vector3(25.75f, 0f, -1.25f);  // centre of the stair tower (v8 round 5: 4 m further forward, like the Barbie house)
    const float TowerH = 13.5f;                                        // the round tower is higher than the house
    const float TowerRIn = 2.425f, TowerROut = 2.775f;                  // inner and outer radius of the round tower wall
    static readonly Vector3 ClosetSC = new Vector3(35.5f, 0f, 20.3f);  // centre of the white spiral stair in the closet

    static Transform root, upper;
    static Dictionary<string, Material> mats = new Dictionary<string, Material>();
    static Dictionary<string, Mesh> meshCache = new Dictionary<string, Mesh>();
    static int meshCounter;
    static float doorH = 2.4f;   // height of door openings (spring line when arch = true)
    static bool arch = false;    // when true, WallY makes round arches over its doors
    const string GenFolder = "Assets/Models/Generated";

    [MenuItem("Riri/Build Dream House")]
    public static void Build()
    {
        var old = GameObject.Find("RirisDreamHouse");
        if (old != null) Object.DestroyImmediate(old);

        MakeTextures();
        MakeMaterials();
        meshCache.Clear(); meshCounter = 0;
        AssetDatabase.DeleteAsset(GenFolder);
        if (!AssetDatabase.IsValidFolder("Assets/Models")) AssetDatabase.CreateFolder("Assets", "Models");
        AssetDatabase.CreateFolder("Assets/Models", "Generated");

        root = new GameObject("RirisDreamHouse").transform;
        upper = Group("UpperFloor");
        AssetDatabase.StartAssetEditing();
        try
        {
            DefineWindows();
            BuildFloors();
            BuildWalls();
            BuildLobby();
            BuildKitchen();
            BuildLivingRoom();
            BuildDining();
            BuildLibraryWcHall();
            BuildGroundCloset();
            BuildUpstairs();
            BuildTowerStair();
            BuildClosetStair();
            BuildDoors();
            BuildExterior();
            BuildGarageAndHall();
            BuildRoofs();
            BuildFrontYard();
            BuildBackYard();
            BuildSidePatio();
            // version 8 (DreamHouseDecor.cs)
            BuildLivingExtras();
            BuildDiningExtras();
            BuildGymExtras();
            BuildGarageInside();
            BuildArt();
            BuildFashionShow();
            BuildPathAndArches();
            BuildStage();
            // version 8, round 3 (DreamHouseDecor2.cs)
            BuildKitchenFront();
            BuildLivingMore();
            BuildBathMore();
            BuildClosetMore();
            // version 8, round 4 (DreamHousePool.cs, DreamHouseDecor3.cs)
            BuildPoolPath();
            BuildBedroomMore();
            BuildGlamMore();
            BuildArcade();                // version 8 round 5
            BuildLAShow();                // version 8 round 9
            BuildNYShow();
            BuildSkirting();              // version 8 round 8
            BuildBoundary();
        }
        finally { AssetDatabase.StopAssetEditing(); }
        AssetDatabase.SaveAssets();
        SetupPostProcessing();
        PlaceCamera();

        var p = GameObject.Find("Player");
        if (p != null)
        {
            p.transform.position = new Vector3(LobbyCX, 0.1f, -10f);
            var pc = p.GetComponentInChildren<Camera>(true);
            if (pc != null) pc.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        }
        SetupGame(false);   // v8 round 8: Riri, the start menu and the fashion show
        BuildRequirements();   // course requirements added in December 2026 (DreamHouseRequirements.cs)
        BuildSurroundings();   // Malibu: ocean on one side, mountains on the other (DreamHouseSurroundings.cs)
        BuildShaders();        // our own HLSL shaders on the pool water, catwalks and red carpet (DreamHouseShaders.cs)
        BuildBlenderModels();  // the models made in Blender (DreamHouseBlender.cs)
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        var scene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/DreamHouse.unity");
        Selection.activeGameObject = root.gameObject;
        Debug.Log("Riri's Dream House v8 built!");
    }

    // =====================================================================
    // TEXTURES (drawn pixel by pixel in code, saved as PNG files)
    // =====================================================================
    static Texture2D texMarble, texPinkMarble, texTerracotta, texRoof, texGrass, texPaving, texCarpet, texChecker;

    static void MakeTextures()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Textures")) AssetDatabase.CreateFolder("Assets", "Textures");
        texMarble = MakeTex("Marble", 256, (u, v) => Marble(u, v, new Color(0.97f, 0.95f, 0.96f), new Color(0.78f, 0.74f, 0.80f)));
        texPinkMarble = MakeTex("PinkMarble", 256, (u, v) => Marble(u, v, new Color(0.99f, 0.86f, 0.91f), new Color(0.85f, 0.55f, 0.68f)));
        texTerracotta = MakeTex("Terracotta", 256, Terracotta);
        texRoof = MakeTex("RoofTiles", 256, RoofTiles);
        texGrass = MakeTex("Grass", 256, (u, v) =>
        {
            float n = Fbm(u * 8f, v * 8f) * 0.6f + Mathf.PerlinNoise(u * 60f, v * 60f) * 0.4f;
            return Color.Lerp(new Color(0.36f, 0.62f, 0.28f), new Color(0.58f, 0.80f, 0.40f), n);
        });
        texPaving = MakeTex("Paving", 256, (u, v) =>
        {
            float gx = Mathf.Repeat(u * 2f, 1f), gy = Mathf.Repeat(v * 2f, 1f);
            bool joint = gx < 0.02f || gy < 0.02f;
            float n = Mathf.PerlinNoise(u * 20f, v * 20f) * 0.08f;
            return joint ? new Color(0.78f, 0.72f, 0.74f) : new Color(0.92f - n, 0.86f - n, 0.88f - n);
        });
        // version 8: pink and white checker tiles for the kitchen (2 x 2 tiles per texture = 0.5 m tiles)
        texChecker = MakeTex("Checker", 256, (u, v) =>
        {
            bool grout = Mathf.Repeat(u * 2f, 1f) < 0.015f || Mathf.Repeat(v * 2f, 1f) < 0.015f;
            bool pink = (Mathf.FloorToInt(u * 2f) + Mathf.FloorToInt(v * 2f)) % 2 == 0;
            float n = Fbm(u * 4f + 3f, v * 4f + 1f) * 0.05f;
            if (grout) return new Color(0.86f, 0.80f, 0.84f);
            return pink ? new Color(0.97f - n, 0.78f - n, 0.86f - n) : new Color(0.99f - n, 0.97f - n, 0.98f - n);
        });
        texCarpet = MakeTex("Carpet", 128, (u, v) =>
        {
            float n = Mathf.PerlinNoise(u * 90f, v * 90f) * 0.06f;
            return new Color(0.97f - n, 0.78f - n, 0.86f - n);
        });
    }

    static Color Marble(float u, float v, Color baseC, Color veinC)
    {
        if (u < 0.008f || v < 0.008f || u > 0.992f || v > 0.992f) return Color.Lerp(baseC, veinC, 0.6f);   // grout between tiles
        float n = Fbm(u * 3f + 5f, v * 3f + 2f);
        float s = Mathf.Abs(Mathf.Sin((u * 2.2f + v * 1.3f + n * 2.8f) * Mathf.PI * 2f));
        float vein = 1f - Mathf.SmoothStep(0f, 0.07f, s);
        float soft = Fbm(u * 6f, v * 6f) * 0.12f;
        return Color.Lerp(baseC * (1f - soft * 0.3f), veinC, vein * 0.55f);
    }

    static Color Terracotta(float u, float v)
    {
        float rows = 6f, row = Mathf.Floor(v * rows);
        float x = u * 3f + (row % 2 == 0 ? 0f : 0.5f);
        float fx = Mathf.Repeat(x, 1f), fy = Mathf.Repeat(v * rows, 1f);
        if (fx < 0.04f || fy < 0.07f) return new Color(0.88f, 0.80f, 0.72f);   // mortar
        float n = Mathf.PerlinNoise(Mathf.Floor(x) * 3.1f + row * 7.3f, row * 1.7f) * 0.25f + Mathf.PerlinNoise(u * 40f, v * 40f) * 0.08f;
        return new Color(0.80f - n * 0.5f, 0.47f - n * 0.4f, 0.38f - n * 0.3f);
    }

    static Color RoofTiles(float u, float v)
    {
        float rows = 8f, row = Mathf.Floor(v * rows), fy = Mathf.Repeat(v * rows, 1f);
        float x = u * 6f + (row % 2 == 0 ? 0f : 0.5f);
        float fx = Mathf.Repeat(x, 1f);
        float round = Mathf.Sin(fx * Mathf.PI);                        // each tile is rounded across
        float shade = 0.72f + 0.28f * round * Mathf.SmoothStep(0f, 0.25f, fy);
        if (fy < 0.06f) shade *= 0.7f;                                 // shadow under the row above
        var c = new Color(0.90f, 0.30f, 0.58f) * shade;
        c.a = 1f; return c;
    }

    static float Fbm(float x, float y)
    {
        float s = 0f, a = 0.5f;
        for (int i = 0; i < 4; i++) { s += Mathf.PerlinNoise(x, y) * a; x *= 2.03f; y *= 2.03f; a *= 0.5f; }
        return s / 0.9375f;
    }

    static Texture2D MakeTex(string name, int size, System.Func<float, float, Color> f)
    {
        string path = "Assets/Textures/" + name + ".png";
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing != null) return existing;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, f((x + 0.5f) / size, (y + 0.5f) / size));
        tex.Apply();
        System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    // =====================================================================
    // MATERIALS
    // =====================================================================
    static void MakeMaterials()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        Mat("PinkWall", new Color(0.98f, 0.82f, 0.89f));
        Mat("Stripe", new Color(0.96f, 0.62f, 0.78f));
        Mat("HotPink", new Color(0.93f, 0.30f, 0.58f), 0f, 0.55f);
        Mat("SoftPink", new Color(0.98f, 0.70f, 0.82f), 0f, 0.35f);
        Mat("Floor", new Color(0.98f, 0.94f, 0.95f), 0f, 0.75f);
        Mat("White", new Color(0.97f, 0.97f, 0.97f), 0f, 0.55f);
        Mat("Cream", new Color(0.98f, 0.95f, 0.84f), 0f, 0.45f);
        Mat("Trim", new Color(1f, 0.98f, 0.98f), 0f, 0.4f);
        Mat("Gold", new Color(0.92f, 0.76f, 0.35f), 0.9f, 0.8f);
        Mat("Carpet", new Color(0.80f, 0.10f, 0.35f), 0f, 0.1f);
        Mat("Water", new Color(0.40f, 0.78f, 0.95f), 0f, 0.95f);
        Mat("Glass", new Color(0.70f, 0.85f, 0.95f), 0.1f, 0.95f);
        Mat("Mirror", new Color(0.82f, 0.88f, 0.95f), 0.9f, 0.98f);
        Mat("Crystal", new Color(0.93f, 0.96f, 1f), 0f, 0.95f, new Color(0.30f, 0.33f, 0.40f));
        Mat("Plant", new Color(0.28f, 0.58f, 0.24f), 0f, 0.3f);
        Mat("Plant2", new Color(0.40f, 0.70f, 0.30f), 0f, 0.3f);
        Mat("Dark", new Color(0.10f, 0.10f, 0.12f), 0.2f, 0.75f);
        Mat("Wood", new Color(0.55f, 0.38f, 0.25f));
        Mat("Trunk", new Color(0.62f, 0.47f, 0.32f));
        Mat("Lilac", new Color(0.80f, 0.68f, 0.92f), 0f, 0.35f);
        Mat("Steel", new Color(0.75f, 0.75f, 0.78f), 0.8f, 0.7f);
        Mat("Flame", new Color(1f, 0.85f, 0.45f), 0f, 0.5f, new Color(1f, 0.70f, 0.25f) * 4f);
        Mat("Bulb", new Color(1f, 0.97f, 0.9f), 0f, 0.5f, new Color(1f, 0.93f, 0.80f) * 2.5f);
        Mat("Sky", new Color(0.55f, 0.80f, 0.98f));
        Mat("Neon", new Color(1f, 0.45f, 0.75f), 0f, 0.5f, new Color(1f, 0.25f, 0.6f) * 3f);
        Mat("Roof", new Color(0.88f, 0.28f, 0.56f), 0f, 0.5f);
        Mat("Stone", new Color(0.90f, 0.84f, 0.86f), 0f, 0.3f);
        Mat("Grass", new Color(0.45f, 0.72f, 0.35f), 0f, 0.1f);
        Mat("Soil", new Color(0.42f, 0.30f, 0.22f), 0f, 0.1f);
        Mat("Flower1", new Color(0.98f, 0.35f, 0.65f)); Mat("Flower2", new Color(1f, 0.92f, 0.96f)); Mat("Flower3", new Color(0.85f, 0.45f, 0.95f));
        Mat("Cloth1", new Color(0.95f, 0.45f, 0.70f)); Mat("Cloth2", new Color(0.72f, 0.55f, 0.95f));
        Mat("Cloth3", new Color(1f, 0.85f, 0.90f)); Mat("Cloth4", new Color(0.85f, 0.20f, 0.45f));
        // more colours for the closet (like the cartoon: every colour of the rainbow)
        Mat("Cloth5", new Color(1f, 0.86f, 0.35f)); Mat("Cloth6", new Color(0.35f, 0.82f, 0.92f)); Mat("Cloth7", new Color(0.55f, 0.90f, 0.65f));
        Mat("Cloth8", new Color(1f, 0.58f, 0.40f)); Mat("Cloth9", new Color(0.58f, 0.32f, 0.85f)); Mat("Cloth10", new Color(0.92f, 0.18f, 0.28f));
        Mat("Cloth11", new Color(0.50f, 0.68f, 1f));
        // textured materials
        TexMatAsset("MarbleTex", texMarble, Color.white, 0.8f);
        TexMatAsset("PinkMarbleTex", texPinkMarble, Color.white, 0.8f);
        TexMatAsset("TerracottaTex", texTerracotta, Color.white, 0.2f);
        TexMatAsset("RoofTex", texRoof, Color.white, 0.45f);
        TexMatAsset("GrassTex", texGrass, Color.white, 0.1f);
        TexMatAsset("PavingTex", texPaving, Color.white, 0.3f);
        TexMatAsset("CarpetTex", texCarpet, Color.white, 0.05f);
        TexMatAsset("CheckerTex", texChecker, Color.white, 0.75f);
        PoolMaterials();
        var roof = mats["RoofTex"]; if (roof.HasProperty("_Cull")) { roof.SetFloat("_Cull", 0f); roof.doubleSidedGI = true; }
    }

    static Material LoadOrNew(string name)
    {
        string path = "Assets/Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            var sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, path);
        }
        return m;
    }

    static void Mat(string name, Color c, float metal = 0f, float smooth = 0.4f, Color? emission = null)
    {
        var m = LoadOrNew(name);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        m.color = c;
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metal);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
        if (emission.HasValue)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission.Value);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        if (name == "Glass")    // see-through glass (URP transparent surface)
        {
            c.a = 0.3f;
            m.SetColor("_BaseColor", c); m.color = c;
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetOverrideTag("RenderType", "Transparent");
        }
        EditorUtility.SetDirty(m);
        mats[name] = m;
    }

    static void TexMatAsset(string name, Texture2D tex, Color tint, float smooth)
    {
        var m = LoadOrNew(name);
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
        m.mainTexture = tex;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", tint);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
        EditorUtility.SetDirty(m);
        mats[name] = m;
    }

    // =====================================================================
    // BASIC HELPERS
    // =====================================================================
    static Transform Group(string name, Transform parent = null)
    {
        var g = new GameObject(name).transform;
        g.SetParent(parent != null ? parent : root, false);
        return g;
    }

    static GameObject Box(string name, Transform parent, float x1, float y1, float z1, float x2, float y2, float z2, string mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3((x1 + x2) / 2f, (y1 + y2) / 2f, (z1 + z2) / 2f);
        go.transform.localScale = new Vector3(Mathf.Abs(x2 - x1), Mathf.Abs(y2 - y1), Mathf.Abs(z2 - z1));
        go.GetComponent<Renderer>().sharedMaterial = mats[mat];
        return go;
    }

    static GameObject Prim(PrimitiveType t, string name, Transform parent, Vector3 pos, Vector3 scale, string mat)
    {
        var go = GameObject.CreatePrimitive(t);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mats[mat];
        if (t == PrimitiveType.Cylinder)
        {
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.AddComponent<MeshCollider>().convex = true;
        }
        return go;
    }

    static GameObject NoCol(GameObject go)
    {
        foreach (var c in go.GetComponents<Collider>()) Object.DestroyImmediate(c);
        return go;
    }

    static GameObject Beam(Transform parent, string name, Vector3 a, Vector3 b, float thick, string mat)
    {
        var go = Prim(PrimitiveType.Cube, name, parent, (a + b) / 2f, new Vector3(thick, thick, Vector3.Distance(a, b)), mat);
        go.transform.localRotation = Quaternion.LookRotation(b - a);
        return go;
    }

    static GameObject Cyl(string name, Transform p, float x, float y, float z, float diameter, float height, string mat)
    {
        return Prim(PrimitiveType.Cylinder, name, p, new Vector3(x, y + height / 2f, z), new Vector3(diameter, height / 2f, diameter), mat);
    }

    static void RoomLight(Transform parent, Vector3 pos, float range = 11f, float intensity = 5f)
    {
        var go = new GameObject("RoomLight");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        var l = go.AddComponent<Light>();
        l.type = LightType.Point; l.range = range; l.intensity = intensity; l.color = new Color(1f, 0.92f, 0.86f);
        l.shadows = LightShadows.None;
    }

    // =====================================================================
    // MESH HELPERS: our own shapes, so the house is not only cubes
    // =====================================================================
    class MB   // mesh builder
    {
        public List<Vector3> v = new List<Vector3>();
        public List<Vector3> n = new List<Vector3>();
        public List<Vector2> uv = new List<Vector2>();
        public List<int> t = new List<int>();
        // a flat triangle; the order of the points is fixed so the front side faces "outDir"
        public void Tri(Vector3 a, Vector3 b, Vector3 c, Vector3 outDir)
        {
            Vector3 nn = Vector3.Cross(b - a, c - a);
            if (nn.sqrMagnitude < 1e-12f) return;
            if (Vector3.Dot(nn, outDir) < 0) { var x = b; b = c; c = x; nn = -nn; }
            nn.Normalize();
            int i = v.Count;
            v.Add(a); v.Add(b); v.Add(c); n.Add(nn); n.Add(nn); n.Add(nn);
            uv.Add(new Vector2(a.x, a.z)); uv.Add(new Vector2(b.x, b.z)); uv.Add(new Vector2(c.x, c.z));
            t.Add(i); t.Add(i + 1); t.Add(i + 2);
        }
        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outDir) { Tri(a, b, c, outDir); Tri(a, c, d, outDir); }
        public Mesh ToMesh(string name)
        {
            var m = new Mesh { name = name };
            if (v.Count > 65000) m.indexFormat = IndexFormat.UInt32;
            m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateBounds();
            return m;
        }
    }

    static Mesh SaveMesh(Mesh m, string key)
    {
        string safe = key.Replace('.', '_').Replace('-', 'm');
        AssetDatabase.CreateAsset(m, GenFolder + "/" + safe + ".asset");
        meshCache[key] = m;
        return m;
    }

    static string NextKey(string prefix) { meshCounter++; return prefix + "_" + meshCounter; }

    // col: 0 = no collider, 1 = box collider, 2 = mesh collider (exact shape)
    static GameObject MeshObj(string name, Transform parent, Mesh mesh, string mat, int col, Vector3 pos, Vector3 scale, Quaternion rot)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos; go.transform.localScale = scale; go.transform.localRotation = rot;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = mats[mat];
        if (col == 1) go.AddComponent<BoxCollider>();
        if (col == 2) go.AddComponent<MeshCollider>().sharedMesh = mesh;
        return go;
    }

    // ---- surface of revolution ("lathe"): a 2D profile (radius, height) turned around the Y axis.
    // The profile goes from the bottom centre outwards, up, and back to the top centre.
    static Mesh LatheMesh(string key, Vector2[] prof, int seg)
    {
        if (meshCache.TryGetValue(key, out var cached)) return cached;
        var verts = new List<Vector3>(); var norms = new List<Vector3>(); var tris = new List<int>();
        for (int p = 0; p < prof.Length - 1; p++)
        {
            Vector2 a = prof[p], b = prof[p + 1];
            Vector2 d = b - a;
            if (d.sqrMagnitude < 1e-10f) continue;
            Vector2 n2 = new Vector2(d.y, -d.x).normalized;     // normal of this band in the (r, y) plane
            int bi = verts.Count;
            for (int s = 0; s <= seg; s++)
            {
                float ang = 2f * Mathf.PI * s / seg, c = Mathf.Cos(ang), sn = Mathf.Sin(ang);
                verts.Add(new Vector3(a.x * c, a.y, a.x * sn)); norms.Add(new Vector3(n2.x * c, n2.y, n2.x * sn));
                verts.Add(new Vector3(b.x * c, b.y, b.x * sn)); norms.Add(new Vector3(n2.x * c, n2.y, n2.x * sn));
            }
            for (int s = 0; s < seg; s++)
            {
                int i0 = bi + 2 * s, i1 = i0 + 1, i2 = i0 + 2, i3 = i0 + 3;
                AddTri(verts, norms, tris, i0, i1, i2);
                AddTri(verts, norms, tris, i1, i3, i2);
            }
        }
        var m = new Mesh { name = key };
        m.SetVertices(verts); m.SetNormals(norms); m.SetTriangles(tris, 0); m.RecalculateBounds();
        return SaveMesh(m, key);
    }

    static void AddTri(List<Vector3> v, List<Vector3> n, List<int> t, int a, int b, int c)
    {
        Vector3 cr = Vector3.Cross(v[b] - v[a], v[c] - v[a]);
        if (cr.sqrMagnitude < 1e-14f) return;
        if (Vector3.Dot(cr, n[a] + n[b] + n[c]) < 0) { int x = b; b = c; c = x; }
        t.Add(a); t.Add(b); t.Add(c);
    }

    static GameObject Lathe(string name, Transform p, string key, Vector2[] prof, Vector3 pos, Vector3 scale, string mat, bool collider = true, int seg = 28)
    {
        var go = MeshObj(name, p, LatheMesh(key, prof, seg), mat, collider ? 1 : 0, pos, scale, Quaternion.identity);
        return go;
    }

    // ---- box with rounded edges (soft furniture instead of hard cubes)
    static Mesh RoundedBoxMesh(Vector3 size, float r)
    {
        string key = string.Format("RB_{0:0.00}_{1:0.00}_{2:0.00}_{3:0.00}", size.x, size.y, size.z, r);
        if (meshCache.TryGetValue(key, out var cached)) return cached;
        Vector3 h = size / 2f;
        r = Mathf.Min(r, Mathf.Min(h.x, Mathf.Min(h.y, h.z)) - 0.001f);
        Vector3 inner = h - Vector3.one * r;
        var verts = new List<Vector3>(); var norms = new List<Vector3>(); var tris = new List<int>();
        Vector3[] N = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
        foreach (var nrm in N)
        {
            Vector3 U = Mathf.Abs(nrm.x) > 0.5f ? Vector3.forward : Vector3.right;
            Vector3 V = Vector3.Cross(nrm, U);
            float hN = Vector3.Dot(Abs(nrm), h), hU = Vector3.Dot(Abs(U), h), hV = Vector3.Dot(Abs(V), h);
            float[] us = Samples(hU, r), vs = Samples(hV, r);
            int bi = verts.Count, cols = vs.Length;
            foreach (float a in us)
                foreach (float b in vs)
                {
                    Vector3 pnt = nrm * hN + U * a + V * b;
                    Vector3 q = new Vector3(Mathf.Clamp(pnt.x, -inner.x, inner.x), Mathf.Clamp(pnt.y, -inner.y, inner.y), Mathf.Clamp(pnt.z, -inner.z, inner.z));
                    Vector3 dir = pnt - q;
                    dir = dir.sqrMagnitude < 1e-10f ? nrm : dir.normalized;
                    verts.Add(q + dir * r); norms.Add(dir);
                }
            for (int i = 0; i < us.Length - 1; i++)
                for (int j = 0; j < cols - 1; j++)
                {
                    int a = bi + i * cols + j, b = a + cols, c = b + 1, d = a + 1;
                    AddTri(verts, norms, tris, a, b, c);
                    AddTri(verts, norms, tris, a, c, d);
                }
        }
        var m = new Mesh { name = key };
        m.SetVertices(verts); m.SetNormals(norms); m.SetTriangles(tris, 0); m.RecalculateBounds();
        return SaveMesh(m, key);
    }

    static Vector3 Abs(Vector3 a) { return new Vector3(Mathf.Abs(a.x), Mathf.Abs(a.y), Mathf.Abs(a.z)); }

    static float[] Samples(float H, float r)
    {
        // more points near the edges, where the surface curves
        var l = new List<float> { -H, -H + r * 0.13f, -H + r * 0.5f, -H + r, H - r, H - r * 0.5f, H - r * 0.13f, H };
        return l.ToArray();
    }

    // rounded box between two corners, with a box collider
    static GameObject RBox(string name, Transform p, float x1, float y1, float z1, float x2, float y2, float z2, float r, string mat, bool collider = true)
    {
        Vector3 size = new Vector3(Mathf.Abs(x2 - x1), Mathf.Abs(y2 - y1), Mathf.Abs(z2 - z1));
        var go = MeshObj(name, p, RoundedBoxMesh(size, r), mat, 0, new Vector3((x1 + x2) / 2f, (y1 + y2) / 2f, (z1 + z2) / 2f), Vector3.one, Quaternion.identity);
        if (collider) go.AddComponent<BoxCollider>();
        return go;
    }

    // ---- octahedron = a real diamond shape (for chandelier crystals)
    static Mesh DiamondMesh()
    {
        if (meshCache.TryGetValue("Diamond", out var cached)) return cached;
        var mb = new MB();
        Vector3 top = new Vector3(0, 0.6f, 0), bot = new Vector3(0, -1f, 0);
        int k = 8;
        for (int i = 0; i < k; i++)
        {
            float a0 = i * Mathf.PI * 2f / k, a1 = (i + 1) * Mathf.PI * 2f / k;
            Vector3 p0 = new Vector3(Mathf.Cos(a0) * 0.5f, 0, Mathf.Sin(a0) * 0.5f), p1 = new Vector3(Mathf.Cos(a1) * 0.5f, 0, Mathf.Sin(a1) * 0.5f);
            Vector3 mid = (p0 + p1) / 2f;
            mb.Tri(top, p0, p1, mid + Vector3.up * 0.3f);
            mb.Tri(bot, p0, p1, mid + Vector3.down * 0.3f);
        }
        return SaveMesh(mb.ToMesh("Diamond"), "Diamond");
    }

    // ---- flat floor with texture coordinates in metres (so tiles keep the same size everywhere)
    static GameObject FloorQuad(string name, Transform p, float x1, float z1, float x2, float z2, float y, string mat, float tile)
    {
        var mb = new MB();
        mb.Quad(new Vector3(x1, y, z1), new Vector3(x2, y, z1), new Vector3(x2, y, z2), new Vector3(x1, y, z2), Vector3.up);
        for (int i = 0; i < mb.uv.Count; i++) mb.uv[i] = mb.uv[i] / tile;
        string key = NextKey("Floor");
        return MeshObj(name, p, SaveMesh(mb.ToMesh(key), key), mat, 0, Vector3.zero, Vector3.one, Quaternion.identity);
    }

    // =====================================================================
    // WALLS WITH DOOR OPENINGS (rectangular or arched)
    // =====================================================================
    static void Wall(Transform parent, string name, float x1, float z1, float x2, float z2, float t, float h, params float[] gaps)
    {
        WallY(parent, name, x1, z1, x2, z2, t, 0f, h, gaps);
    }

    // ----- windows: one list used by the walls (to cut the opening) and by the exterior (frame and glass)
    class Win { public bool alongX; public float w, u, sill, width, h, outSign; }
    static List<Win> wins = new List<Win>();
    class SkWall { public bool alongX; public float wc, a, b, t, y0; public List<Vector2> gaps = new List<Vector2>(); }
    static List<SkWall> skWalls = new List<SkWall>();

    // v8 round 8: white skirting at the bottom of every wall, on the side of a room only (never outside),
    // and with a break at every door, so nothing lies across a doorway. All rooms get it the same way.
    static void BuildSkirting()
    {
        var g = Group("Skirting");
        var rooms = new List<Vector4>(); var lv = new List<float>();
        System.Action<float, float, float, float, float> R = (x1, z1, x2, z2, y) => { rooms.Add(new Vector4(x1, z1, x2, z2)); lv.Add(y); };
        R(0, 0, 9, 12, 0); R(0, 12, 9, 24, 0); R(9, LobbyZ0, 23, 15, 0); R(9, 15, 23, 24, 0); R(23, 5.5f, 38, 15, 0); R(23, 15, 38, 24, 0);
        R(28.5f, 0, 33.5f, 5.5f, 0); R(33.5f, 0, 38, 5.5f, 0); R(33.5f, -13, 38, 0, 0); R(25.5f, -32, 38, -13, 0);
        R(0, 0, 9, 15, FloorY); R(0, 15, 9, 24, FloorY); R(9, 15, 23, 24, FloorY); R(23, 15, 38, 24, FloorY); R(23, 5.5f, 38, 15, FloorY); R(28.5f, 0, 38, 5.5f, FloorY);
        float step = 0.05f, hgt = 0.16f, dep = 0.04f;
        foreach (var w in skWalls)
            foreach (float side in new[] { -1f, 1f })
            {
                float face = w.wc + side * w.t / 2f, probe = face + side * 0.25f;
                float start = float.NaN;
                for (float u = w.a; u <= w.b + step * 0.5f; u += step)
                {
                    bool on = u <= w.b;
                    if (on) foreach (var gp in w.gaps) if (u > gp.x - 0.01f && u < gp.y + 0.01f) { on = false; break; }
                    if (on)
                    {
                        bool inRoom = false;
                        float px = w.alongX ? u : probe, pz = w.alongX ? probe : u;
                        for (int i = 0; i < rooms.Count; i++)
                            if (Mathf.Abs(lv[i] - w.y0) < 0.3f && px > rooms[i].x && px < rooms[i].z && pz > rooms[i].y && pz < rooms[i].w) { inRoom = true; break; }
                        on = inRoom;
                    }
                    if (on && float.IsNaN(start)) start = u;
                    if (!on && !float.IsNaN(start))
                    {
                        float u1 = start, u2 = u - step;
                        if (u2 - u1 > 0.08f)
                        {
                            float f1 = Mathf.Min(face, face + side * dep), f2 = Mathf.Max(face, face + side * dep);
                            if (w.alongX) NoCol(Box("Skirt", g, u1, w.y0, f1, u2, w.y0 + hgt, f2, "Trim"));
                            else NoCol(Box("Skirt", g, f1, w.y0, u1, f2, w.y0 + hgt, u2, "Trim"));
                        }
                        start = float.NaN;
                    }
                }
            }
    }
    static void AddWin(bool alongX, float w, float u, float sill, float width, float h, float outSign)
    {
        wins.Add(new Win { alongX = alongX, w = w, u = u, sill = sill, width = width, h = h, outSign = outSign });
    }

    // Wall along X or Z from height y0 to h. "gaps" are door openings (start, end) along the wall.
    // The wall is cut into pieces around every door and every window that lies on it.
    static void WallY(Transform parent, string name, float x1, float z1, float x2, float z2, float t, float y0, float h, params float[] gaps)
    {
        bool alongX = Mathf.Abs(z2 - z1) < 0.001f;
        float wc = alongX ? z1 : x1;
        float a = alongX ? Mathf.Min(x1, x2) : Mathf.Min(z1, z2);
        float b = alongX ? Mathf.Max(x1, x2) : Mathf.Max(z1, z2);
        var holes = new List<Vector4>();   // (u1, u2, yBottom, yTop)
        for (int i = 0; i + 1 < gaps.Length; i += 2)
        {
            float g1 = gaps[i], g2 = gaps[i + 1];
            float spring = y0 + doorH, R = arch ? (g2 - g1) / 2f : 0f;
            holes.Add(new Vector4(g1, g2, y0 - 0.01f, Mathf.Min(h, spring + R)));
            if (arch) ArchFill(parent, name + "_Arch", alongX, wc, g1, g2, spring, t);
            DoorTrim(parent, alongX, wc, g1, g2, y0, spring, t);
        }
        foreach (var wn in wins)
            if (wn.alongX == alongX && Mathf.Abs(wn.w - wc) < 0.05f && wn.u > a && wn.u < b && wn.sill >= y0 - 0.01f && wn.sill < h)
            {
                // the opening goes up to the top of a half circle, so the window is really round on top
                float R = wn.width / 2f, spring = wn.sill + wn.h;
                bool round = spring + R + 0.2f <= h;
                holes.Add(new Vector4(wn.u - R, wn.u + R, wn.sill, round ? spring + R : Mathf.Min(h, spring)));
                if (round) ArchFill(parent, name + "_WindowArch", alongX, wc, wn.u - R, wn.u + R, spring, t);
            }
        {   // v8 round 8: remember this wall, the skirting is added later on the room sides only (and not across doors)
            var sk = new SkWall { alongX = alongX, wc = wc, a = a, b = b, t = t, y0 = y0 };
            foreach (var hl in holes) if (hl.z < y0 + 0.3f) sk.gaps.Add(new Vector2(hl.x, hl.y));
            skWalls.Add(sk);
        }
        var cuts = new List<float> { a, b };
        foreach (var hl in holes) { if (hl.x > a && hl.x < b) cuts.Add(hl.x); if (hl.y > a && hl.y < b) cuts.Add(hl.y); }
        cuts.Sort();
        for (int i = 0; i + 1 < cuts.Count; i++)
        {
            float s0 = cuts[i], s1 = cuts[i + 1];
            if (s1 - s0 < 0.005f) continue;
            float mid = (s0 + s1) / 2f;
            var segs = new List<Vector2> { new Vector2(y0, h) };
            foreach (var hl in holes)
            {
                if (mid <= hl.x || mid >= hl.y) continue;
                var next = new List<Vector2>();
                foreach (var sg in segs)
                {
                    if (hl.z > sg.x) next.Add(new Vector2(sg.x, Mathf.Min(sg.y, hl.z)));
                    if (hl.w < sg.y) next.Add(new Vector2(Mathf.Max(sg.x, hl.w), sg.y));
                }
                segs = next;
            }
            foreach (var sg in segs)
            {
                if (sg.y - sg.x < 0.005f) continue;
                if (alongX) Box(name, parent, s0, sg.x, wc - t / 2, s1, sg.y, wc + t / 2, "PinkWall");
                else Box(name, parent, wc - t / 2, sg.x, s0, wc + t / 2, sg.y, s1, "PinkWall");
            }
        }
    }

    // fills the space between a half circle and the square top of the opening, plus the curved underside
    static void ArchFill(Transform p, string name, bool alongX, float w, float u1, float u2, float ys, float t)
    {
        float R = (u2 - u1) / 2f, uc = (u1 + u2) / 2f; int N = 18;
        System.Func<float, float, float, Vector3> P = (u, y, s) => alongX ? new Vector3(u, y, w + s) : new Vector3(w + s, y, u);
        Vector3 nf = alongX ? Vector3.back : Vector3.left;
        var mb = new MB(); var trim = new MB();
        for (int i = 0; i < N; i++)
        {
            float f0 = Mathf.PI * (1f - (float)i / N), f1 = Mathf.PI * (1f - (float)(i + 1) / N);
            float ua = uc + R * Mathf.Cos(f0), ya = ys + R * Mathf.Sin(f0);
            float ub = uc + R * Mathf.Cos(f1), yb = ys + R * Mathf.Sin(f1);
            float top = ys + R;
            foreach (float s in new[] { -t / 2f, t / 2f })
                mb.Quad(P(ua, ya, s), P(ub, yb, s), P(ub, top, s), P(ua, top, s), s < 0 ? nf : -nf);
            Vector3 mid = P((ua + ub) / 2f, (ya + yb) / 2f, 0f), cen = P(uc, ys, 0f);
            mb.Quad(P(ua, ya, -t / 2f), P(ub, yb, -t / 2f), P(ub, yb, t / 2f), P(ua, ya, t / 2f), cen - mid);
            // white moulding around the arch on both sides
            float R2 = R + 0.14f;
            float uaO = uc + R2 * Mathf.Cos(f0), yaO = ys + R2 * Mathf.Sin(f0), ubO = uc + R2 * Mathf.Cos(f1), ybO = ys + R2 * Mathf.Sin(f1);
            foreach (float s in new[] { -t / 2f - 0.03f, t / 2f + 0.03f })
                trim.Quad(P(ua, ya, s), P(ub, yb, s), P(ubO, ybO, s), P(uaO, yaO, s), s < 0 ? nf : -nf);
        }
        string k1 = NextKey("Arch"), k2 = NextKey("ArchTrim");
        MeshObj(name, p, SaveMesh(mb.ToMesh(k1), k1), "PinkWall", 2, Vector3.zero, Vector3.one, Quaternion.identity);
        MeshObj(name + "Trim", p, SaveMesh(trim.ToMesh(k2), k2), "Trim", 0, Vector3.zero, Vector3.one, Quaternion.identity);
    }

    // white frame (jambs) on both sides of a door opening
    static void DoorTrim(Transform p, bool alongX, float w, float u1, float u2, float y0, float yTop, float t)
    {
        float d = t / 2f + 0.03f, k = 0.14f;
        foreach (float s in new[] { -1f, 1f })
        {
            if (alongX)
            {
                NoCol(Box("Jamb", p, u1 - k, y0, w + s * d - 0.015f, u1, yTop, w + s * d + 0.015f, "Trim"));
                NoCol(Box("Jamb", p, u2, y0, w + s * d - 0.015f, u2 + k, yTop, w + s * d + 0.015f, "Trim"));
                if (!arch) NoCol(Box("Head", p, u1 - k, yTop, w + s * d - 0.015f, u2 + k, yTop + k, w + s * d + 0.015f, "Trim"));
            }
            else
            {
                NoCol(Box("Jamb", p, w + s * d - 0.015f, y0, u1 - k, w + s * d + 0.015f, yTop, u1, "Trim"));
                NoCol(Box("Jamb", p, w + s * d - 0.015f, y0, u2, w + s * d + 0.015f, yTop, u2 + k, "Trim"));
                if (!arch) NoCol(Box("Head", p, w + s * d - 0.015f, yTop, u1 - k, w + s * d + 0.015f, yTop + k, u2 + k, "Trim"));
            }
        }
    }

    // =====================================================================
    // POST PROCESSING: bloom makes candles, bulbs and crystals glow
    // =====================================================================
    static void SetupPostProcessing()
    {
        var vol = Object.FindAnyObjectByType<Volume>();
        if (vol == null || vol.sharedProfile == null) return;
        var prof = vol.sharedProfile;
        if (!prof.TryGet(out Bloom bloom)) bloom = prof.Add<Bloom>(true);
        bloom.active = true;
        bloom.intensity.overrideState = true; bloom.intensity.value = 0.8f;
        bloom.threshold.overrideState = true; bloom.threshold.value = 1.0f;
        if (!prof.TryGet(out Tonemapping tm)) tm = prof.Add<Tonemapping>(true);
        tm.active = true; tm.mode.overrideState = true; tm.mode.value = TonemappingMode.Neutral;
        if (!prof.TryGet(out ColorAdjustments ca)) ca = prof.Add<ColorAdjustments>(true);
        ca.active = true;
        ca.postExposure.overrideState = true; ca.postExposure.value = 0.25f;
        ca.saturation.overrideState = true; ca.saturation.value = 12f;
        if (prof.TryGet(out Vignette vg)) { vg.intensity.overrideState = true; vg.intensity.value = 0.15f; }
        EditorUtility.SetDirty(prof);
        var cam = Camera.main;
        if (cam != null) cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
    }

    // =====================================================================
    // MENU: player, toggles, cameras
    // =====================================================================
    // ----- v8 round 8: the game. Riri (RiriDoll + RiriController) on the Player, and the FashionGame object -----
    [MenuItem("Riri/Setup Game (Riri + menu)")]
    public static void SetupGameMenu() { SetupGame(true); }
    static void SetupGame(bool save)
    {
        var p = GameObject.Find("Player");
        if (p == null) { AddPlayer(); p = GameObject.Find("Player"); }
        if (p == null) return;
        var fpw = p.GetComponent<FirstPersonWalker>(); if (fpw != null) fpw.enabled = false;
        var cc = p.GetComponent<CharacterController>();
        cc.height = 1.7f; cc.radius = 0.28f; cc.center = new Vector3(0, 0.86f, 0);
        var doll = p.GetComponent<RiriDoll>(); if (doll == null) doll = p.AddComponent<RiriDoll>();
        doll.faceTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/RiriFace.png");
        doll.faceSadTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/RiriFaceSad.png");
        var ctrl = p.GetComponent<RiriController>(); if (ctrl == null) ctrl = p.AddComponent<RiriController>();
        // Animator with Riri's state machine (clips + controller made by DreamHouseRiriAnimator.cs)
        var an = p.GetComponent<Animator>(); if (an == null) an = p.AddComponent<Animator>();
        an.runtimeAnimatorController = MakeRiriAnimator(); an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        EditorUtility.SetDirty(an);
        var camT = p.transform.Find("PlayerCamera");
        if (camT != null) ctrl.cam = camT;
        var go = GameObject.Find("FashionGame"); if (go == null) go = new GameObject("FashionGame");
        var fg = go.GetComponent<FashionGame>(); if (fg == null) fg = go.AddComponent<FashionGame>();
        fg.player = ctrl; fg.doll = doll;
        fg.winCover = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/CoverWin.png");
        fg.loseCover = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/CoverLose.png");
        fg.winCovers = new Texture2D[6]; fg.loseCovers = new Texture2D[6];
        for (int i = 0; i < 6; i++)
        {
            fg.winCovers[i] = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/CoverWin_" + i + ".png");
            fg.loseCovers[i] = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/CoverLose_" + i + ".png");
        }
        EditorUtility.SetDirty(fg); EditorUtility.SetDirty(doll); EditorUtility.SetDirty(ctrl);
        if (save)
        {
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        }
        Debug.Log("Game ready: press Play. Menu -> Fashion Show or Explore.");
    }

    // ----- v8 round 8: pink wall all around the garden + invisible walls at the edge of the ground (no falling off) -----
    static void BuildBoundary()
    {
        var g = Group("Boundary");
        float x1 = -20f, x2 = 64f, z1 = -36f, z2 = 52f;
        System.Action<float, float, float, float> W = (ax, az, bx, bz) =>
        {
            float minx = Mathf.Min(ax, bx), maxx = Mathf.Max(ax, bx), minz = Mathf.Min(az, bz), maxz = Mathf.Max(az, bz);
            Box("LowWall", g, minx - 0.2f, -0.1f, minz - 0.2f, maxx + 0.2f, 0.8f, maxz + 0.2f, "PinkWall");
            NoCol(RBox("WallCap", g, minx - 0.26f, 0.8f, minz - 0.26f, maxx + 0.26f, 0.92f, maxz + 0.26f, 0.03f, "Trim", false));
            float len = Mathf.Max(maxx - minx, maxz - minz); int n = Mathf.RoundToInt(len / 6f);
            for (int i = 0; i <= n; i++)
            {
                float x = Mathf.Lerp(ax, bx, i / (float)n), z = Mathf.Lerp(az, bz, i / (float)n);
                RBox("Pillar", g, x - 0.3f, -0.1f, z - 0.3f, x + 0.3f, 1.3f, z + 0.3f, 0.04f, "PinkWall");
                NoCol(RBox("PillarCap", g, x - 0.36f, 1.3f, z - 0.36f, x + 0.36f, 1.42f, z + 0.36f, 0.03f, "Trim", false));
                NoCol(Prim(PrimitiveType.Sphere, "Ball", g, new Vector3(x, 1.62f, z), Vector3.one * 0.4f, "Trim"));
            }
        };
        W(x1, z1, x1, z2); W(x2, z1, x2, z2); W(x1, z2, x2, z2);
        // invisible walls at the edge of the ground, also in front of the gate
        Blocker(g, -20.6f, -1f, -40.5f, -19.6f, 6f, 52.6f);
        Blocker(g, 63.6f, -1f, -40.5f, 64.6f, 6f, 52.6f);
        Blocker(g, -20.6f, -1f, 51.6f, 64.6f, 6f, 52.6f);
        Blocker(g, -20.6f, -1f, -40.6f, 64.6f, 6f, -39.6f);
    }

    [MenuItem("Riri/Add Player (walk in Play mode)")]
    public static void AddPlayer()
    {
        var old = GameObject.Find("Player");
        if (old != null) Object.DestroyImmediate(old);
        var player = new GameObject("Player");
        player.transform.position = new Vector3(LobbyCX, 0.1f, -6f);
        var cc = player.AddComponent<CharacterController>();
        cc.height = 1.7f; cc.radius = 0.3f; cc.center = new Vector3(0, 0.85f, 0);
        cc.stepOffset = 0.35f; cc.slopeLimit = 50f;
        var camGo = new GameObject("PlayerCamera");
        camGo.transform.SetParent(player.transform, false);
        camGo.transform.localPosition = new Vector3(0, 1.6f, 0);
        var cam = camGo.AddComponent<Camera>();
        cam.depth = 10; cam.nearClipPlane = 0.05f; cam.farClipPlane = 300f;
        cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        player.AddComponent<FirstPersonWalker>().cam = camGo.transform;
        Selection.activeGameObject = player;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Debug.Log("Player added. Press Play: WASD walk, Shift run, mouse look, Esc frees the mouse.");
    }

    [MenuItem("Riri/Toggle Roof")]
    public static void ToggleRoof()
    {
        var house = GameObject.Find("RirisDreamHouse");
        if (house == null) return;
        var roofs = house.transform.Find("Roofs");
        if (roofs != null) roofs.gameObject.SetActive(!roofs.gameObject.activeSelf);
    }

    [MenuItem("Riri/Toggle Second Floor")]
    public static void ToggleUpper()
    {
        var house = GameObject.Find("RirisDreamHouse");
        if (house == null) return;
        var up = house.transform.Find("UpperFloor");
        if (up != null) up.gameObject.SetActive(!up.gameObject.activeSelf);
    }

    static void Cam(Vector3 pos, Vector3 lookAt)
    {
        var cam = Camera.main;
        if (cam == null) return;
        Undo.RecordObject(cam.transform, "Move camera");
        cam.transform.position = pos;
        cam.transform.LookAt(lookAt);
    }

    [MenuItem("Riri/Camera/Overview")] public static void CamOverview() { Cam(new Vector3(-14f, 32f, -48f), new Vector3(20f, 0f, 0f)); }
    [MenuItem("Riri/Camera/Front Facade")] public static void CamFront() { Cam(new Vector3(14f, 4.0f, -27f), new Vector3(19f, 6.5f, 0f)); }
    [MenuItem("Riri/Camera/Top Down")] public static void CamTop() { Cam(new Vector3(20f, 85f, 4f), new Vector3(20f, 0f, 4.01f)); }
    [MenuItem("Riri/Camera/Garage")] public static void CamGarage() { Cam(new Vector3(14f, 3.5f, -30f), new Vector3(26f, 2.5f, -22f)); }
    [MenuItem("Riri/Camera/Back Yard and Pool")] public static void CamPool() { Cam(new Vector3(20f, 15f, 54f), new Vector3(21f, 0f, 35f)); }
    [MenuItem("Riri/Camera/Round Tower (outside)")] public static void CamTowerOut() { Cam(new Vector3(19.5f, 2.2f, -15f), new Vector3(25.75f, 7f, -1.25f)); }
    [MenuItem("Riri/Camera/Front Balcony (door to outside)")] public static void CamBalcony() { Cam(new Vector3(LobbyCX + 4.0f, FloorY + 1.8f, 6.5f), new Vector3(LobbyCX, FloorY + 1.6f, LobbyZ0 - 0.5f)); }

    // ----- put the Player (walk mode) at a chosen place before pressing Play -----
    static void PutPlayer(Vector3 pos, float yaw)
    {
        var p = GameObject.Find("Player");
        if (p == null) { Debug.LogWarning("No active Player in the scene: use Riri > Add Player first."); return; }
        Undo.RecordObject(p.transform, "Move player");
        p.transform.position = pos;
        p.transform.rotation = Quaternion.Euler(0, yaw, 0);
    }
    [MenuItem("Riri/Player Start/Front Door")] public static void PSFront() { PutPlayer(new Vector3(LobbyCX, 0.1f, -10f), 0f); }
    [MenuItem("Riri/Player Start/Closet Spiral (bottom)")] public static void PSClosetBottom() { PutPlayer(new Vector3(35.12f, 0.1f, 19.38f), 90f); }
    [MenuItem("Riri/Player Start/Closet Spiral (top)")] public static void PSClosetTop() { PutPlayer(new Vector3(36.7f, FloorY + 0.1f, 19.2f), -90f); }
    [MenuItem("Riri/Player Start/Tower Stairs (bottom)")] public static void PSTowerBottom() { PutPlayer(new Vector3(24.47f, 0.1f, -0.9f), 180f); }
    [MenuItem("Riri/Player Start/Front Balcony")] public static void PSBalcony() { PutPlayer(new Vector3(LobbyCX - 3f, FloorY + 0.1f, LobbyZ0 + 1.2f), 135f); }
    [MenuItem("Riri/Player Start/Tower Stairs (top)")] public static void PSTowerTop() { PutPlayer(new Vector3(22.2f, FloorY + 0.1f, -1.25f), 90f); }
    [MenuItem("Riri/Player Start/Bedroom (door to the balcony)")] public static void PSBedroom() { PutPlayer(new Vector3(4.5f, FloorY + 0.1f, 3.0f), 180f); }

    // fashion show chairs in the lobby can be hidden and shown again
    [MenuItem("Riri/Toggle Fashion Show Chairs")]
    public static void ToggleFashion()
    {
        var house = GameObject.Find("RirisDreamHouse");
        if (house == null) return;
        var f = house.transform.Find("FashionShowChairs");
        if (f != null) f.gameObject.SetActive(!f.gameObject.activeSelf);
    }
    [MenuItem("Riri/Camera/Hall to the Garages")] public static void CamHall() { Cam(new Vector3(35.75f, 2.0f, -12.3f), new Vector3(35.75f, 1.6f, 0f)); }
    [MenuItem("Riri/Camera/Closet Spiral (2nd floor)")] public static void CamClosetSpiral() { Cam(new Vector3(24.2f, FloorY + 2.4f, 17.0f), new Vector3(35.5f, FloorY - 0.5f, 20.3f)); }
    [MenuItem("Riri/Camera/Lobby (from front door)")] public static void CamLobby() { Cam(new Vector3(LobbyCX, 1.7f, LobbyZ0 + 0.8f), new Vector3(LobbyCX, 3.5f, 12f)); }
    [MenuItem("Riri/Camera/Fashion Show (lobby from the landing)")] public static void CamFashion() { Cam(new Vector3(LobbyCX, FloorY + 1.9f, 13.6f), new Vector3(LobbyCX, 0.5f, LobbyZ0 + 1f)); }
    [MenuItem("Riri/Camera/Gym (weights and cables)")] public static void CamGym2() { Cam(new Vector3(24.2f, FloorY + 2.4f, 13.8f), new Vector3(33f, FloorY + 0.6f, 6.5f)); }
    [MenuItem("Riri/Camera/Garage (inside)")] public static void CamGarageIn() { Cam(new Vector3(26.4f, 2.7f, -13.9f), new Vector3(34f, 0.6f, -27f)); }
    [MenuItem("Riri/Camera/Stage in the Yard")] public static void CamStage() { Cam(new Vector3(37.5f, 3.2f, 25.5f), new Vector3(45.5f, 1.8f, 33.5f)); }
    [MenuItem("Riri/Camera/Path with Rose Arches")] public static void CamPath() { Cam(new Vector3(6f, 2.6f, -15f), new Vector3(-4.5f, 1.2f, -5f)); }
    [MenuItem("Riri/Camera/Tower Stairs (top)")] public static void CamTowerTop() { Cam(new Vector3(23.4f, FloorY + 1.8f, -1.25f), new Vector3(25.75f, FloorY - 0.3f, -1.8f)); }
    [MenuItem("Riri/Camera/Lobby (from balcony)")] public static void CamLobbyTop() { Cam(new Vector3(LobbyCX, FloorY + 1.7f, 14.2f), new Vector3(LobbyCX, 2f, 3f)); }
    [MenuItem("Riri/Camera/Living Room")] public static void CamLiving() { Cam(new Vector3(8.4f, 2.2f, 11.4f), new Vector3(3f, 0.6f, 2f)); }
    [MenuItem("Riri/Camera/Kitchen")] public static void CamKitchen() { Cam(new Vector3(8.2f, 2.3f, 13.2f), new Vector3(3f, 0.9f, 22f)); }
    [MenuItem("Riri/Camera/Dining Room")] public static void CamDining() { Cam(new Vector3(9.8f, 2.0f, 15.8f), new Vector3(17f, 0.8f, 21f)); }
    [MenuItem("Riri/Camera/Library")] public static void CamLibrary() { Cam(new Vector3(26.0f, 2.3f, 12.6f), new Vector3(37.5f, 1.0f, 8.6f)); }
    [MenuItem("Riri/Camera/WC")] public static void CamWC() { Cam(new Vector3(31.2f, 1.9f, 5.1f), new Vector3(30.5f, 0.8f, 0.5f)); }
    [MenuItem("Riri/Camera/Closet (ground floor)")] public static void CamCloset0() { Cam(new Vector3(23.9f, 2.1f, 19.5f), new Vector3(36f, 1.4f, 19.8f)); }
    [MenuItem("Riri/Camera/Tower Stairs")] public static void CamTower() { Cam(new Vector3(23.6f, 1.7f, -1.25f), new Vector3(27f, 3.5f, -1.25f)); }
    [MenuItem("Riri/Camera/Bedroom (2nd floor)")] public static void CamBed() { Cam(new Vector3(8.4f, FloorY + 2.0f, 14.2f), new Vector3(2f, FloorY + 0.6f, 4f)); }
    [MenuItem("Riri/Camera/Big Bathroom (2nd floor)")] public static void CamBath() { Cam(new Vector3(8.4f, FloorY + 2.0f, 15.6f), new Vector3(2f, FloorY + 0.6f, 22f)); }
    [MenuItem("Riri/Camera/Glam Room (2nd floor)")] public static void CamGlam() { Cam(new Vector3(LobbyCX, FloorY + 1.8f, 15.6f), new Vector3(15f, FloorY + 1.2f, 23.8f)); }
    [MenuItem("Riri/Camera/Closet (2nd floor)")] public static void CamCloset() { Cam(new Vector3(23.6f, FloorY + 2.0f, 15.6f), new Vector3(33f, FloorY + 0.8f, 22f)); }
    [MenuItem("Riri/Camera/House like the Barbie picture")] public static void CamBarbieView() { Cam(new Vector3(6.5f, 3.2f, -29f), new Vector3(20f, 5.0f, -2f)); }
    [MenuItem("Riri/Camera/Arcade to the Back Yard")] public static void CamArcade() { Cam(new Vector3(-4.5f, 1.7f, -15.5f), new Vector3(-4.5f, 1.8f, -3f)); }
    [MenuItem("Riri/Camera/Terrace on the Arcade")] public static void CamArcadeTerrace() { Cam(new Vector3(-0.8f, 6.0f, -1.2f), new Vector3(-5.2f, 4.5f, -9.5f)); }
    [MenuItem("Riri/Camera/Side Yard (lounge and pergola)")] public static void CamSideYard() { Cam(new Vector3(-3.0f, 2.6f, -0.2f), new Vector3(-7.5f, 0.6f, 12f)); }
    [MenuItem("Riri/Camera/Pool (like the Sims picture)")] public static void CamPoolSims() { Cam(new Vector3(21.2f, 17f, 46.5f), new Vector3(21.2f, -1f, 34.5f)); }
    [MenuItem("Riri/Camera/Pool (from above)")] public static void CamPoolTop() { Cam(new Vector3(21.3f, 15f, 24.5f), new Vector3(21.3f, -1f, 36.3f)); }
    [MenuItem("Riri/Camera/Pool (eye level)")] public static void CamPoolEye() { Cam(new Vector3(12.0f, 1.9f, 44.6f), new Vector3(22f, -0.6f, 35f)); }
    [MenuItem("Riri/Camera/Loggia (columns)")] public static void CamLoggia() { Cam(new Vector3(7.8f, 1.8f, -7.3f), new Vector3(3.6f, 1.3f, -1.4f)); }
    [MenuItem("Riri/Camera/Path to the Pool")] public static void CamPoolPath() { Cam(new Vector3(-4.5f, 2.4f, 25.2f), new Vector3(3.0f, 0.3f, 36.0f)); }
    [MenuItem("Riri/Camera/Bedroom (desk and vanity)")] public static void CamBedroom2() { Cam(new Vector3(8.2f, FloorY + 2.2f, 12.8f), new Vector3(1.5f, FloorY + 0.9f, 3.5f)); }
    [MenuItem("Riri/Camera/Glam Room (covers)")] public static void CamGlam2() { Cam(new Vector3(LobbyCX, FloorY + 2.3f, 15.6f), new Vector3(LobbyCX, FloorY + 1.4f, 23.5f)); }
    [MenuItem("Riri/Camera/Glam Room (awards)")] public static void CamGlam3() { Cam(new Vector3(12.0f, FloorY + 2.0f, 19.0f), new Vector3(22.9f, FloorY + 1.8f, 20.5f)); }
    [MenuItem("Riri/Camera/Kitchen (coffee bar)")] public static void CamKitchenBar() { Cam(new Vector3(6.8f, 2.0f, 21.8f), new Vector3(3.6f, 1.3f, 12.1f)); }
    [MenuItem("Riri/Camera/Living Room (sofas)")] public static void CamLivingSofas() { Cam(new Vector3(1.6f, 2.3f, 0.9f), new Vector3(6.2f, 0.6f, 10.2f)); }
    [MenuItem("Riri/Camera/Big Bathroom (tub)")] public static void CamBathTub() { Cam(new Vector3(7.6f, FloorY + 2.3f, 16.4f), new Vector3(3.0f, FloorY + 0.6f, 23f)); }
    [MenuItem("Riri/Camera/Closet carousel (2nd floor)")] public static void CamClosetCarousel() { Cam(new Vector3(25.0f, FloorY + 1.9f, 17.2f), new Vector3(29.5f, FloorY + 1.3f, 22.6f)); }
    [MenuItem("Riri/Camera/Gym (2nd floor)")] public static void CamGym() { Cam(new Vector3(23.6f, FloorY + 2.0f, 14.4f), new Vector3(33f, FloorY + 0.6f, 7f)); }
    [MenuItem("Riri/Camera/Side Patio")] public static void CamPatio() { Cam(new Vector3(-4.5f, 5f, -2f), new Vector3(-4.5f, 0f, 12f)); }

    static void PlaceCamera()
    {
        var cam = Camera.main;
        if (cam == null) return;
        cam.transform.position = new Vector3(-14f, 32f, -48f);
        cam.transform.LookAt(new Vector3(20f, 0f, 0f));
        cam.farClipPlane = 500f;
    }
}
