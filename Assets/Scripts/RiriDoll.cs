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
    Transform model, hips, chest, head, shL, shR, elL, elR, hipL, hipR, knL, knR, outfitRoot, outfitTop;
    Renderer torsoLow, shoeL, shoeR;
    SkinnedMeshRenderer body;   // the whole skin (torso, neck, arms, hands, legs) is ONE smooth skinned mesh
    Material skinMat, hairMat, faceMat;
    float still;
    float phase, idleT;

    static readonly Color Skin = new Color(0.99f, 0.77f, 0.63f);   // same colour as the face texture
    static readonly Color Blonde = new Color(0.99f, 0.86f, 0.50f);

    // Animator (Assets/Animations/Riri.controller): plays the keyframe clips on the joints built below.
    // If there is no Animator, the old animation written in code (further down) is used instead.
    Animator anim;
    bool UseAnimator { get { return anim != null && anim.runtimeAnimatorController != null && anim.enabled; } }

    void Awake()
    {
        Build(); SetOutfit(Casual);
        anim = GetComponent<Animator>();
        if (anim != null) { anim.cullingMode = AnimatorCullingMode.AlwaysAnimate; anim.applyRootMotion = false; anim.Rebind(); }   // bind the clips to the joints we just made
    }

    // doll moves (keys 1-6): Dance, Wave, Kiss, Twirl, PhotoPose, Sit - states of the Animator
    public static readonly string[] Moves = { "Dance", "Wave", "Kiss", "Twirl", "PhotoPose", "Sit" };
    public void PlayMove(int i)
    {
        if (UseAnimator && i >= 0 && i < Moves.Length) anim.CrossFadeInFixedTime(Moves[i], 0.25f);
    }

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
    static Mesh sphereLow, sphereMid, sphereHi;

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
        if (sphereLow == null) { sphereLow = Sphere(10, 7); sphereMid = Sphere(22, 14); sphereHi = Sphere(40, 28); }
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
        chest = Pivot("Chest", hips, Vector3.zero);
        // head: big doll head with the painted face
        head = Pivot("Head", chest, new Vector3(0, 0.565f, 0.012f));
        Part("Face", head, sphereHi, faceMat, new Vector3(0, 0.105f, 0), new Vector3(0.106f, 0.118f, 0.108f));
        foreach (float s in new[] { -1f, 1f })
            Part("Ear", head, sphereLow, skinMat, new Vector3(s * 0.1f, 0.1f, -0.005f), new Vector3(0.018f, 0.03f, 0.022f));
        BuildHair();
        // arms
        shL = Pivot("ShoulderL", chest, new Vector3(-0.142f, 0.438f, -0.005f));
        shR = Pivot("ShoulderR", chest, new Vector3(0.142f, 0.438f, -0.005f));
        elL = Pivot("ElbowL", shL, new Vector3(0, -0.27f, 0)); elR = Pivot("ElbowR", shR, new Vector3(0, -0.27f, 0));
        // legs (long, like a fashion doll)
        hipL = Pivot("HipL", hips, new Vector3(-0.068f, 0.0f, 0)); hipR = Pivot("HipR", hips, new Vector3(0.068f, 0.0f, 0));
        knL = Pivot("KneeL", hipL, new Vector3(0, -0.43f, 0)); knR = Pivot("KneeR", hipR, new Vector3(0, -0.43f, 0));
        shoeL = Shoe(knL); shoeR = Shoe(knR);
        BuildBody();
        outfitRoot = Pivot("Outfit", hips, Vector3.zero);
        outfitTop = Pivot("OutfitTop", chest, Vector3.zero);   // tops follow the chest bone (it turns a little when she walks or poses)
    }

    // =====================================================================
    // THE BODY: one seamless skinned mesh (no gaps at the shoulders, hips, elbows or knees)
    //  1) The body is described as a signed distance field (SDF): a function that gives, for any point,
    //     how far it is from the skin (negative = inside). Torso, neck, arms, hands and legs are simple
    //     shapes (tapered capsules, an elliptic torso) joined with a SMOOTH UNION, so they melt into
    //     each other like one piece of plastic (like the doll on the magazine covers).
    //  2) The surface where the SDF is 0 is turned into triangles on a voxel grid (surface nets,
    //     a simpler relative of marching cubes). Normals come from the SDF gradient -> smooth shading.
    //  3) Skinning: every vertex gets weights for the 4 nearest bones (hips, chest, head, shoulders,
    //     elbows, hips, knees), so when the Animator turns a bone the skin bends smoothly around the joint.
    //  The mesh is made in an "A-pose" (arms and legs a little apart) so the limbs do not melt into the body.
    // =====================================================================
    struct Seg { public Vector3 a, b; public float ra, rb; public int bone; }

    static float SMin(float a, float b, float k)   // smooth minimum = smooth union of two shapes
    {
        float h = Mathf.Clamp01(0.5f + 0.5f * (b - a) / k);
        return Mathf.Lerp(b, a, h) - k * h * (1f - h);
    }
    static float SegDist(Vector3 p, Seg s, out float t)   // distance to a tapered capsule
    {
        Vector3 ba = s.b - s.a;
        t = Mathf.Clamp01(Vector3.Dot(p - s.a, ba) / Vector3.Dot(ba, ba));
        return (p - (s.a + ba * t)).magnitude - Mathf.Lerp(s.ra, s.rb, t);
    }

    // torso radius at height y above the hips joint (the cross-section is an ellipse, wider than deep)
    static readonly Vector2[] TorsoR = { new Vector2(-0.09f, 0.06f), new Vector2(-0.05f, 0.112f), new Vector2(0.02f, 0.126f), new Vector2(0.1f, 0.118f),
        new Vector2(0.2f, 0.09f), new Vector2(0.26f, 0.098f), new Vector2(0.32f, 0.113f), new Vector2(0.37f, 0.118f), new Vector2(0.42f, 0.12f),
        new Vector2(0.45f, 0.112f), new Vector2(0.47f, 0.096f), new Vector2(0.49f, 0.07f), new Vector2(0.505f, 0.045f), new Vector2(0.515f, 0.03f) };
    const float TorsoSX = 1.1f, TorsoSZ = 0.66f;
    static float TorsoRadius(float y)
    {
        if (y <= TorsoR[0].x) return TorsoR[0].y;
        for (int i = 0; i + 1 < TorsoR.Length; i++)
            if (y <= TorsoR[i + 1].x) return Mathf.Lerp(TorsoR[i].y, TorsoR[i + 1].y, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(TorsoR[i].x, TorsoR[i + 1].x, y)));
        return TorsoR[TorsoR.Length - 1].y;
    }
    float TorsoSDF(Vector3 q)   // q = point relative to the hips joint
    {
        float y0 = TorsoR[0].x, y1 = TorsoR[TorsoR.Length - 1].x;
        float e = Mathf.Sqrt(q.x * q.x / (TorsoSX * TorsoSX) + q.z * q.z / (TorsoSZ * TorsoSZ));
        float dr = (e - TorsoRadius(Mathf.Clamp(q.y, y0, y1))) * 0.75f;
        float dy = Mathf.Max(y0 - q.y, q.y - y1, 0f);
        return dy > 0f ? Mathf.Sqrt(Mathf.Max(dr, 0f) * Mathf.Max(dr, 0f) + dy * dy) : dr;
    }

    Vector3 hipsRest; Seg[] segs;
    float BodySDF(Vector3 p)
    {
        float d = TorsoSDF(p - hipsRest), t;
        for (int i = 0; i < segs.Length; i++)
        {
            float k = segs[i].bone == 2 ? 0.03f : segs[i].bone == 3 || segs[i].bone == 5 ? 0.035f : segs[i].bone >= 7 ? 0.03f : 0.012f;   // neck, upper arms and legs melt into the torso
            d = SMin(d, SegDist(p, segs[i], out t), k);
        }
        return d;
    }

    void BuildBody()
    {
        // ---- 1. put the skeleton in the A-pose (arms 45 degrees out, legs 8 degrees apart) ----
        Transform[] limbs = { shL, shR, hipL, hipR };
        float[] angle = { 45f, 45f, 8f, 8f };
        Transform[] child = { elL, elR, knL, knR };
        for (int i = 0; i < 4; i++)
        {
            // pick the sign that moves the limb AWAY from the middle of the body
            limbs[i].localRotation = Quaternion.Euler(0, 0, angle[i]);
            float side = Mathf.Sign(model.InverseTransformPoint(limbs[i].position).x);
            if (model.InverseTransformPoint(child[i].position).x * side < model.InverseTransformPoint(limbs[i].position).x * side)
                limbs[i].localRotation = Quaternion.Euler(0, 0, -angle[i]);
        }
        System.Func<Transform, Vector3> M = tr => model.InverseTransformPoint(tr.position);
        System.Func<Transform, float, Vector3> Down = (tr, len) => model.InverseTransformPoint(tr.position + tr.rotation * Vector3.down * len);
        hipsRest = M(hips);
        // bones: 0 hips, 1 chest, 2 head, 3 shoulderL, 4 elbowL, 5 shoulderR, 6 elbowR, 7 hipL, 8 kneeL, 9 hipR, 10 kneeR
        Transform[] bones = { hips, chest, head, shL, elL, shR, elR, hipL, knL, hipR, knR };
        var list = new List<Seg>
        {
            new Seg { a = hipsRest + new Vector3(0, 0.45f, 0.004f), b = hipsRest + new Vector3(0, 0.61f, 0.012f), ra = 0.04f, rb = 0.033f, bone = 2 },   // neck
        };
        foreach (var arm in new[] { (shL, elL, 3), (shR, elR, 5) })
        {
            Vector3 s = M(arm.Item1), e = M(arm.Item2), w = Down(arm.Item2, 0.235f), h = Down(arm.Item2, 0.33f);
            list.Add(new Seg { a = s + (s - e).normalized * 0.005f, b = e, ra = 0.047f, rb = 0.032f, bone = arm.Item3 });   // upper arm
            list.Add(new Seg { a = e, b = w, ra = 0.033f, rb = 0.021f, bone = arm.Item3 + 1 });                            // forearm
            list.Add(new Seg { a = w, b = h, ra = 0.022f, rb = 0.02f, bone = arm.Item3 + 1 });                             // hand
        }
        foreach (var leg in new[] { (hipL, knL, 7), (hipR, knR, 9) })
        {
            Vector3 hp = M(leg.Item1), kn = M(leg.Item2), calf = Down(leg.Item2, 0.13f), ankle = Down(leg.Item2, 0.42f);
            list.Add(new Seg { a = hp + Vector3.up * 0.02f, b = kn, ra = 0.078f, rb = 0.05f, bone = leg.Item3 });           // thigh
            list.Add(new Seg { a = kn, b = calf, ra = 0.05f, rb = 0.057f, bone = leg.Item3 + 1 });                         // knee -> calf
            list.Add(new Seg { a = calf, b = ankle, ra = 0.057f, rb = 0.023f, bone = leg.Item3 + 1 });                     // calf -> ankle
        }
        segs = list.ToArray();

        // ---- 2. sample the SDF on a grid and build the surface (surface nets) ----
        const float cell = 0.009f;
        Vector3 lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue), hi = -lo;
        foreach (var s in segs) { lo = Vector3.Min(lo, Vector3.Min(s.a, s.b)); hi = Vector3.Max(hi, Vector3.Max(s.a, s.b)); }
        lo = Vector3.Min(lo, hipsRest + new Vector3(-0.15f, -0.1f, -0.1f)); hi = Vector3.Max(hi, hipsRest + new Vector3(0.15f, 0.6f, 0.1f));
        lo -= Vector3.one * 0.1f; hi += Vector3.one * 0.1f;
        int nx = Mathf.CeilToInt((hi.x - lo.x) / cell) + 1, ny = Mathf.CeilToInt((hi.y - lo.y) / cell) + 1, nz = Mathf.CeilToInt((hi.z - lo.z) / cell) + 1;
        var f = new float[nx * ny * nz];
        System.Func<int, int, int, int> I = (x, y, z) => (z * ny + y) * nx + x;
        for (int z = 0; z < nz; z++) for (int y = 0; y < ny; y++) for (int x = 0; x < nx; x++)
                    f[I(x, y, z)] = BodySDF(lo + new Vector3(x, y, z) * cell);

        var verts = new List<Vector3>();
        var cellVert = new int[nx * ny * nz];
        for (int i = 0; i < cellVert.Length; i++) cellVert[i] = -1;
        int[,] corners = { { 0, 0, 0 }, { 1, 0, 0 }, { 0, 1, 0 }, { 1, 1, 0 }, { 0, 0, 1 }, { 1, 0, 1 }, { 0, 1, 1 }, { 1, 1, 1 } };
        int[,] edges = { { 0, 1 }, { 2, 3 }, { 4, 5 }, { 6, 7 }, { 0, 2 }, { 1, 3 }, { 4, 6 }, { 5, 7 }, { 0, 4 }, { 1, 5 }, { 2, 6 }, { 3, 7 } };
        var cv = new float[8];
        for (int z = 0; z < nz - 1; z++) for (int y = 0; y < ny - 1; y++) for (int x = 0; x < nx - 1; x++)
                {
                    int inside = 0;
                    for (int c = 0; c < 8; c++) { cv[c] = f[I(x + corners[c, 0], y + corners[c, 1], z + corners[c, 2])]; if (cv[c] < 0) inside++; }
                    if (inside == 0 || inside == 8) continue;
                    // the vertex of this cell = average of the points where the surface crosses the cell's edges
                    Vector3 sum = Vector3.zero; int n = 0;
                    for (int e = 0; e < 12; e++)
                    {
                        int c0 = edges[e, 0], c1 = edges[e, 1];
                        if ((cv[c0] < 0) == (cv[c1] < 0)) continue;
                        float tt = cv[c0] / (cv[c0] - cv[c1]);
                        sum += Vector3.Lerp(new Vector3(corners[c0, 0], corners[c0, 1], corners[c0, 2]), new Vector3(corners[c1, 0], corners[c1, 1], corners[c1, 2]), tt); n++;
                    }
                    cellVert[I(x, y, z)] = verts.Count;
                    verts.Add(lo + (new Vector3(x, y, z) + sum / n) * cell);
                }
        // one quad for every grid edge that crosses the surface, made from the 4 cells around that edge
        var tris = new List<int>();
        System.Action<int, int, int, int> Quad = (a, b, c, dd) =>
        {
            if (a < 0 || b < 0 || c < 0 || dd < 0) return;
            AddTri(verts, tris, a, b, c); AddTri(verts, tris, a, c, dd);
        };
        for (int z = 1; z < nz - 1; z++) for (int y = 1; y < ny - 1; y++) for (int x = 1; x < nx - 1; x++)
                {
                    bool s0 = f[I(x, y, z)] < 0;
                    if (s0 != (f[I(x + 1, y, z)] < 0)) Quad(cellVert[I(x, y - 1, z - 1)], cellVert[I(x, y, z - 1)], cellVert[I(x, y, z)], cellVert[I(x, y - 1, z)]);
                    if (s0 != (f[I(x, y + 1, z)] < 0)) Quad(cellVert[I(x - 1, y, z - 1)], cellVert[I(x, y, z - 1)], cellVert[I(x, y, z)], cellVert[I(x - 1, y, z)]);
                    if (s0 != (f[I(x, y, z + 1)] < 0)) Quad(cellVert[I(x - 1, y - 1, z)], cellVert[I(x, y - 1, z)], cellVert[I(x, y, z)], cellVert[I(x - 1, y, z)]);
                }

        // ---- 3. normals (SDF gradient), bone weights and parts (submeshes) ----
        var normals = new Vector3[verts.Count];
        var weights = new BoneWeight[verts.Count];
        var part = new int[verts.Count];   // 0 skin, 1 upper arm, 2 forearm, 3 hand
        const float eps = 0.002f;
        for (int i = 0; i < verts.Count; i++)
        {
            Vector3 p = verts[i];
            normals[i] = new Vector3(BodySDF(p + Vector3.right * eps) - BodySDF(p - Vector3.right * eps),
                                     BodySDF(p + Vector3.up * eps) - BodySDF(p - Vector3.up * eps),
                                     BodySDF(p + Vector3.forward * eps) - BodySDF(p - Vector3.forward * eps)).normalized;
            weights[i] = Weights(p, out part[i]);
        }
        var sub = new List<int>[4]; for (int i = 0; i < 4; i++) sub[i] = new List<int>();
        for (int i = 0; i < tris.Count; i += 3)
        {
            int pt = Mathf.Max(part[tris[i]], Mathf.Max(part[tris[i + 1]], part[tris[i + 2]]));
            sub[pt].Add(tris[i]); sub[pt].Add(tris[i + 1]); sub[pt].Add(tris[i + 2]);
        }
        var m = new Mesh { name = "RiriBody" };
        if (verts.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        m.SetVertices(verts); m.normals = normals; m.boneWeights = weights;
        m.subMeshCount = 4; for (int i = 0; i < 4; i++) m.SetTriangles(sub[i], i);
        m.RecalculateBounds();

        var go = new GameObject("Body");
        go.transform.SetParent(model, false);
        body = go.AddComponent<SkinnedMeshRenderer>();
        var bind = new Matrix4x4[bones.Length];
        for (int i = 0; i < bones.Length; i++) bind[i] = bones[i].worldToLocalMatrix * go.transform.localToWorldMatrix;   // bind pose = the A-pose
        m.bindposes = bind;
        body.sharedMesh = m; body.bones = bones; body.rootBone = hips; body.updateWhenOffscreen = true;
        body.sharedMaterials = new[] { skinMat, skinMat, skinMat, skinMat };

        // ---- 4. back to the normal standing pose (the Animator takes over from here) ----
        foreach (var l in limbs) l.localRotation = Quaternion.identity;
    }

    // how much a point of the torso follows the chest bone (0 = only the hips, 1 = only the chest).
    // Below the waist (y < 0.22) everything follows the hips, so the waist never splits.
    static float TorsoUp(float y) { return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.22f, 0.38f, y)); }

    // tops (bodice, high neck, jacket) are skinned like the body: the bottom follows the hips, the top the chest,
    // so the top and the skirt stay together at the belly when Riri twists or poses
    void SkinTorso(Renderer r)
    {
        var go = r.gameObject; var mf = go.GetComponent<MeshFilter>();
        var mesh = Instantiate(mf.sharedMesh); var mat = r.sharedMaterial;
        var v = mesh.vertices; Vector3 off = go.transform.localPosition;
        var bw = new BoneWeight[v.Length];
        for (int i = 0; i < v.Length; i++)
        {
            v[i] += off;
            float up = TorsoUp(v[i].y);
            bw[i] = new BoneWeight { boneIndex0 = 0, weight0 = 1f - up, boneIndex1 = 1, weight1 = up };
        }
        mesh.vertices = v; mesh.boneWeights = bw;
        mesh.bindposes = new[] { Matrix4x4.identity, Matrix4x4.identity };   // in the rest pose hips, chest and this part share the same frame
        DestroyImmediate(r); DestroyImmediate(mf);
        go.transform.SetParent(outfitRoot, false); go.transform.localPosition = Vector3.zero;
        var smr = go.AddComponent<SkinnedMeshRenderer>();
        smr.sharedMesh = mesh; smr.bones = new[] { hips, chest }; smr.rootBone = hips; smr.sharedMaterial = mat; smr.updateWhenOffscreen = true;
    }

    // keep the winding so the triangle faces outwards (same direction as the SDF gradient)
    void AddTri(List<Vector3> v, List<int> t, int a, int b, int c)
    {
        Vector3 n = Vector3.Cross(v[b] - v[a], v[c] - v[a]);
        if (n.sqrMagnitude < 1e-14f) return;
        Vector3 ctr = (v[a] + v[b] + v[c]) / 3f, e = Vector3.one * 0.002f;
        Vector3 g = new Vector3(BodySDF(ctr + new Vector3(e.x, 0, 0)) - BodySDF(ctr - new Vector3(e.x, 0, 0)),
                                BodySDF(ctr + new Vector3(0, e.y, 0)) - BodySDF(ctr - new Vector3(0, e.y, 0)),
                                BodySDF(ctr + new Vector3(0, 0, e.z)) - BodySDF(ctr - new Vector3(0, 0, e.z)));
        if (Vector3.Dot(n, g) < 0) { t.Add(a); t.Add(c); t.Add(b); } else { t.Add(a); t.Add(b); t.Add(c); }
    }

    // bone weights: the closer a bone's shape is to the vertex, the more the vertex follows that bone
    BoneWeight Weights(Vector3 p, out int part)
    {
        var w = new float[11];
        float t;
        // torso: hips (lower) and chest (upper), split softly at the waist
        float dT = Mathf.Max(TorsoSDF(p - hipsRest), 0f) + 0.004f;
        float up = TorsoUp(p.y - hipsRest.y);
        w[0] += (1f - up) / Mathf.Pow(dT, 4f); w[1] += up / Mathf.Pow(dT, 4f);
        part = 0; float bestArm = float.MaxValue;
        for (int i = 0; i < segs.Length; i++)
        {
            float d = Mathf.Max(SegDist(p, segs[i], out t), 0f) + 0.004f;
            w[segs[i].bone] += 1f / Mathf.Pow(d, 4f);
            bool armBone = segs[i].bone >= 3 && segs[i].bone <= 6;
            if (armBone && d < bestArm && d < dT)
            {
                bestArm = d;
                bool upper = segs[i].bone == 3 || segs[i].bone == 5;
                part = upper ? 1 : (segs[i].ra < 0.025f ? 3 : 2);   // the hand segment is the thin one
            }
        }
        // keep the 4 biggest weights
        var idx = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        idx.Sort((a, b) => w[b].CompareTo(w[a]));
        float sum = w[idx[0]] + w[idx[1]] + w[idx[2]] + w[idx[3]];
        return new BoneWeight
        {
            boneIndex0 = idx[0], weight0 = w[idx[0]] / sum, boneIndex1 = idx[1], weight1 = w[idx[1]] / sum,
            boneIndex2 = idx[2], weight2 = w[idx[2]] / sum, boneIndex3 = idx[3], weight3 = w[idx[3]] / sum
        };
    }

    // high heel: pointed foot (doll feet), sole and a thin heel
    Renderer Shoe(Transform knee)
    {
        var f = Pivot("Foot", knee, new Vector3(0, -0.42f, 0));
        var shoeMat = Mat(Color.white, 0.7f);
        var r = Part("Shoe", f, sphereMid, shoeMat, new Vector3(0, -0.025f, 0.05f), new Vector3(0.03f, 0.026f, 0.085f), new Vector3(30f, 0, 0));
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
        for (int i = outfitTop.childCount - 1; i >= 0; i--) Destroy(outfitTop.GetChild(i).gameObject);
        foreach (Transform tr in new[] { chest, head }) for (int i = tr.childCount - 1; i >= 0; i--) if (tr.GetChild(i).name.StartsWith("Acc_")) Destroy(tr.GetChild(i).gameObject);
        foreach (var e in new[] { elL, elR }) for (int i = e.childCount - 1; i >= 0; i--) if (e.GetChild(i).name.StartsWith("Acc_")) Destroy(e.GetChild(i).gameObject);
        var top = Mat(o.top, 0.5f); var sk = Mat(o.skirt, o.tutuLayers > 0 ? 0.2f : 0.55f);
        // bodice over the chest; strapless unless highNeck
        var bodice = new[] { new Vector2(0.098f, 0.2f), new Vector2(0.106f, 0.26f), new Vector2(0.124f, 0.32f), new Vector2(0.126f, 0.37f), new Vector2(0.123f, 0.39f), new Vector2(0.0f, 0.391f) };
        SkinTorso(Part("Bodice", outfitTop, Lathe(bodice, 36, 1.14f, 0.7f), top, Vector3.zero, Vector3.one));
        if (o.highNeck)
            SkinTorso(Part("HighNeck", outfitTop, Lathe(new[] { new Vector2(0.131f, 0.37f), new Vector2(0.133f, 0.44f), new Vector2(0.104f, 0.483f), new Vector2(0.046f, 0.5f), new Vector2(0, 0.505f) }, 28, 1.26f, 0.7f), top, Vector3.zero, Vector3.one));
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
        // body submeshes: 0 skin (torso, neck, legs), 1 upper arms, 2 forearms, 3 hands
        Material upperM = o.sleeves == 2 ? arm : skinMat, lowerM = o.sleeves == 0 ? skinMat : arm, handM = o.sleeves == 1 ? arm : skinMat;   // jacket / long gloves
        body.sharedMaterials = new[] { skinMat, upperM, lowerM, handM };
        if (o.sleeves == 2)   // jacket body: open blazer over the top
        {
            SkinTorso(Part("Jacket", outfitTop, Lathe(new[] { new Vector2(0.14f, 0.05f), new Vector2(0.118f, 0.2f), new Vector2(0.14f, 0.33f), new Vector2(0.142f, 0.44f), new Vector2(0.11f, 0.48f), new Vector2(0.05f, 0.5f) }, 28, 1.22f, 0.78f), arm, new Vector3(0, 0, -0.01f), Vector3.one));
            foreach (float s in new[] { -1f, 1f }) Part("Acc_Lapel", outfitTop, sphereLow, arm, new Vector3(s * 0.045f, 0.36f, 0.095f), new Vector3(0.03f, 0.09f, 0.012f), new Vector3(0, 0, s * 18f));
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
        if (UseAnimator)
        {
            // FashionGame and RiriController only set these flags; the Animator state machine picks the clip
            anim.SetFloat("Speed", Mathf.Clamp(speed, 0f, 2f), 0.1f, dt);   // damped, so the blend tree changes smoothly
            anim.SetBool("Catwalk", catwalk);
            anim.SetBool("Cheer", cheer);
            anim.SetBool("Sad", sad);
            anim.SetBool("Pose", pose && !cheer && !sad);
            return;
        }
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
