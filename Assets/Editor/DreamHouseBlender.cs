// Riri's Dream House - the model made in Blender (Assets/BlenderModels):
//   RiriPerfume.blend  - the Blender file (made with the script make_perfume.py in the same folder)
//   RiriPerfume.fbx    - exported from Blender, with UVs (Smart UV Project)
//   3 PBR maps painted into the UV layout: Albedo, MetallicSmoothness (R = metallic, A = smoothness), Normal
// Here we set the import settings, make a URP Lit material with the 3 maps and place the bottle in the closet and bathroom.
using UnityEngine;
using UnityEditor;

public static partial class DreamHouseBuilder
{
    const string BlenderDir = "Assets/BlenderModels/";

    static void BuildBlenderModels()
    {
        string fbx = BlenderDir + "RiriPerfume.fbx";
        var mi = AssetImporter.GetAtPath(fbx) as ModelImporter;
        if (mi == null) { Debug.LogWarning("Blender model not found: " + fbx); return; }
        if (mi.materialImportMode != ModelImporterMaterialImportMode.None || mi.bakeAxisConversion)
        {
            mi.materialImportMode = ModelImporterMaterialImportMode.None;   // we make our own material below
            mi.bakeAxisConversion = false;                                   // the FBX was exported Y-up already
            mi.SaveAndReimport();
        }
        var albedo = PbrTexture(BlenderDir + "RiriPerfume_Albedo.png", true, false);
        var metal = PbrTexture(BlenderDir + "RiriPerfume_MetallicSmoothness.png", false, false);
        var normal = PbrTexture(BlenderDir + "RiriPerfume_Normal.png", false, true);

        // URP Lit = Unity's physically based (PBR) shader: albedo + metallic/smoothness + normal map
        string matPath = BlenderDir + "RiriPerfumeLit.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null) { mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mat, matPath); }
        mat.SetTexture("_BaseMap", albedo); mat.SetColor("_BaseColor", Color.white);
        mat.SetTexture("_MetallicGlossMap", metal); mat.EnableKeyword("_METALLICSPECGLOSSMAP");
        mat.SetFloat("_Smoothness", 1f);   // multiplies the smoothness stored in the map's alpha
        mat.SetTexture("_BumpMap", normal); mat.SetFloat("_BumpScale", 1f); mat.EnableKeyword("_NORMALMAP");
        EditorUtility.SetDirty(mat);

        var model = AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
        var parent = Group("BlenderModels", null);
        var hero = PlacePerfume(model, mat, parent, new Vector3(28.8f, FloorY + 0.9f, 19.5f), 0.26f, 30f);   // closet glass island
        // the hero bottle moves, turns and scales every frame (Spinner.cs uses Time.deltaTime)
        var sp = hero.AddComponent<Spinner>(); sp.degreesPerSecond = 40f; sp.bobHeight = 0.06f; sp.bobSpeed = 1.6f; sp.pulse = 0.05f;
        PlacePerfume(model, mat, parent, new Vector3(2.45f, FloorY + 0.92f, 23.62f), 0.2f, 180f);           // bathroom vanity
    }

    static GameObject PlacePerfume(GameObject model, Material mat, Transform parent, Vector3 basePos, float height, float rotY)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(model, parent);
        go.name = "PerfumeRiri_Blender";
        foreach (var r in go.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = mat;
        go.transform.localScale = Vector3.one;
        go.transform.position = Vector3.zero;
        // make sure the bottle stands up: its long side must point along world Y, with the wide body at the bottom
        Quaternion up = Quaternion.identity;
        foreach (var q in new[] { Quaternion.identity, Quaternion.Euler(-90, 0, 0), Quaternion.Euler(90, 0, 0), Quaternion.Euler(0, 0, 90), Quaternion.Euler(0, 0, -90), Quaternion.Euler(180, 0, 0) })
        {
            go.transform.rotation = q;
            if (StandsUp(go)) { up = q; break; }
        }
        go.transform.rotation = Quaternion.Euler(0, rotY, 0) * up;
        Bounds b = WorldBounds(go);
        float s = height / Mathf.Max(b.size.y, 0.0001f);
        go.transform.localScale = Vector3.one * s;
        b = WorldBounds(go);
        // stand it on the surface: move so the bottom centre of its bounds is at basePos
        go.transform.position += basePos - new Vector3(b.center.x, b.min.y, b.center.z);
        var col = go.AddComponent<BoxCollider>();   // so ClickPicker can "pick" it
        b = WorldBounds(go);
        col.center = go.transform.InverseTransformPoint(b.center);
        Vector3 ls = go.transform.InverseTransformVector(b.size);       // world size -> the bottle's own (rotated, scaled) axes
        col.size = new Vector3(Mathf.Abs(ls.x), Mathf.Abs(ls.y), Mathf.Abs(ls.z));
        return go;
    }

    // true when the model is taller than wide and the bottom slice is wider than the top slice (body down, cap up)
    static bool StandsUp(GameObject go)
    {
        Bounds b = WorldBounds(go);
        if (b.size.y < b.size.x || b.size.y < b.size.z) return false;
        float lowW = 0, topW = 0;
        foreach (var mf in go.GetComponentsInChildren<MeshFilter>())
            foreach (var v in mf.sharedMesh.vertices)
            {
                Vector3 w = mf.transform.localToWorldMatrix.MultiplyPoint3x4(v);
                float h = (w.y - b.min.y) / b.size.y, r = new Vector2(w.x - b.center.x, w.z - b.center.z).magnitude;
                if (h < 0.15f) lowW = Mathf.Max(lowW, r);
                if (h > 0.85f) topW = Mathf.Max(topW, r);
            }
        return lowW > topW;
    }

    static Bounds WorldBounds(GameObject go)
    {
        var rs = go.GetComponentsInChildren<Renderer>();
        Bounds b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    static Texture2D PbrTexture(string path, bool sRGB, bool isNormal)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        if (imp != null)
        {
            var type = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            if (imp.textureType != type || imp.sRGBTexture != sRGB || !imp.mipmapEnabled)
            {
                imp.textureType = type; imp.sRGBTexture = sRGB; imp.mipmapEnabled = true;
                imp.filterMode = FilterMode.Trilinear; imp.anisoLevel = 4;
                imp.SaveAndReimport();
            }
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
}
