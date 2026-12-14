// Riri's Dream House - RIRI, the doll you play with.
// The whole doll is made in code when the game starts: smooth lathe meshes (no blocky cubes),
// a painted face texture (RiriFace.png), long curly blonde hair, outfits and a simple walk animation.
// It is built facing +z with the feet at y = 0, as a child of the Player.
using System.Collections.Generic;
using UnityEngine;

public class RiriDoll : MonoBehaviour
{
    public Texture2D faceTex;          // set by the editor script (Assets/Textures/RiriFace.png)
    public Texture2D faceSadTex;       // crying face with running mascara (RiriFaceSad.png), used when she loses
    public const int Layer = 30;       // Riri is on her own layer, so the magazine cover camera can photograph only her

    // ----- animation inputs (set by RiriController / FashionGame) -----
    [HideInInspector] public float speed;        // 0 = standing, 1 = walking, 1.7 = running
    [HideInInspector] public bool catwalk;       // runway walk: more hip sway, one foot in front of the other
    [HideInInspector] public bool pose;          // hand on the hip at the end of the runway
    [HideInInspector] public bool cheer;         // arms up (winner)
    [HideInInspector] public bool sad;           // head down (lost)

    // ----- outfits -----
    public class Outfit
    {
        public string name, style; public int theme;           // theme: 0 LA pool party, 1 Red Carpet, 2 New York, -1 none
        public Color top, skirt, shoes;
        public float skirtLen, hem; public int tutuLayers;      // skirt length (m) and radius at the hem
        public int sleeves; public Color sleeveCol;             // 0 none, 1 long gloves, 2 jacket
        public bool necklace, tiara, sunglasses, hat, bag, highNeck;
        public Color accent;
    }
    static Color C(float r, float g, float b) { return new Color(r, g, b); }
    public static readonly Outfit[] Outfits =
    {
        new Outfit { name = "Golden Gala", style = "long gold mermaid gown, gloves and a tiara", theme = 1,
            top = C(1f, 0.82f, 0.35f), skirt = C(1f, 0.80f, 0.32f), shoes = C(1f, 0.8f, 0.3f), skirtLen = 1.06f, hem = 0.36f,
            sleeves = 1, sleeveCol = C(1f, 0.97f, 0.93f), necklace = true, tiara = true, accent = C(1f, 0.85f, 0.4f) },
        new Outfit { name = "Pink Princess", style = "huge hot pink ball gown with diamonds", theme = 1,
            top = C(1f, 0.25f, 0.6f), skirt = C(1f, 0.32f, 0.66f), shoes = C(1f, 0.35f, 0.7f), skirtLen = 1.06f, hem = 0.62f,
            necklace = true, tiara = true, accent = C(1f, 0.9f, 0.95f) },
        new Outfit { name = "Sunset Dream", style = "flowy lilac maxi dress, sun hat and sunglasses", theme = 0,
            top = C(0.78f, 0.62f, 0.95f), skirt = C(0.8f, 0.66f, 0.96f), shoes = C(1f, 0.95f, 0.85f), skirtLen = 0.98f, hem = 0.34f,
            hat = true, sunglasses = true, accent = C(1f, 0.92f, 0.75f) },
        new Outfit { name = "Pool Party", style = "white mini skirt, pink top, big sunglasses", theme = 0,
            top = C(1f, 0.45f, 0.72f), skirt = C(0.98f, 0.98f, 1f), shoes = C(1f, 1f, 1f), skirtLen = 0.36f, hem = 0.25f,
            sunglasses = true, necklace = true, accent = C(1f, 0.85f, 0.4f) },
        new Outfit { name = "City Tutu", style = "pink tulle tutu, white top and a little bag", theme = 2,
            top = C(0.98f, 0.97f, 0.95f), skirt = C(1f, 0.72f, 0.82f), shoes = C(0.95f, 0.75f, 0.85f), skirtLen = 0.5f, hem = 0.36f, tutuLayers = 4,
            bag = true, necklace = true, accent = C(1f, 0.35f, 0.65f) },
        new Outfit { name = "Pink Blazer", style = "hot pink blazer, black mini skirt, handbag", theme = 2,
            top = C(0.1f, 0.08f, 0.1f), skirt = C(0.1f, 0.08f, 0.1f), shoes = C(1f, 0.3f, 0.6f), skirtLen = 0.38f, hem = 0.22f,
            sleeves = 2, sleeveCol = C(1f, 0.32f, 0.62f), bag = true, highNeck = true, accent = C(1f, 0.32f, 0.62f) },
    };
    public static readonly Outfit Casual = new Outfit { name = "Riri Casual", style = "pink top and a denim skirt", theme = -1,
        top = C(1f, 0.55f, 0.78f), skirt = C(0.45f, 0.62f, 0.9f), shoes = C(1f, 1f, 1f), skirtLen = 0.42f, hem = 0.23f, accent = C(1f, 0.85f, 0.4f) };
    public Outfit current;

