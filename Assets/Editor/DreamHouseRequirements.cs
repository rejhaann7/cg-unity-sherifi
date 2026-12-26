// Riri's Dream House - extra course requirements, added after the first submission (December 2026).
//   particles  : sparkle burst, confetti burst (with collisions) and glitter dust in the closet - ParticleSystem
//   physics    : trigger zone in the closet (RoomTrigger, OnTriggerEnter); gift boxes with Rigidbodies are made in FashionGame
//   lights     : spot lights with real-time shadows on the runways, shadow bias tuned on every shadow-casting light
//   probes     : reflection probes (lobby, pool) and a light probe group (lobby) + menu "Riri/Bake Light Probes"
//   rendering  : SMAA anti-aliasing on the cameras, DreamHouse scene in the build settings (needed for Restart)
//   textures   : a procedural soft-dot texture for the particles; trilinear filtering + anisotropic for the floor textures
//   interaction: ClickPicker (Physics.Raycast from the camera) on the FashionGame object
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static partial class DreamHouseBuilder
{
    static void BuildRequirements()
    {
        var g = Group("CourseRequirements");
        BuildParticles(g);
        BuildTriggers(g);
        BuildSpotLights();
        TuneShadows();
        BuildProbes(g);
        SetupCamerasAndBuild();
        SetupTextureFiltering();
    }

    // ---------------- particle systems ----------------
    // procedural texture: a soft round dot (bright in the middle, fading to transparent at the edge)
    static Texture2D DotTexture()
    {
        const string path = "Assets/Textures/FX_Dot.png";
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (tex != null) return tex;
        int n = 64; var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                t.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));   // squared = softer edge
            }
        t.Apply();
        System.IO.File.WriteAllBytes(path, t.EncodeToPNG());
        AssetDatabase.ImportAsset(path);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.alphaIsTransparency = true; imp.wrapMode = TextureWrapMode.Clamp; imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static Material ParticleMat(string name, bool additive)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        string path = "Assets/Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(m, path); }
        m.SetTexture("_BaseMap", DotTexture());
        m.SetFloat("_Surface", 1f);                       // transparent
        m.SetFloat("_Blend", additive ? 2f : 0f);         // 2 = additive (glows), 0 = normal alpha blending
        m.SetFloat("_SrcBlend", (float)(additive ? BlendMode.One : BlendMode.SrcAlpha));
        m.SetFloat("_DstBlend", (float)(additive ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
        m.SetFloat("_ZWrite", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(m);
        return m;
    }

    static ParticleSystem NewParticles(string name, Transform parent, Material mat)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        go.GetComponent<ParticleSystemRenderer>().sharedMaterial = mat;
        return ps;
    }

    static void BuildParticles(Transform parent)
    {
        var fx = Group("Effects", parent);
        Color gold = new Color(1f, 0.82f, 0.4f), pink = new Color(1f, 0.45f, 0.85f);

        // 1) sparkle burst when Riri changes her outfit
        var sp = NewParticles("FX_Sparkles", fx, ParticleMat("FX_SparkleGlow", true));
        var main = sp.main;
        main.duration = 1.5f; main.loop = false; main.playOnAwake = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.6f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 2.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.14f);
        main.startColor = new ParticleSystem.MinMaxGradient(gold, pink);
        main.gravityModifier = -0.15f;                     // negative = they float up a little
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 600;
        var em = sp.emission; em.rateOverTime = 0f;
        em.SetBursts(new[] { new ParticleSystem.Burst(0f, 160), new ParticleSystem.Burst(0.45f, 120) });
        var sh = sp.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.45f;
        var col = sp.colorOverLifetime; col.enabled = true;
        var fade = new Gradient();
        fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                     new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
        col.color = fade;
        var size = sp.sizeOverLifetime; size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));

        // 2) confetti when Riri wins: falls from above, flutters (noise) and bounces on the floor (collision module)
        var cf = NewParticles("FX_Confetti", fx, ParticleMat("FX_Confetti", false));
        main = cf.main;
        main.duration = 2f; main.loop = false; main.playOnAwake = false;
        main.startLifetime = 6f;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.13f);
        var rainbow = new Gradient();
        rainbow.SetKeys(new[] { new GradientColorKey(pink, 0f), new GradientColorKey(gold, 0.33f), new GradientColorKey(new Color(0.7f, 0.6f, 1f), 0.66f), new GradientColorKey(new Color(0.5f, 0.85f, 1f), 1f) },
                        new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        main.startColor = new ParticleSystem.MinMaxGradient(rainbow) { mode = ParticleSystemGradientMode.RandomColor };
        main.gravityModifier = 0.12f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 1000;
        em = cf.emission; em.rateOverTime = 0f; em.SetBursts(new[] { new ParticleSystem.Burst(0f, 400), new ParticleSystem.Burst(0.6f, 250) });
        sh = cf.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(9f, 0.2f, 9f);
        var noise = cf.noise; noise.enabled = true; noise.strength = 0.6f; noise.frequency = 0.8f;
        var coll = cf.collision; coll.enabled = true; coll.type = ParticleSystemCollisionType.World; coll.bounce = 0.1f; coll.dampen = 0.8f;
        col = cf.colorOverLifetime; col.enabled = true; col.color = fade;

        // 3) glitter dust floating in Riri's closet all the time
        var gl = NewParticles("FX_ClosetGlitter", fx, ParticleMat("FX_SparkleGlow", true));
        gl.transform.position = new Vector3(30.5f, 2.5f, 19.5f);
        main = gl.main;
        main.loop = true; main.playOnAwake = true;
        main.startLifetime = 5f; main.startSpeed = 0.08f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.1f);
        main.startColor = new ParticleSystem.MinMaxGradient(gold, Color.white);
        main.maxParticles = 400;
        em = gl.emission; em.rateOverTime = 45f;
        sh = gl.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(13f, 4.5f, 7.5f);
        col = gl.colorOverLifetime; col.enabled = true;
        var twinkle = new Gradient();
        twinkle.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                        new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.5f), new GradientAlphaKey(0f, 1f) });
        col.color = twinkle;
    }

    // ---------------- physics: trigger zone ----------------
    static void BuildTriggers(Transform parent)
    {
        var go = new GameObject("ClosetTrigger");
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(30.55f, 4f, 19.55f);
        var box = go.AddComponent<BoxCollider>();
        box.isTrigger = true;                              // no wall: Riri walks through, Unity only reports enter/exit
        box.size = new Vector3(14.3f, 7.8f, 8.3f);
        var rb = go.AddComponent<Rigidbody>(); rb.isKinematic = true;   // makes sure trigger events are sent
        go.AddComponent<RoomTrigger>().message = "Welcome to Riri's closet!";
    }

    // ---------------- lights: spot lights with shadows ----------------
    static Light Spot(Transform parent, string name, Vector3 pos, Vector3 target, Color c, float intensity = 25f, float angle = 38f, float range = 16f)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.LookAt(target);
        var l = go.AddComponent<Light>();
        l.type = LightType.Spot; l.color = c; l.intensity = intensity; l.range = range;
        l.spotAngle = angle; l.innerSpotAngle = angle * 0.6f;
        l.shadows = LightShadows.Soft;
        return l;
    }

    static void BuildSpotLights()
    {
        Color warm = new Color(1f, 0.93f, 0.85f), rose = new Color(1f, 0.8f, 0.92f);
        // red carpet in the lobby (always on, also in Explore)
        var lobby = Group("Spotlights_Lobby", FindDeep(root, "CourseRequirements"));
        Spot(lobby, "Spot_RedCarpet_L", new Vector3(LobbyCX - 5f, 7.5f, 3f), new Vector3(LobbyCX, 0f, 6f), warm);
        Spot(lobby, "Spot_RedCarpet_R", new Vector3(LobbyCX + 5f, 7.5f, 9f), new Vector3(LobbyCX, 0f, 4f), rose);
        // LA catwalk by the pool (only visible during the LA show, the group is switched on by FashionGame)
        var la = FindDeep(root, "LAShowStage");
        if (la != null)
        {
            Spot(la, "Spot_LA_1", new Vector3(30.5f, 6f, 28f), new Vector3(33.5f, 0.5f, 31f), warm, 30f);
            Spot(la, "Spot_LA_2", new Vector3(36.5f, 6f, 37f), new Vector3(33.5f, 0.5f, 39f), rose, 30f);
        }
        // New York rooftop (with the audience, only during the NY show)
        var ny = FindDeep(root, "Audience_NY");
        if (ny != null)
        {
            Spot(ny, "Spot_NY_1", new Vector3(30.5f, RoofY + 5f, 6f), new Vector3(33.5f, RoofY, 9f), new Color(0.85f, 0.85f, 1f), 30f);
            Spot(ny, "Spot_NY_2", new Vector3(36.5f, RoofY + 5f, 15f), new Vector3(33.5f, RoofY, 17f), rose, 30f);
        }
    }

    static Transform FindDeep(Transform t, string n)
    {
        if (t == null) return null;
        if (t.name == n) return t;
        foreach (Transform c in t) { var r = FindDeep(c, n); if (r != null) return r; }
        return null;
    }

    // shadow acne = the surface shadows itself (stripes) -> push the shadow a bit away (bias)
    // Peter Panning = too much bias, the shadow detaches from the object -> keep the bias small
    static void TuneShadows()
    {
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (l.shadows == LightShadows.None) continue;
            var data = l.GetUniversalAdditionalLightData();
            data.usePipelineSettings = false;              // use our own bias values for this light
            l.shadowBias = l.type == LightType.Directional ? 0.05f : 0.03f;
            l.shadowNormalBias = l.type == LightType.Directional ? 0.4f : 0.2f;
            if (l.type == LightType.Directional) { l.shadows = LightShadows.Soft; l.lightmapBakeType = LightmapBakeType.Mixed; }
            EditorUtility.SetDirty(l);
        }
    }

    // ---------------- reflection and light probes ----------------
    static void BuildProbes(Transform parent)
    {
        var probes = Group("Probes", parent);
        ReflProbe(probes, "ReflectionProbe_Lobby", new Vector3(LobbyCX, 4.5f, 5f), new Vector3(15f, 9f, 19f));
        ReflProbe(probes, "ReflectionProbe_Pool", new Vector3(21f, 1.5f, 35f), new Vector3(22f, 6f, 16f));

        // light probes: points that store the light around them; moving objects (Riri) take their light from them
        var lp = new GameObject("LightProbes_Lobby");
        lp.transform.SetParent(probes, false);
        var group = lp.AddComponent<LightProbeGroup>();
        var pts = new System.Collections.Generic.List<Vector3>();
        for (int x = -2; x <= 2; x++)
            for (int z = 0; z <= 4; z++)
                foreach (float y in new[] { 0.5f, 2.5f, 6f })
                    pts.Add(new Vector3(LobbyCX + x * 3f, y, LobbyZ0 + 1f + z * 4f));
        group.probePositions = pts.ToArray();
    }

    static void ReflProbe(Transform parent, string name, Vector3 pos, Vector3 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        var p = go.AddComponent<ReflectionProbe>();
        p.mode = ReflectionProbeMode.Realtime;
        p.refreshMode = ReflectionProbeRefreshMode.OnAwake;   // render the 6 cube faces once when the scene starts
        p.timeSlicingMode = ReflectionProbeTimeSlicingMode.AllFacesAtOnce;
        p.size = size; p.boxProjection = true; p.resolution = 128;
    }

    [MenuItem("Riri/Bake Light Probes")]
    public static void BakeLightProbes()
    {
        // the getter throws when the scene has no Lighting Settings asset yet, so ask with TryGet
        if (!Lightmapping.TryGetLightingSettings(out LightingSettings ls) || ls == null) { ls = new LightingSettings(); AssetDatabase.CreateAsset(ls, "Assets/Scenes/DreamHouseLighting.lighting"); Lightmapping.lightingSettings = ls; }
        ls.bakedGI = true; ls.realtimeGI = false;
        ls.lightmapper = LightingSettings.Lightmapper.ProgressiveCPU;
        ls.directSampleCount = 16; ls.indirectSampleCount = 64; ls.environmentSampleCount = 64;
        ls.lightmapResolution = 2f; ls.mixedBakeMode = MixedLightingMode.IndirectOnly;
        EditorUtility.SetDirty(ls);
        Lightmapping.BakeAsync();
        Debug.Log("Baking light probes... (see the progress bar at the bottom right)");
    }

    // ---------------- cameras, build settings ----------------
    static void SetupCamerasAndBuild()
    {
        foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var d = cam.GetUniversalAdditionalCameraData();
            d.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;   // SMAA
            d.antialiasingQuality = AntialiasingQuality.Medium;
            cam.useOcclusionCulling = true;
            EditorUtility.SetDirty(cam);
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/DreamHouse.unity", true) };
        var fg = GameObject.Find("FashionGame");
        if (fg != null && fg.GetComponent<ClickPicker>() == null) fg.AddComponent<ClickPicker>();
    }

    // floors are seen at a flat angle: trilinear filtering + anisotropic filtering keep them sharp, mipmaps avoid shimmering
    static void SetupTextureFiltering()
    {
        foreach (var n in new[] { "Marble", "PinkMarble", "Paving", "PoolTile", "Carpet", "Terracotta", "RoofTiles", "Grass", "Checker" })
        {
            var imp = AssetImporter.GetAtPath("Assets/Textures/" + n + ".png") as TextureImporter;
            if (imp == null) continue;
            if (imp.mipmapEnabled && imp.filterMode == FilterMode.Trilinear && imp.anisoLevel == 8) continue;
            imp.mipmapEnabled = true; imp.filterMode = FilterMode.Trilinear; imp.anisoLevel = 8;
            imp.SaveAndReimport();
        }
    }
}
