// Riri's Dream House - puts our two custom HLSL shaders (Assets/Shaders) on the scene:
//   Riri/PoolWater : the pool water (vertex waves, scrolling ripple normal map, own Lambert + Blinn-Phong, fresnel)
//   Riri/Glitter   : the catwalks and the red carpet (glitter flakes normal map, own Lambert + Blinn-Phong, rim light)
// The two normal maps are made here in code (procedural textures) and saved as PNG files.
using UnityEngine;
using UnityEditor;

public static partial class DreamHouseBuilder
{
    static void BuildShaders()
    {
        BuildSky();
        var ripple = NormalMapAsset("Assets/Textures/RippleNormal.png", 256, (u, v) =>
            // height field of smooth ripples; whole numbers of waves across the tile so it repeats without seams
            0.5f * Mathf.Sin(2 * Mathf.PI * (3 * u + 2 * v)) + 0.3f * Mathf.Sin(2 * Mathf.PI * (5 * u - 4 * v)) + 0.2f * Mathf.Sin(2 * Mathf.PI * (7 * v + u)), 2.5f);
        var flakes = FlakeNormalAsset("Assets/Textures/GlitterFlakes.png", 256, 4);

        var water = ShaderMat("PoolWaterCustom", "Riri/PoolWater");
        if (water != null)
        {
            var cau = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/PoolCaustics.png");
            if (cau != null) water.SetTexture("_BaseMap", cau);
            water.SetTextureScale("_BaseMap", new Vector2(0.25f, 0.25f));
            water.SetTexture("_NormalMap", ripple);
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (r.name == "PoolWater") r.sharedMaterial = water;
        }
        var glitter = ShaderMat("RunwayGlitter", "Riri/Glitter");
        var carpet = ShaderMat("RedCarpetGlitter", "Riri/Glitter");
        if (glitter != null && carpet != null)
        {
            glitter.SetColor("_BaseColor", new Color(1f, 0.32f, 0.66f)); glitter.SetTexture("_FlakeMap", flakes);
            foreach (var g in new[] { glitter, carpet }) { g.SetFloat("_SparklePower", 260f); g.SetFloat("_SparkleIntensity", 8f); g.SetFloat("_FlakeStrength", 1.3f); g.SetFloat("_FlakeTiling", 2f); }
            carpet.SetColor("_BaseColor", new Color(0.78f, 0.05f, 0.18f)); carpet.SetTexture("_FlakeMap", flakes);
            carpet.SetColor("_RimColor", new Color(1f, 0.55f, 0.6f));
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (r.name == "CatwalkTop") { r.sharedMaterial = glitter; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
                if (r.name == "RedCarpet") { r.sharedMaterial = carpet; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
            }
        }
    }

    static Material ShaderMat(string name, string shaderName)
    {
        var sh = Shader.Find(shaderName);
        if (sh == null) { Debug.LogWarning("Shader not found: " + shaderName); return null; }
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        string path = "Assets/Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, path); }
        else m.shader = sh;
        EditorUtility.SetDirty(m);
        return m;
    }

    // normal map from a height function h(u,v): the normal leans against the slope (finite differences)
    static Texture2D NormalMapAsset(string path, int n, System.Func<float, float, float> h, float strength)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        float e = 1f / n;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = x * e, v = y * e;
                float dx = (h(u + e, v) - h(u - e, v)) * strength, dy = (h(u, v + e) - h(u, v - e)) * strength;
                Vector3 nn = new Vector3(-dx, -dy, 1f).normalized;
                t.SetPixel(x, y, new Color(nn.x * 0.5f + 0.5f, nn.y * 0.5f + 0.5f, nn.z * 0.5f + 0.5f, 1f));
            }
        return SaveNormalMap(t, path);
    }

    // glitter flakes: the texture is cut into small squares, every square gets its own random tilted normal
    static Texture2D FlakeNormalAsset(string path, int n, int flake)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        var rnd = new System.Random(7);
        int cells = n / flake;
        var normals = new Vector3[cells * cells];
        for (int i = 0; i < normals.Length; i++)
            normals[i] = new Vector3((float)rnd.NextDouble() * 1.6f - 0.8f, (float)rnd.NextDouble() * 1.6f - 0.8f, 1f).normalized;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var nn = normals[(y / flake) * cells + x / flake];
                t.SetPixel(x, y, new Color(nn.x * 0.5f + 0.5f, nn.y * 0.5f + 0.5f, nn.z * 0.5f + 0.5f, 1f));
            }
        var tex = SaveNormalMap(t, path);
        // no mipmaps + point filtering: every flake stays sharp, so far-away flakes still twinkle instead of averaging to flat
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        if (imp.mipmapEnabled || imp.filterMode != FilterMode.Point) { imp.mipmapEnabled = false; imp.filterMode = FilterMode.Point; imp.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static Texture2D SaveNormalMap(Texture2D t, string path)
    {
        t.Apply();
        System.IO.File.WriteAllBytes(path, t.EncodeToPNG());
        AssetDatabase.ImportAsset(path);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        if (imp.textureType != TextureImporterType.NormalMap) { imp.textureType = TextureImporterType.NormalMap; imp.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    // panoramic skybox made in code: a sky gradient with Perlin-noise clouds, saved as an equirectangular PNG
    // (u = angle around the horizon, v = height), used by the Skybox/Panoramic shader.
    static void BuildSky()
    {
        string path = "Assets/Textures/MalibuSky.png";
        if (!System.IO.File.Exists(path))
        {
            int w = 2048, h = 1024;
            var px = new Color32[w * h];
            Color zenith = new Color(0.28f, 0.55f, 0.93f), horizon = new Color(0.86f, 0.93f, 1f), ground = new Color(0.7f, 0.8f, 0.9f);
            for (int y = 0; y < h; y++)
            {
                float lat = (y + 0.5f) / h * Mathf.PI - Mathf.PI / 2;      // -90 .. +90 degrees
                float sy = Mathf.Sin(lat), cy = Mathf.Cos(lat);
                for (int x = 0; x < w; x++)
                {
                    float lon = (x + 0.5f) / w * Mathf.PI * 2;
                    Vector3 d = new Vector3(cy * Mathf.Sin(lon), sy, cy * Mathf.Cos(lon));   // direction of this pixel
                    Color c;
                    if (d.y < 0) c = Color.Lerp(horizon, ground, Mathf.Clamp01(-d.y * 4));
                    else
                    {
                        c = Color.Lerp(horizon, zenith, Mathf.Pow(d.y, 0.55f));
                        // clouds: project the direction onto a flat cloud layer, then fractal Perlin noise (4 octaves)
                        float k = 1f / (d.y + 0.12f);
                        float cx = d.x * k * 1.4f + 50, cz = d.z * k * 1.4f + 50, n = 0, amp = 0.5f, f = 1;
                        for (int o = 0; o < 4; o++) { n += amp * Mathf.PerlinNoise(cx * f, cz * f); amp *= 0.5f; f *= 2.1f; }
                        float cloud = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f, 0.78f, n)) * Mathf.Clamp01(d.y * 6);
                        c = Color.Lerp(c, Color.white, cloud * 0.85f);
                    }
                    px[y * w + x] = c;
                }
            }
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(px); t.Apply();
            System.IO.File.WriteAllBytes(path, t.EncodeToPNG());
            AssetDatabase.ImportAsset(path);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.wrapModeU = TextureWrapMode.Repeat; imp.wrapModeV = TextureWrapMode.Clamp;
            imp.mipmapEnabled = false;            // a skybox is always seen at the same size, so no mipmaps (no blur at the seam)
            imp.filterMode = FilterMode.Bilinear; imp.maxTextureSize = 2048;
            imp.SaveAndReimport();
        }
        var sky = ShaderMat("MalibuSkybox", "Skybox/Panoramic");
        if (sky == null) return;
        sky.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(path));
        sky.SetFloat("_Mapping", 1f);       // latitude-longitude layout
        sky.SetFloat("_ImageType", 0f);     // 360 degrees
        sky.SetFloat("_Exposure", 1.05f);
        RenderSettings.skybox = sky;
        DynamicGI.UpdateEnvironment();
    }
}