    // ----- body parts (pivots) -----
    public Transform Model { get { return model; } }
    Transform model, hips, chest, head, shL, shR, elL, elR, hipL, hipR, knL, knR, outfitRoot;
    Renderer elbowL, elbowR, torsoLow, upperArmL, upperArmR, foreArmL, foreArmR, handL, handR, shoeL, shoeR;
    Material skinMat, hairMat, faceMat;
    float still;
    float phase, idleT;

    static readonly Color Skin = new Color(0.99f, 0.77f, 0.63f);   // same colour as the face texture
    static readonly Color Blonde = new Color(0.99f, 0.86f, 0.50f);

    void Awake() { Build(); SetOutfit(Casual); }

    // ================= materials and meshes =================
    static Shader lit;
    public static Material Mat(Color c, float smooth = 0.35f, float metal = 0f)
    {
        if (lit == null) lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null) lit = Shader.Find("Standard");
        var m = new Material(lit);
        m.SetColor("_BaseColor", c); m.color = c;
        m.SetFloat("_Smoothness", smooth); m.SetFloat("_Glossiness", smooth); m.SetFloat("_Metallic", metal);
        return m;
    }

    // surface of revolution around y. prof = (radius, y). sz = depth scale (flatter body)
    public static Mesh Lathe(Vector2[] prof, int seg, float sx = 1f, float sz = 1f)
    {
        var v = new List<Vector3>(); var t = new List<int>(); var uv = new List<Vector2>();
        for (int i = 0; i < prof.Length; i++)
            for (int j = 0; j <= seg; j++)
            {
                float a = j * Mathf.PI * 2f / seg;
                v.Add(new Vector3(Mathf.Sin(a) * prof[i].x * sx, prof[i].y, Mathf.Cos(a) * prof[i].x * sz));
                uv.Add(new Vector2((float)j / seg, (float)i / (prof.Length - 1)));
            }
        int w = seg + 1;
        // the faces must point outwards whether the profile is drawn top-down or bottom-up
        float turn = 0f;
        for (int i = 0; i + 1 < prof.Length; i++) turn += (prof[i].x + prof[i + 1].x) * (prof[i + 1].y - prof[i].y);
        bool up = turn > 0f;
        for (int i = 0; i + 1 < prof.Length; i++)
            for (int j = 0; j < seg; j++)
            {
                int a = i * w + j, b = a + 1, c = a + w, d = c + 1;
                if (up) { t.Add(a); t.Add(b); t.Add(c); t.Add(b); t.Add(d); t.Add(c); }
                else { t.Add(a); t.Add(c); t.Add(b); t.Add(b); t.Add(c); t.Add(d); }
            }
        var m = new Mesh(); m.SetVertices(v); m.SetTriangles(t, 0); m.SetUVs(0, uv);
        m.RecalculateNormals(); FixSeam(m, prof.Length, w); m.RecalculateBounds();
        return m;
    }
    // the first and last column of a lathe are the same points: give them the same normal (no visible line)
    static void FixSeam(Mesh m, int rows, int w)
    {
        var n = m.normals;
        for (int i = 0; i < rows; i++) { var a = n[i * w] + n[i * w + w - 1]; a.Normalize(); n[i * w] = a; n[i * w + w - 1] = a; }
        m.normals = n;
    }

    // smooth sphere; u = 0.5 is the front (+z), so a face painted in the middle of the texture looks forward
    public static Mesh Sphere(int lon, int lat)
    {
        var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
        for (int i = 0; i <= lat; i++)
        {
            float th = -Mathf.PI / 2f + Mathf.PI * i / lat;
            for (int j = 0; j <= lon; j++)
            {
                float ph = -Mathf.PI + 2f * Mathf.PI * j / lon;
                v.Add(new Vector3(Mathf.Cos(th) * Mathf.Sin(ph), Mathf.Sin(th), Mathf.Cos(th) * Mathf.Cos(ph)));
                uv.Add(new Vector2((float)j / lon, (float)i / lat));
            }
        }
        int w = lon + 1;
        for (int i = 0; i < lat; i++)
            for (int j = 0; j < lon; j++)
            {
                int a = i * w + j, b = a + 1, c = a + w, d = c + 1;
                t.Add(a); t.Add(b); t.Add(c); t.Add(b); t.Add(d); t.Add(c);
            }
        var m = new Mesh(); m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0);
        var nn = new Vector3[v.Count]; for (int i = 0; i < v.Count; i++) nn[i] = v[i]; m.normals = nn;
        m.RecalculateBounds();
        return m;
    }
    static Mesh sphereLow, sphereHi;

    Renderer Part(string name, Transform parent, Mesh mesh, Material mat, Vector3 pos, Vector3 scale, Vector3 euler = default)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos; go.transform.localScale = scale; go.transform.localEulerAngles = euler;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat;
        return r;
    }
    Transform Pivot(string name, Transform parent, Vector3 pos)
    {
        var go = new GameObject(name); go.transform.SetParent(parent, false); go.transform.localPosition = pos; return go.transform;
    }
    // limb: tapered tube hanging down from its pivot
    // limb: smooth tapered tube with round ends (so the joints look like one piece)
    static Mesh Limb(float len, float r0, float rMid, float r1)
    {
        var p = new List<Vector2>();
        for (int k = 0; k <= 5; k++) { float a = k / 5f * Mathf.PI * 0.5f; p.Add(new Vector2(Mathf.Sin(a) * r0, Mathf.Cos(a) * r0 * 0.6f)); }   // round top
        for (int k = 1; k <= 8; k++)
        {
            float t = k / 8f;
            float r = t < 0.4f ? Mathf.Lerp(r0, rMid, Mathf.SmoothStep(0, 1, t / 0.4f)) : Mathf.Lerp(rMid, r1, Mathf.SmoothStep(0, 1, (t - 0.4f) / 0.6f));
            p.Add(new Vector2(r, -len * t));
        }
        for (int k = 1; k <= 5; k++) { float a = k / 5f * Mathf.PI * 0.5f; p.Add(new Vector2(Mathf.Cos(a) * r1, -len - Mathf.Sin(a) * r1 * 0.6f)); }  // round bottom
        return Lathe(p.ToArray(), 22);
    }

    // ================= build the doll =================
    void Build()
    {
        if (sphereLow == null) { sphereLow = Sphere(10, 7); sphereHi = Sphere(40, 28); }
        skinMat = Mat(Skin, 0.42f);
        skinMat.EnableKeyword("_EMISSION"); skinMat.SetColor("_EmissionColor", Skin * 0.14f);
        hairMat = Mat(Blonde, 0.55f);
        faceMat = Mat(Color.white, 0.4f);
        if (faceTex != null)
        {
            faceMat.SetTexture("_BaseMap", faceTex); faceMat.mainTexture = faceTex;
            faceMat.EnableKeyword("_EMISSION"); faceMat.SetTexture("_EmissionMap", faceTex); faceMat.SetColor("_EmissionColor", Color.white * 0.16f);
        }
        else faceMat.SetColor("_BaseColor", Skin);

        model = new GameObject("RiriModel").transform; model.SetParent(transform, false);
        hips = Pivot("Hips", model, new Vector3(0, 0.92f, 0));
        // torso: lower part (clothes) and upper chest/shoulders (skin for strapless tops)
        var torsoProf = new[] { new Vector2(0, -0.06f), new Vector2(0.1f, -0.05f), new Vector2(0.132f, 0.0f), new Vector2(0.125f, 0.08f), new Vector2(0.092f, 0.2f),
                                new Vector2(0.1f, 0.26f), new Vector2(0.118f, 0.32f), new Vector2(0.12f, 0.37f) };
        var chestProf = new[] { new Vector2(0.12f, 0.37f), new Vector2(0.13f, 0.41f), new Vector2(0.148f, 0.44f), new Vector2(0.118f, 0.475f), new Vector2(0.055f, 0.495f), new Vector2(0, 0.5f) };
        torsoLow = Part("Torso", hips, Lathe(torsoProf, 28, 1f, 0.7f), skinMat, Vector3.zero, Vector3.one);
        chest = Pivot("Chest", hips, Vector3.zero);
        Part("Chest", chest, Lathe(chestProf, 28, 1f, 0.66f), skinMat, Vector3.zero, Vector3.one);
        Part("Neck", chest, Lathe(new[] { new Vector2(0, 0.46f), new Vector2(0.04f, 0.46f), new Vector2(0.034f, 0.6f), new Vector2(0, 0.62f) }, 16), skinMat, Vector3.zero, Vector3.one);
        // head: big doll head with the painted face
        head = Pivot("Head", chest, new Vector3(0, 0.565f, 0.012f));
        Part("Face", head, sphereHi, faceMat, new Vector3(0, 0.105f, 0), new Vector3(0.106f, 0.118f, 0.108f));
        foreach (float s in new[] { -1f, 1f })
            Part("Ear", head, sphereLow, skinMat, new Vector3(s * 0.1f, 0.1f, -0.005f), new Vector3(0.018f, 0.03f, 0.022f));
        BuildHair();
        // arms
        shL = Pivot("ShoulderL", chest, new Vector3(-0.155f, 0.445f, -0.005f));
        shR = Pivot("ShoulderR", chest, new Vector3(0.155f, 0.445f, -0.005f));
        var upper = Limb(0.27f, 0.04f, 0.035f, 0.028f); var fore = Limb(0.24f, 0.029f, 0.027f, 0.02f);
        upperArmL = Part("UpperArm", shL, upper, skinMat, Vector3.zero, Vector3.one);
        upperArmR = Part("UpperArm", shR, upper, skinMat, Vector3.zero, Vector3.one);
        Part("Shoulder", shL, sphereLow, skinMat, Vector3.zero, Vector3.one * 0.044f);
        Part("Shoulder", shR, sphereLow, skinMat, Vector3.zero, Vector3.one * 0.044f);
        elL = Pivot("ElbowL", shL, new Vector3(0, -0.27f, 0)); elR = Pivot("ElbowR", shR, new Vector3(0, -0.27f, 0));
        foreArmL = Part("ForeArm", elL, fore, skinMat, Vector3.zero, Vector3.one);
        foreArmR = Part("ForeArm", elR, fore, skinMat, Vector3.zero, Vector3.one);
        elbowL = Part("Elbow", elL, sphereLow, skinMat, Vector3.zero, Vector3.one * 0.03f);
        elbowR = Part("Elbow", elR, sphereLow, skinMat, Vector3.zero, Vector3.one * 0.03f);
        handL = Part("Hand", elL, sphereLow, skinMat, new Vector3(0, -0.28f, 0.005f), new Vector3(0.024f, 0.065f, 0.038f));
        handR = Part("Hand", elR, sphereLow, skinMat, new Vector3(0, -0.28f, 0.005f), new Vector3(0.024f, 0.065f, 0.038f));
        // legs (long, like a fashion doll)
        hipL = Pivot("HipL", hips, new Vector3(-0.072f, 0.0f, 0)); hipR = Pivot("HipR", hips, new Vector3(0.072f, 0.0f, 0));
        var thigh = Limb(0.43f, 0.068f, 0.058f, 0.043f); var calf = Limb(0.42f, 0.043f, 0.045f, 0.021f);
        Part("Thigh", hipL, thigh, skinMat, Vector3.zero, Vector3.one); Part("Thigh", hipR, thigh, skinMat, Vector3.zero, Vector3.one);
        knL = Pivot("KneeL", hipL, new Vector3(0, -0.43f, 0)); knR = Pivot("KneeR", hipR, new Vector3(0, -0.43f, 0));
        Part("Calf", knL, calf, skinMat, Vector3.zero, Vector3.one); Part("Calf", knR, calf, skinMat, Vector3.zero, Vector3.one);
        foreach (var kn in new[] { knL, knR }) Part("Knee", kn, sphereLow, skinMat, new Vector3(0, 0.005f, 0.004f), new Vector3(0.043f, 0.05f, 0.045f));
        foreach (var hp in new[] { hipL, hipR }) Part("HipJoint", hp, sphereLow, skinMat, Vector3.zero, new Vector3(0.068f, 0.075f, 0.07f));
        shoeL = Shoe(knL); shoeR = Shoe(knR);
        outfitRoot = Pivot("Outfit", hips, Vector3.zero);
    }

    // high heel: pointed foot (doll feet), sole and a thin heel
    Renderer Shoe(Transform knee)
    {
        var f = Pivot("Foot", knee, new Vector3(0, -0.42f, 0));
        var shoeMat = Mat(Color.white, 0.7f);
        var r = Part("Shoe", f, sphereLow, shoeMat, new Vector3(0, -0.025f, 0.05f), new Vector3(0.03f, 0.026f, 0.085f), new Vector3(30f, 0, 0));
        Part("Ankle", f, sphereLow, skinMat, new Vector3(0, 0.01f, 0), Vector3.one * 0.022f);
        Part("Heel", f, Lathe(new[] { new Vector2(0, 0), new Vector2(0.012f, 0), new Vector2(0.007f, -0.07f), new Vector2(0, -0.072f) }, 10), shoeMat,
             new Vector3(0, -0.01f, -0.025f), Vector3.one);
        return r;
    }

    // long curly blonde hair: a smooth cap and many spiral curls, merged into one mesh
    void BuildHair()
    {
        var ci = new List<CombineInstance>();
        System.Action<Vector3, float> Ball = (p, r) =>
            ci.Add(new CombineInstance { mesh = sphereLow, transform = Matrix4x4.TRS(p, Quaternion.identity, Vector3.one * r) });
        Vector3 hc = new Vector3(0, 0.105f, 0);   // head centre (head pivot space)
        // cap over the top and the back of the head (the face stays free)
        ci.Add(new CombineInstance { mesh = sphereHi, transform = Matrix4x4.TRS(hc + new Vector3(0, 0.018f, -0.014f), Quaternion.Euler(-12f, 0, 0), new Vector3(0.112f, 0.13f, 0.116f)) });
        var rnd = new System.Random(7);
        // curls around the back and the sides, falling down to the middle of the back
        for (int k = 0; k < 30; k++)
        {
            float ang = Mathf.Lerp(65f, 295f, k / 29f) + (float)(rnd.NextDouble() - 0.5) * 5f;   // 0 = face (front)
            float a = ang * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a));
            float side = Mathf.Abs(Mathf.Sin(a));
            float len = 0.24f + 0.1f * Mathf.Abs(Mathf.Cos(a)) + (float)rnd.NextDouble() * 0.04f;
            Vector3 start = hc + dir * 0.1f + Vector3.up * (0.04f + 0.02f * (float)rnd.NextDouble());
            int n = 24; float twist = (float)rnd.NextDouble() * 6f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)(n - 1);
                float out_ = 0.098f + 0.018f * Mathf.Sin(Mathf.Min(1f, t * 2.2f) * Mathf.PI * 0.5f) + 0.01f * t;
                Vector3 c = hc + dir * out_ + Vector3.up * (0.04f - len * t);
                // the hair lies on the back: push curls behind the shoulders backwards
                if (c.y < -0.05f) c += new Vector3(0, 0, -0.03f * (1f - side));
                float sp = t * 16f + twist;
                Vector3 tan = Vector3.Cross(Vector3.up, dir);
                c += (tan * Mathf.Cos(sp) + dir * Mathf.Sin(sp)) * 0.013f;
                Ball(c, Mathf.Lerp(0.03f, 0.019f, t) + 0.003f * Mathf.Sin(sp));
            }
            if (k == 0) Ball(start, 0.05f);
        }
        // volume on top and soft curly bangs at the sides of the face
        for (int i = 0; i < 9; i++)
        {
            float a = Mathf.Lerp(-70f, 70f, i / 8f) * Mathf.Deg2Rad;
            Ball(hc + new Vector3(Mathf.Sin(a) * 0.085f, 0.1f + 0.01f * Mathf.Cos(a * 3f), Mathf.Cos(a) * 0.055f), 0.05f);
        }
        foreach (float s in new[] { -1f, 1f })
            for (int i = 0; i < 6; i++)
            {
                float t = i / 5f;
                Ball(hc + new Vector3(s * (0.093f + 0.012f * Mathf.Sin(t * 8f)), 0.06f - t * 0.17f, 0.045f - t * 0.02f), 0.042f - t * 0.01f);
            }
        var hm = new Mesh(); hm.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        hm.CombineMeshes(ci.ToArray(), true, true); hm.RecalculateBounds();
        Part("Hair", head, hm, hairMat, Vector3.zero, Vector3.one);
    }

    // ================= outfits =================
    public void SetOutfit(Outfit o)
    {
        current = o;
        for (int i = outfitRoot.childCount - 1; i >= 0; i--) Destroy(outfitRoot.GetChild(i).gameObject);
        foreach (Transform tr in new[] { chest, head }) for (int i = tr.childCount - 1; i >= 0; i--) if (tr.GetChild(i).name.StartsWith("Acc_")) Destroy(tr.GetChild(i).gameObject);
        foreach (var e in new[] { elL, elR }) for (int i = e.childCount - 1; i >= 0; i--) if (e.GetChild(i).name.StartsWith("Acc_")) Destroy(e.GetChild(i).gameObject);
        var top = Mat(o.top, 0.5f); var sk = Mat(o.skirt, o.tutuLayers > 0 ? 0.2f : 0.55f);
        torsoLow.sharedMaterial = top;
        // bodice over the chest; strapless unless highNeck
        var bodice = new[] { new Vector2(0.098f, 0.2f), new Vector2(0.106f, 0.26f), new Vector2(0.124f, 0.32f), new Vector2(0.126f, 0.37f), new Vector2(0.123f, 0.39f), new Vector2(0.0f, 0.391f) };
        Part("Bodice", outfitRoot, Lathe(bodice, 28, 1f, 0.7f), top, Vector3.zero, Vector3.one);
        if (o.highNeck)
            Part("HighNeck", outfitRoot, Lathe(new[] { new Vector2(0.131f, 0.37f), new Vector2(0.133f, 0.44f), new Vector2(0.104f, 0.483f), new Vector2(0.046f, 0.5f), new Vector2(0, 0.505f) }, 28, 1.26f, 0.7f), top, Vector3.zero, Vector3.one);
        // skirt from the waist down
        float wY = 0.2f, L = o.skirtLen;
        if (o.tutuLayers > 0)
        {
            for (int k = 0; k < o.tutuLayers; k++)
            {
                float y0 = wY - 0.04f - k * 0.05f, r = o.hem - k * 0.02f;
                var prof = new[] { new Vector2(0.11f, y0 + 0.06f), new Vector2(0.15f, y0), new Vector2(r, y0 - 0.12f - k * 0.05f), new Vector2(r * 0.97f, y0 - 0.14f - k * 0.05f), new Vector2(0.1f, y0 - 0.02f) };
                Part("Tutu", outfitRoot, Lathe(prof, 40), Mat(Color.Lerp(o.skirt, Color.white, k * 0.12f), 0.15f), Vector3.zero, Vector3.one);
            }
        }
        else
        {
            float hipY = wY - 0.17f;
            var prof = new List<Vector2> { new Vector2(0, wY + 0.005f), new Vector2(0.108f, wY + 0.005f), new Vector2(0.142f, hipY + 0.06f), new Vector2(0.152f, hipY) };
            int n = 8;
            for (int i = 1; i <= n; i++)
            {
                float t = i / (float)n;
                float r = o.hem > 0.4f ? Mathf.Lerp(0.152f, o.hem, Mathf.Pow(t, 0.8f))                       // ball gown
                        : o.hem > 0.3f && L > 0.9f ? (t < 0.65f ? Mathf.Lerp(0.152f, 0.13f, t / 0.65f) : Mathf.Lerp(0.13f, o.hem, (t - 0.65f) / 0.35f))  // mermaid / flowy
                        : Mathf.Lerp(0.152f, o.hem, t);
                prof.Add(new Vector2(r, Mathf.Lerp(hipY, wY - L, t)));
            }
            prof.Add(new Vector2(prof[prof.Count - 1].x * 0.96f, wY - L - 0.005f));
            Part("Skirt", outfitRoot, Lathe(prof.ToArray(), 40, 1f, o.hem > 0.4f ? 0.95f : 0.82f), sk, Vector3.zero, Vector3.one);
        }
        Part("Belt", outfitRoot, Lathe(new[] { new Vector2(0.108f, wY - 0.015f), new Vector2(0.11f, wY + 0.02f) }, 28, 1f, 0.72f), Mat(o.accent, 0.8f, 0.6f), Vector3.zero, Vector3.one);
        // arms: skin, long gloves or a jacket
        var arm = o.sleeves == 0 ? skinMat : Mat(o.sleeveCol, 0.5f);
        upperArmL.sharedMaterial = upperArmR.sharedMaterial = o.sleeves == 2 ? arm : skinMat;
        foreArmL.sharedMaterial = foreArmR.sharedMaterial = o.sleeves == 0 ? skinMat : arm;
        handL.sharedMaterial = handR.sharedMaterial = o.sleeves == 1 ? arm : skinMat;
        elbowL.sharedMaterial = elbowR.sharedMaterial = o.sleeves == 2 ? arm : skinMat;
        if (o.sleeves == 2)   // jacket body: open blazer over the top
        {
            Part("Jacket", outfitRoot, Lathe(new[] { new Vector2(0.14f, 0.05f), new Vector2(0.118f, 0.2f), new Vector2(0.14f, 0.33f), new Vector2(0.142f, 0.44f), new Vector2(0.11f, 0.48f), new Vector2(0.05f, 0.5f) }, 28, 1.22f, 0.78f), arm, new Vector3(0, 0, -0.01f), Vector3.one);
            foreach (float s in new[] { -1f, 1f }) Part("Acc_Lapel", outfitRoot, sphereLow, arm, new Vector3(s * 0.045f, 0.36f, 0.095f), new Vector3(0.03f, 0.09f, 0.012f), new Vector3(0, 0, s * 18f));
        }
        var shoe = Mat(o.shoes, 0.8f);
        foreach (var r in new[] { shoeL, shoeR }) foreach (var rr in r.transform.parent.GetComponentsInChildren<Renderer>()) if (rr.name != "Ankle") rr.sharedMaterial = shoe;
        // accessories
        var gold = Mat(new Color(1f, 0.82f, 0.35f), 0.85f, 0.8f);
        if (o.necklace)
            for (int i = 0; i < 13; i++)
            {
                float a = Mathf.Lerp(-80f, 80f, i / 12f) * Mathf.Deg2Rad;
                Part("Acc_Pearl", chest, sphereLow, i % 2 == 0 ? gold : Mat(Color.white, 0.9f), new Vector3(Mathf.Sin(a) * 0.058f, 0.47f - 0.025f * Mathf.Cos(a), Mathf.Cos(a) * 0.05f + 0.006f), Vector3.one * 0.016f);
            }
        if (o.tiara)
        {
            for (int i = 0; i < 9; i++)
            {
                float a = Mathf.Lerp(-55f, 55f, i / 8f) * Mathf.Deg2Rad; float h = 0.02f + 0.03f * Mathf.Cos(a * 2.5f);
                Part("Acc_Tiara", head, sphereLow, gold, new Vector3(Mathf.Sin(a) * 0.098f, 0.205f, Mathf.Cos(a) * 0.055f + 0.012f), new Vector3(0.016f, h, 0.01f));
            }
            Part("Acc_Gem", head, sphereLow, Mat(new Color(1f, 0.35f, 0.7f), 0.95f), new Vector3(0, 0.24f, 0.072f), Vector3.one * 0.02f);
        }
        if (o.sunglasses)
        {
            var dark = Mat(new Color(0.12f, 0.05f, 0.1f), 0.95f);
            foreach (float s in new[] { -1f, 1f }) Part("Acc_Lens", head, sphereLow, dark, new Vector3(s * 0.037f, 0.112f, 0.1f), new Vector3(0.034f, 0.026f, 0.012f));
            Part("Acc_Bridge", head, sphereLow, gold, new Vector3(0, 0.118f, 0.108f), new Vector3(0.02f, 0.004f, 0.004f));
        }
        if (o.hat)
        {
            var hm = Mat(new Color(0.98f, 0.92f, 0.78f), 0.3f);
            Part("Acc_HatBrim", head, Lathe(new[] { new Vector2(0, 0.19f), new Vector2(0.24f, 0.17f), new Vector2(0.25f, 0.162f), new Vector2(0, 0.18f) }, 36), hm, new Vector3(0, 0, -0.01f), Vector3.one, new Vector3(-8f, 0, 0));
            Part("Acc_HatTop", head, Lathe(new[] { new Vector2(0.11f, 0.18f), new Vector2(0.108f, 0.25f), new Vector2(0.07f, 0.27f), new Vector2(0, 0.272f) }, 28), hm, new Vector3(0, 0, -0.01f), Vector3.one, new Vector3(-8f, 0, 0));
            Part("Acc_HatBand", head, Lathe(new[] { new Vector2(0.112f, 0.18f), new Vector2(0.111f, 0.205f) }, 28), Mat(o.top, 0.5f), new Vector3(0, 0, -0.01f), Vector3.one, new Vector3(-8f, 0, 0));
        }
        if (o.bag)
        {
            var bm = Mat(o.accent, 0.75f);
            Part("Acc_Bag", elL, sphereLow, bm, new Vector3(0, -0.36f, 0.03f), new Vector3(0.07f, 0.06f, 0.035f));
            Part("Acc_BagHandle", elL, Lathe(new[] { new Vector2(0.05f, 0), new Vector2(0.056f, 0), new Vector2(0.056f, 0.006f), new Vector2(0.05f, 0.006f) }, 20), gold, new Vector3(0, -0.31f, 0.03f), Vector3.one, new Vector3(0, 0, 90f));
        }
        // earrings
        foreach (float s in new[] { -1f, 1f }) Part("Acc_Earring", head, sphereLow, gold, new Vector3(s * 0.1f, 0.065f, 0.0f), Vector3.one * 0.014f);
        SetLayer();
    }

    void SetLayer() { foreach (var t in GetComponentsInChildren<Transform>(true)) if (t != transform) t.gameObject.layer = Layer; }
    public void SetSad(bool on)
    {
        var tx = on && faceSadTex != null ? faceSadTex : faceTex;
        if (faceMat != null && tx != null) { faceMat.SetTexture("_BaseMap", tx); faceMat.mainTexture = tx; faceMat.SetTexture("_EmissionMap", tx); }
    }
    public void SetVisible(bool v) { foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled = v; }

    // ================= animation =================
    void Update()
    {
        if (hips == null) return;
        float dt = Time.deltaTime; idleT += dt;
        float s = Mathf.Clamp(speed, 0f, 2f);
        if (s > 0.05f) phase += dt * (catwalk ? 5.5f : 6.5f + s * 2.5f);
        float amp = Mathf.Clamp01(s);
        float sw = Mathf.Sin(phase) * amp;
        float legA = (catwalk ? 24f : 30f) * (s > 1.2f ? 1.25f : 1f);
        // legs: forward = negative x rotation; knees bend backwards = positive
        float inward = catwalk ? 4f : 0f;   // catwalk: feet cross a little
        hipL.localRotation = Quaternion.Euler(-sw * legA, 0, -inward);
        hipR.localRotation = Quaternion.Euler(sw * legA, 0, inward);
        knL.localRotation = Quaternion.Euler(amp * (8f + 30f * Mathf.Max(0f, Mathf.Sin(phase - 1.4f))), 0, 0);
        knR.localRotation = Quaternion.Euler(amp * (8f + 30f * Mathf.Max(0f, Mathf.Sin(phase + Mathf.PI - 1.4f))), 0, 0);
        // body: small bob, hip sway (much more on the runway)
        float bob = Mathf.Abs(Mathf.Cos(phase)) * 0.018f * amp;
        hips.localPosition = new Vector3(0, 0.92f + bob - (1f - Mathf.Cos(Mathf.Abs(sw) * legA * Mathf.Deg2Rad)) * 0.43f, 0);
        float sway = Mathf.Sin(phase) * (catwalk ? 7f : 3f) * amp;
        hips.localRotation = Quaternion.Euler(0, sway * (catwalk ? 1.2f : 0.6f), sway);
        chest.localRotation = Quaternion.Euler(0, -sway * 0.8f, -sway * 1.3f);
        // arms swing opposite to the legs; idle: relaxed, breathing
        float breathe = Mathf.Sin(idleT * 1.6f) * 1.2f;
        float armA = catwalk ? 14f : 22f;
        Quaternion aL = Quaternion.Euler(sw * armA, 0, -8f - breathe * 0.3f), aR = Quaternion.Euler(-sw * armA, 0, 8f + breathe * 0.3f);
        Quaternion eL = Quaternion.Euler(-12f - 10f * amp, 0, 0), eR = eL;
        Quaternion hd = Quaternion.Euler(breathe * 0.5f, 0, 0);
        still = s > 0.05f ? 0f : still + dt;
        if (pose || (still > 1.2f && !cheer && !sad))   // right hand on the hip, head tilted, left arm relaxed
        {
            aR = Quaternion.Euler(8f, 0, 48f); eR = Quaternion.Euler(-25f, 0, -105f);
            aL = Quaternion.Euler(-5f, 0, -12f); eL = Quaternion.Euler(-18f, 0, 0);
            hips.localRotation = Quaternion.Euler(0, 0, 6f); chest.localRotation = Quaternion.Euler(0, 0, -9f);
            hipR.localRotation = Quaternion.Euler(-6f, 0, 6f); knR.localRotation = Quaternion.Euler(14f, 0, 0);
            hd = Quaternion.Euler(-4f, 0, 9f);
        }
        if (cheer)
        {
            float w = Mathf.Sin(idleT * 9f) * 12f;
            aL = Quaternion.Euler(0, 0, -150f - w); aR = Quaternion.Euler(0, 0, 150f + w);
            eL = eR = Quaternion.Euler(-10f, 0, 0); hd = Quaternion.Euler(-12f, 0, 0);
        }
        if (sad)   // hands up to the face, head down: crying
        {
            float sob = Mathf.Sin(idleT * 7f) * 3f;
            aL = Quaternion.Euler(-62f + sob, 0, 20f); aR = Quaternion.Euler(-62f + sob, 0, -20f);
            eL = Quaternion.Euler(-112f, 0, 0); eR = Quaternion.Euler(-112f, 0, 0);
            hd = Quaternion.Euler(20f + sob, 0, 0);
        }
        float k = 1f - Mathf.Exp(-dt * 12f);
        shL.localRotation = Quaternion.Slerp(shL.localRotation, aL, k); shR.localRotation = Quaternion.Slerp(shR.localRotation, aR, k);
        elL.localRotation = Quaternion.Slerp(elL.localRotation, eL, k); elR.localRotation = Quaternion.Slerp(elR.localRotation, eR, k);
        head.localRotation = Quaternion.Slerp(head.localRotation, hd, k);
    }
}
