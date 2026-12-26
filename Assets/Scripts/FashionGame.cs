// Riri's Dream House - the game: start menu, Explore mode and the Fashion Show.
//  Explore      : walk around the house freely (no chairs, no audience, no rules).
//  Fashion Show : pick a theme -> find the closet and pick an outfit (sparkle transformation)
//                 -> walk to the red carpet -> runway walk -> the audience cheers or boos -> magazine cover.
// The menus are drawn with Unity's immediate GUI (OnGUI), so no extra UI assets are needed.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class FashionGame : MonoBehaviour
{
    public RiriController player;
    public RiriDoll doll;
    public Texture2D winCover, loseCover;
    public Texture2D[] winCovers, loseCovers;   // one cover per outfit (same picture, the dress in the outfit colours)

    public static FashionGame Instance;           // so triggers and the click picker can talk to the game
    public Camera PlayerCam { get { return player != null && player.cam != null ? player.cam.GetComponent<Camera>() : null; } }
    public bool CanPick { get { return state == State.Explore || state == State.ToCloset || state == State.ToRunway; } }
    public void ShowToast(string s) { Toast(s); }

    enum State { Menu, Themes, Explore, ThemeCard, ToCloset, Choosing, Transform, ToRunway, Runway, Reaction, Cover }
    State state = State.Menu;
    int theme;                      // 0 LA, 1 Red Carpet, 2 New York
    bool won, inClosetBefore, exploreWardrobe;
    float t;                        // time in the current state
    string toast; float toastT;

    static readonly string[] ThemeNames = { "LA Pool Party", "Red Carpet Gala", "New York Night" };
    static readonly string[] ThemeText = {
        "Sunshine, palm trees and a dreamy summer mood by the pool. Think light, flowy and sunny.",
        "The biggest night of the year on the grand staircase. Think gowns, gold and diamonds.",
        "Rooftop party in the city that never sleeps. Think chic, mini and a little bit Carrie." };

    // places in the house (metres)
    static readonly Vector3 LobbyStart = new Vector3(16f, 0.1f, -2.4f);
    // one runway per show: 0 = LA catwalk by the pool, 1 = red carpet in the lobby, 2 = New York rooftop
    static readonly Vector3[] RStart = { new Vector3(33.5f, 0.62f, 25.4f), new Vector3(16f, 0.05f, 12.0f), new Vector3(33.5f, 9.2f, 2.8f) };
    static readonly Vector3[] REnd = { new Vector3(33.5f, 0.62f, 41.4f), new Vector3(16f, 0.05f, -0.6f), new Vector3(33.5f, 9.2f, 20.3f) };
    static readonly Vector3[] RCam = { new Vector3(33.5f, 2.1f, 44.6f), new Vector3(16f, 1.5f, -3.55f), new Vector3(33.5f, 10.7f, 22.8f) };
    // where the glowing circle is (where you have to walk to): LA = steps of the catwalk, NY = the elevator in the lobby
    static readonly Vector3[] RMarker = { new Vector3(31.4f, 0.0f, 25.3f), new Vector3(16f, 0.05f, 12.0f), new Vector3(22.2f, 0.05f, 13.3f) };
    static readonly string[] RAudience = { "Audience_LA", "FashionShowChairs", "Audience_NY" };
    static readonly string[] RGoal = { "Walk to the glowing circle at the steps of the catwalk by the pool (out of the back door)",
        "Walk to the glowing circle on the red carpet (bottom of the lobby stairs)", "Take the rose-gold elevator in the lobby (next to the library door) up to the rooftop" };
    Vector3 RunwayStart { get { return RMarker[theme]; } }
    Vector3 RunwayEnd { get { return REnd[theme]; } }
    Vector3 ShowCam { get { return RCam[theme]; } }
    static readonly Vector3 MenuCamPos = new Vector3(16f, 6.5f, -34.5f), MenuCamLook = new Vector3(16f, 5.0f, 0f);
    // camera rail for the start menu: a cubic Bezier curve (4 control points) that sweeps in front of the house
    static readonly Vector3[] MenuRail = { new Vector3(-8f, 4f, -30f), new Vector3(2f, 16f, -46f), new Vector3(30f, 16f, -46f), new Vector3(40f, 4f, -30f) };
    bool mapView, showHelp;                 // P = top-down orthographic map view, "How to play" panel in the menu
    ParticleSystem fxSparkles, fxConfetti;  // particle systems made by the builder (DreamHouseRequirements.cs)
    AudioClip pop;
    // elevator (Explore mode): three stops - ground floor (lobby), first floor (stair landing) and the rooftop
    // two elevators. Main elevator (group 0): 0 lobby, 1 first floor (lobby balcony), 2 rooftop.
    // Closet elevator (group 1): 3 closet first floor, 4 closet ground floor - it only goes between the two closets.
    static readonly Vector3[] LiftAt = { new Vector3(22.2f, 0f, 13.3f), new Vector3(22.2f, 4.5f, 13.3f), new Vector3(36.65f, 9.1f, 2.5f), new Vector3(37.2f, 4.5f, 17.0f), new Vector3(37.2f, 0f, 17.0f) };
    static readonly Vector3[] LiftOut = { new Vector3(20.3f, 0.1f, 13.3f), new Vector3(21.0f, 4.6f, 14.1f), new Vector3(34.6f, 9.2f, 4.2f), new Vector3(35.9f, 4.6f, 17.0f), new Vector3(35.9f, 0.1f, 17.0f) };
    static readonly float[] LiftYaw = { -90f, -90f, 0f, -90f, -90f };
    static readonly int[] LiftGroup = { 0, 0, 0, 1, 1 };
    static readonly string[] LiftName = { "Ground floor (lobby)", "First floor (balcony)", "Rooftop", "Closet - first floor", "Closet - ground floor" };
    static readonly int[] LiftOrder = { 2, 1, 0, 3, 4 };   // order of the buttons, top to bottom
    static readonly Vector3 LiftLobby = new Vector3(22.2f, 0f, 13.3f);
    bool liftReady = true; int liftHere = -1;
    bool Near(Vector3 a, float r) { Vector3 p = player.transform.position; return Mathf.Abs(p.y - a.y) < 1.5f && new Vector2(p.x - a.x, p.z - a.z).magnitude < r; }
    void LiftGo(int to)
    {
        fade = 1f; liftReady = false; liftHere = -1;
        audioSrc.PlayOneShot(chime, 0.5f);
        player.Teleport(LiftOut[to], LiftYaw[to]);
        Play(true);
        Toast(to == 2 ? "Welcome to the rooftop!" : to == 1 ? "First floor: bedroom, glam room, closet and gym." : to >= 3 ? "Riri's closet! Press O to open the wardrobe." : "Back in the lobby.");
    }
    static bool InCloset(Vector3 p) { return p.y < 8f && p.x > 23.3f && p.x < 37.8f && p.z > 15.3f && p.z < 23.8f; }

    GameObject chairs, marker, skyline, laStage, roofExplore, hotTub; readonly List<GameObject> hideInLA = new List<GameObject>(); readonly GameObject[] audiences = new GameObject[3];
    readonly List<Transform> guests = new List<Transform>(); readonly List<Vector3> guestPos = new List<Vector3>();
    Light sun; Color sunCol; float sunInt, ambInt; Quaternion sunRot; Material skyOrig; CameraClearFlags camClear; Color camBg;
    AudioSource music; AudioClip[] tunes; float fade;
    static Transform FindDeep(Transform t, string n) { if (t.name == n) return t; foreach (Transform c in t) { var r = FindDeep(c, n); if (r != null) return r; } return null; }
    AudioSource audioSrc; AudioClip clap, boo, chime;
    readonly List<Particle> parts = new List<Particle>();
    class Particle { public Transform tr; public Vector3 vel; public float life, spin; public bool orbit; public float ang, rad, h; }
    Material[] confettiMats;

    void Awake() { Instance = this; }

    void Start()
    {
        if (player == null) player = FindAnyObjectByType<RiriController>();
        if (doll == null && player != null) doll = player.GetComponent<RiriDoll>();
        var house = GameObject.Find("RirisDreamHouse");
        if (house != null)
        {
            for (int i = 0; i < 3; i++) { var tr = FindDeep(house.transform, RAudience[i]); if (tr != null) audiences[i] = tr.gameObject; }
            var sk = FindDeep(house.transform, "NYSkyline"); if (sk != null) skyline = sk.gameObject;
            var la = FindDeep(house.transform, "LAShowStage"); if (la != null) laStage = la.gameObject;
            var re = FindDeep(house.transform, "RooftopDecorExplore"); if (re != null) roofExplore = re.gameObject;
            var ht = FindDeep(house.transform, "HotTub"); if (ht != null) hotTub = ht.gameObject;
            foreach (var tr in house.GetComponentsInChildren<Transform>(true)) if (tr.name == "HideInLAShow") hideInLA.Add(tr.gameObject);
            var fs = FindDeep(house.transform, "FX_Sparkles"); if (fs != null) fxSparkles = fs.GetComponent<ParticleSystem>();
            var fc = FindDeep(house.transform, "FX_Confetti"); if (fc != null) fxConfetti = fc.GetComponent<ParticleSystem>();
        }
        chairs = audiences[1];
        var lg = GameObject.Find("Directional Light"); if (lg != null) sun = lg.GetComponent<Light>();
        if (sun != null) { sunCol = sun.color; sunInt = sun.intensity; sunRot = sun.transform.rotation; }
        ambInt = RenderSettings.ambientIntensity; skyOrig = RenderSettings.skybox;
        if (player.cam != null) { var pc = player.cam.GetComponent<Camera>(); camClear = pc.clearFlags; camBg = pc.backgroundColor; }
        music = gameObject.AddComponent<AudioSource>(); music.loop = true; music.volume = 0.35f;
        tunes = new[] { MusicLA(), MusicJazz(), MusicNY() };
        audioSrc = gameObject.AddComponent<AudioSource>();
        clap = MakeApplause(); boo = MakeBoo(); chime = MakeChime(); pop = MakePop();
        confettiMats = new[] { RiriDoll.Mat(new Color(1f, 0.3f, 0.65f), 0.6f), RiriDoll.Mat(new Color(1f, 0.85f, 0.3f), 0.8f, 0.7f),
            RiriDoll.Mat(new Color(0.75f, 0.6f, 1f), 0.6f), RiriDoll.Mat(Color.white, 0.6f), RiriDoll.Mat(new Color(0.5f, 0.85f, 1f), 0.6f) };
        GoMenu();
    }

    // ================= states =================
    void SetState(State s) { state = s; t = 0f; }
    void GoMenu()
    {
        SetState(State.Menu);
        SetMapView(false);
        ShowAudience(false);
        doll.SetSad(false);
        player.controlEnabled = false; player.cameraOverride = true; player.autoWalk = false;
        player.LockCursor(false);
        doll.pose = doll.cheer = doll.sad = doll.catwalk = false;
        if (marker != null) Destroy(marker);
    }
    void StartExplore()
    {
        SetState(State.Explore);
        ShowAudience(false);
        doll.SetOutfit(RiriDoll.Casual);
        player.Teleport(new Vector3(16f, 0.1f, -10f), 0f);
        Play(true);
        Toast("Explore the house!  Try outfits in the closet, take the rose-gold elevator in the lobby (3 floors).");
    }
    void StartShow(int th)
    {
        theme = th; SetState(State.ThemeCard);
        ShowAudience(true);
        doll.SetOutfit(RiriDoll.Casual);
        player.Teleport(LobbyStart, 0f);
        player.controlEnabled = false; player.cameraOverride = false; player.LockCursor(false);
    }
    void Play(bool on)
    {
        player.controlEnabled = on; player.cameraOverride = false; player.autoWalk = false;
        player.LockCursor(on);
    }
    void ShowAudience(bool on)
    {
        guests.Clear(); guestPos.Clear();
        for (int i = 0; i < 3; i++)
        {
            if (audiences[i] == null) continue;
            bool act = on && i == theme;
            audiences[i].SetActive(act);
            if (act) foreach (Transform tr in audiences[i].GetComponentsInChildren<Transform>(true)) if (tr.name == "Guest") { guests.Add(tr); guestPos.Add(tr.localPosition); }
        }
        if (skyline != null) skyline.SetActive(on && theme == 2);
        if (laStage != null) laStage.SetActive(on && theme == 0);
        if (hotTub != null) hotTub.SetActive(!(on && theme == 0));        // the hot tub gazebo stands where the LA catwalk goes
        foreach (var h in hideInLA) h.SetActive(!(on && theme == 0));     // tables, chairs and loungers next to the catwalk
        if (roofExplore != null) roofExplore.SetActive(!(on && theme == 2));   // loungers and tables make room for the NY show chairs   // the catwalk by the pool is only there for the LA show
        Mood(on ? theme : -1);
        if (on) { music.clip = tunes[theme]; music.Play(); } else if (music != null) music.Stop();
    }
    // light for each show: LA = sunset, NY = night, otherwise the normal day
    void Mood(int m)
    {
        var pc = player.cam != null ? player.cam.GetComponent<Camera>() : null;
        if (sun != null) { sun.color = sunCol; sun.intensity = sunInt; sun.transform.rotation = sunRot; }
        RenderSettings.ambientIntensity = ambInt; RenderSettings.skybox = skyOrig;
        if (pc != null) { pc.clearFlags = camClear; pc.backgroundColor = camBg; }
        if (m == 0 && sun != null)
        {
            sun.color = new Color(1f, 0.6f, 0.4f); sun.intensity = sunInt * 0.9f; sun.transform.rotation = Quaternion.Euler(12f, -40f, 0f);
            if (skyOrig != null && skyOrig.HasProperty("_SkyTint")) { var sky = new Material(skyOrig); sky.SetColor("_SkyTint", new Color(1f, 0.45f, 0.4f)); sky.SetFloat("_Exposure", 1.1f); RenderSettings.skybox = sky; }
            else if (skyOrig != null && skyOrig.HasProperty("_Tint")) { var sky = new Material(skyOrig); sky.SetColor("_Tint", new Color(0.62f, 0.4f, 0.36f)); RenderSettings.skybox = sky; }   // panoramic sky: sunset tint
        }
        if (m == 2)
        {
            if (sun != null) { sun.color = new Color(0.55f, 0.6f, 1f); sun.intensity = sunInt * 0.12f; }
            RenderSettings.ambientIntensity = ambInt * 0.35f;
            if (pc != null) { pc.clearFlags = CameraClearFlags.SolidColor; pc.backgroundColor = new Color(0.03f, 0.04f, 0.12f); }
        }
        DynamicGI.UpdateEnvironment();
    }
    void Toast(string s) { toast = s; toastT = 4f; }

    void Update()
    {
        t += Time.deltaTime; toastT -= Time.deltaTime;
        var kb = Keyboard.current;
        Camera c = player.cam != null ? player.cam.GetComponent<Camera>() : null;
        switch (state)
        {
            case State.Menu:
            case State.Themes:
                if (player.cam != null)
                {
                    // slide back and forth along the Bezier rail; SmoothStep = ease in / ease out at the ends
                    float u = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(Time.time * 0.05f, 1f));
                    player.cam.position = BezierCurve.Evaluate(MenuRail, u);
                    player.cam.rotation = Quaternion.LookRotation(MenuCamLook - player.cam.position);
                }
                break;
            case State.Explore:
                if (kb != null && kb.mKey.wasPressedThisFrame) GoMenu();
                if (kb != null && kb.pKey.wasPressedThisFrame) SetMapView(!mapView);
                if (mapView) UpdateMapView();
                bool inC = InCloset(player.transform.position);   // the "Press O" message comes from the RoomTrigger in the closet
                inClosetBefore = inC;
                if (inC && kb != null && kb.oKey.wasPressedThisFrame) { exploreWardrobe = true; OpenWardrobe(); }
                if (fade <= 0f && liftReady && liftHere < 0)
                    for (int i = 0; i < LiftAt.Length; i++) if (Near(LiftAt[i], 0.9f)) { liftHere = i; player.controlEnabled = false; player.LockCursor(false); doll.speed = 0f; break; }
                bool nearAny = false; for (int i = 0; i < LiftAt.Length; i++) if (Near(LiftAt[i], 1.6f)) nearAny = true;
                if (!nearAny) liftReady = true;
                break;
            case State.ToCloset:
                if (kb != null && kb.mKey.wasPressedThisFrame) GoMenu();
                if (InCloset(player.transform.position)) { exploreWardrobe = false; OpenWardrobe(); }
                break;
            case State.Transform:
                // spin while the sparkles fly; the new outfit appears in the middle of the spin
                doll.Model.localRotation = Quaternion.Euler(0, Mathf.SmoothStep(0, 720f, Mathf.Clamp01(t / 1.6f)), 0);
                if (t > 1.6f)
                {
                    doll.Model.localRotation = Quaternion.identity;
                    if (exploreWardrobe) { SetState(State.Explore); Play(true); }
                    else
                    {
                        SetState(State.ToRunway); Play(true); MakeMarker();
                        Toast(theme == 0 ? "Gorgeous! Now go out of the back door to the catwalk by the pool." : theme == 1 ? "Gorgeous! Now go to the red carpet at the bottom of the lobby stairs." : "Gorgeous! Now take the rose-gold elevator in the lobby to the rooftop.");
                    }
                }
                break;
            case State.ToRunway:
                if (kb != null && kb.mKey.wasPressedThisFrame) GoMenu();
                if (InCloset(player.transform.position) && kb != null && kb.oKey.wasPressedThisFrame) { exploreWardrobe = false; OpenWardrobe(); }
                if (marker != null) marker.transform.localScale = Vector3.one * (1f + 0.12f * Mathf.Sin(Time.time * 4f));
                Vector3 d = player.transform.position - RunwayStart; d.y = 0;
                if (d.magnitude < 1.1f && Mathf.Abs(player.transform.position.y - RunwayStart.y) < 1f) StartRunway();
                break;
            case State.Runway:
            {
                // Riri walks by herself down the carpet; the camera watches from the front row
                Vector3 p = player.transform.position;
                Vector3 target = RunwayEnd; target.y = p.y;
                Vector3 step = Vector3.MoveTowards(p, target, 1.05f * Time.deltaTime) - p;
                player.GetComponent<CharacterController>().Move(step + Vector3.down * 0.5f * Time.deltaTime);
                { Vector3 dd = REnd[theme] - RStart[theme]; player.transform.rotation = Quaternion.Euler(0, Mathf.Atan2(dd.x, dd.z) * Mathf.Rad2Deg, 0); }
                doll.catwalk = true; doll.speed = 1f;
                if (player.cam != null)
                {
                    player.cam.position = Vector3.Lerp(player.cam.position, ShowCam, 1f - Mathf.Exp(-Time.deltaTime * 3f));
                    player.cam.rotation = Quaternion.LookRotation(player.transform.position + Vector3.up * 1.2f - player.cam.position);
                }
                AnimateGuests(0.25f, false);
                if ((p - target).magnitude < 0.05f || t > 24f)
                {
                    doll.speed = 0f; doll.catwalk = false; doll.pose = true;
                    SetState(State.Reaction);
                    won = doll.current != null && doll.current.theme == theme;
                }
                break;
            }
            case State.Reaction:
                if (player.cam != null) player.cam.rotation = Quaternion.Slerp(player.cam.rotation, Quaternion.LookRotation(player.transform.position + Vector3.up * 1.3f - player.cam.position), 0.1f);
                if (t > 1.2f && t - Time.deltaTime <= 1.2f)
                {
                    if (!won) doll.SetSad(true);
                    audioSrc.PlayOneShot(won ? clap : boo, 0.9f);
                    if (won) Confetti();
                    doll.pose = false; doll.cheer = won; doll.sad = !won;
                }
                if (t > 1.2f) AnimateGuests(won ? 1f : -1f, true);
                if (t > 5.5f) { SetState(State.Cover); player.LockCursor(false); doll.cheer = false; doll.pose = won; }
                break;
        }
        // test shortcuts (for trying the show quickly): F1 = jump into the closet, F2 = jump next to the red carpet
        if (kb != null && (state == State.ToCloset || state == State.ToRunway || state == State.Explore))
        {
            if (kb.f1Key.wasPressedThisFrame) player.Teleport(new Vector3(29.1f, 0.1f, 19.5f), 90f);
            if (kb.f4Key.wasPressedThisFrame) player.Teleport(LiftAt[4] + new Vector3(-2.3f, 0.1f, 0), 90f);   // F4 = next to the closet elevator downstairs
            if (kb.f3Key.wasPressedThisFrame) player.Teleport(LiftAt[0] + new Vector3(-2.2f, 0.1f, 0), 90f);   // F3 = next to the lobby elevator
            if (kb.f2Key.wasPressedThisFrame) player.Teleport(RMarker[theme] + (theme == 0 ? new Vector3(0, 0.1f, 2.6f) : theme == 2 ? new Vector3(-2.5f, 0.1f, 0) : new Vector3(0, 0.1f, -2.5f)), theme == 0 ? 180f : theme == 2 ? 90f : 0f);
        }
        UpdateParticles();
        fade = Mathf.Max(0f, fade - Time.deltaTime * 0.8f);
    }
    const float FloorYGame = 4.5f;

    // magazine cover: a second camera photographs only Riri (her own layer) on a plain studio background
    Camera coverCam; RenderTexture coverRT;
    void CoverPhoto(bool on)
    {
        if (coverCam == null)
        {
            coverRT = new RenderTexture(600, 800, 24);
            var go = new GameObject("CoverCamera"); coverCam = go.AddComponent<Camera>();
            coverCam.cullingMask = 1 << RiriDoll.Layer; coverCam.clearFlags = CameraClearFlags.SolidColor;
            coverCam.targetTexture = coverRT; coverCam.fieldOfView = 26f; coverCam.depth = -5; coverCam.nearClipPlane = 0.05f;
        }
        coverCam.enabled = on;
        if (!on) return;
        coverCam.backgroundColor = won ? new Color(1f, 0.55f, 0.78f) : new Color(0.42f, 0.42f, 0.5f);
        Transform r = player.transform;
        coverCam.transform.position = r.position + r.forward * 2.9f + Vector3.up * 1.2f + r.right * 0.15f;
        coverCam.transform.LookAt(r.position + Vector3.up * 1.12f);
    }
    void EndCover() { CoverPhoto(false); doll.SetSad(false); doll.pose = false; ResetGuests(); }

    void OpenWardrobe()
    {
        SetState(State.Choosing);
        player.controlEnabled = false; player.LockCursor(false);
        doll.speed = 0f;
    }
    void Choose(RiriDoll.Outfit o)
    {
        SetState(State.Transform);
        audioSrc.PlayOneShot(chime, 0.8f);
        Sparkles();
        StartCoroutine(SwapLater(o, 0.8f));
    }
    System.Collections.IEnumerator SwapLater(RiriDoll.Outfit o, float delay) { yield return new WaitForSeconds(delay); doll.SetOutfit(o); }

    void StartRunway()
    {
        if (marker != null) Destroy(marker);
        SetState(State.Runway);
        player.controlEnabled = false; player.autoWalk = true; player.cameraOverride = true; player.LockCursor(false);
        Vector3 dir = REnd[theme] - RStart[theme];
        player.Teleport(RStart[theme], Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg);
        if (theme == 2) fade = 1f;   // the elevator: a short fade to black
        if (player.cam != null) { player.cam.position = ShowCam + new Vector3(0, 0.6f, 0); }
        Toast(ThemeNames[theme] + "  -  here comes Riri!");
    }

    void MakeMarker()
    {
        if (marker != null) Destroy(marker);
        marker = new GameObject("RunwayMarker");
        marker.transform.position = RunwayStart + Vector3.up * 0.02f;
        var m = RiriDoll.Mat(new Color(1f, 0.4f, 0.75f), 0.9f);
        m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", new Color(1f, 0.3f, 0.7f) * 2f);
        var ring = new GameObject("Ring"); ring.transform.SetParent(marker.transform, false);
        ring.AddComponent<MeshFilter>().sharedMesh = RiriDoll.Lathe(new[] { new Vector2(0.75f, 0), new Vector2(0.9f, 0), new Vector2(0.9f, 0.03f), new Vector2(0.75f, 0.03f), new Vector2(0.75f, 0) }, 40);
        ring.AddComponent<MeshRenderer>().sharedMaterial = m;
        var lg = new GameObject("Glow"); lg.transform.SetParent(marker.transform, false); lg.transform.localPosition = Vector3.up * 1.2f;
        var l = lg.AddComponent<Light>(); l.type = LightType.Point; l.color = new Color(1f, 0.45f, 0.8f); l.range = 4f; l.intensity = 3f;
    }

    // audience: bounce and wave (cheer) or shake heads (boo)
    void AnimateGuests(float mood, bool strong)
    {
        for (int i = 0; i < guests.Count; i++)
        {
            var g = guests[i]; if (g == null) continue;
            float ph = Time.time * (strong ? 9f : 3f) + i * 1.7f;
            if (mood > 0) g.localPosition = guestPos[i] + Vector3.up * Mathf.Abs(Mathf.Sin(ph)) * (strong ? 0.14f : 0.02f);
            else { g.localPosition = guestPos[i]; g.localRotation = Quaternion.Euler(0, Mathf.Sin(ph * 1.3f) * 18f, 0); }
            foreach (Transform ch in g)
                if (ch.name == "ArmL" || ch.name == "ArmR")
                    ch.localRotation = mood > 0 && strong ? Quaternion.Euler(-150f + Mathf.Sin(ph) * 20f, 0, 0) : Quaternion.identity;
        }
    }
    void ResetGuests() { for (int i = 0; i < guests.Count; i++) if (guests[i] != null) { guests[i].localPosition = guestPos[i]; guests[i].localRotation = Quaternion.identity; foreach (Transform ch in guests[i]) ch.localRotation = Quaternion.identity; } }

    // ================= sparkles and confetti (small objects moved by this script) =================
    static Mesh starMesh;
    Transform Bit(Material m, float size, bool flat)
    {
        if (starMesh == null) starMesh = RiriDoll.Sphere(6, 4);
        var go = flat ? GameObject.CreatePrimitive(PrimitiveType.Quad) : new GameObject("Sparkle");
        if (flat) Destroy(go.GetComponent<Collider>());
        else { go.AddComponent<MeshFilter>().sharedMesh = starMesh; go.AddComponent<MeshRenderer>(); }
        go.GetComponent<MeshRenderer>().sharedMaterial = m;
        go.transform.localScale = flat ? new Vector3(size, size * 0.6f, 1) : Vector3.one * size;
        return go.transform;
    }
    void Sparkles()
    {
        if (fxSparkles != null) { fxSparkles.transform.position = player.transform.position + Vector3.up * 0.9f; fxSparkles.Play(); }
        var gold = RiriDoll.Mat(new Color(1f, 0.85f, 0.4f), 0.9f, 0.8f); gold.EnableKeyword("_EMISSION"); gold.SetColor("_EmissionColor", new Color(1f, 0.8f, 0.4f) * 3f);
        var pink = RiriDoll.Mat(new Color(1f, 0.5f, 0.85f), 0.9f); pink.EnableKeyword("_EMISSION"); pink.SetColor("_EmissionColor", new Color(1f, 0.4f, 0.8f) * 3f);
        for (int i = 0; i < 90; i++)
        {
            var b = Bit(i % 2 == 0 ? gold : pink, 0.025f + Random.value * 0.02f, false);
            parts.Add(new Particle { tr = b, orbit = true, ang = Random.value * 360f, rad = 0.35f + Random.value * 0.25f, h = Random.value * 0.3f, life = 1.6f + Random.value * 0.6f, spin = 300f + Random.value * 200f });
        }
    }
    void Confetti()
    {
        Vector3 c = player.transform.position;
        if (fxConfetti != null) { fxConfetti.transform.position = c + Vector3.up * 5f; fxConfetti.Play(); }
        GiftRain(c);
        for (int i = 0; i < 220; i++)
        {
            var b = Bit(confettiMats[i % confettiMats.Length], 0.07f, true);
            b.position = c + new Vector3(Random.Range(-4f, 4f), Random.Range(3f, 6f), Random.Range(-3f, 4f));
            b.rotation = Random.rotation;
            parts.Add(new Particle { tr = b, vel = new Vector3(Random.Range(-0.3f, 0.3f), -Random.Range(0.7f, 1.3f), Random.Range(-0.3f, 0.3f)), life = 6f, spin = Random.Range(-360f, 360f) });
        }
    }
    void UpdateParticles()
    {
        Vector3 center = player.transform.position;
        for (int i = parts.Count - 1; i >= 0; i--)
        {
            var p = parts[i]; p.life -= Time.deltaTime;
            if (p.life <= 0 || p.tr == null) { if (p.tr != null) Destroy(p.tr.gameObject); parts.RemoveAt(i); continue; }
            if (p.orbit)
            {
                p.ang += p.spin * Time.deltaTime; p.h += 1.1f * Time.deltaTime; p.rad *= 1f - 0.25f * Time.deltaTime;
                p.tr.position = center + new Vector3(Mathf.Cos(p.ang * Mathf.Deg2Rad) * p.rad, p.h, Mathf.Sin(p.ang * Mathf.Deg2Rad) * p.rad);
                p.tr.localScale = Vector3.one * 0.04f * Mathf.Clamp01(p.life) * (0.7f + 0.3f * Mathf.Sin(Time.time * 30f + i));
            }
            else
            {
                p.tr.position += (p.vel + new Vector3(Mathf.Sin(Time.time * 3f + i) * 0.4f, 0, 0)) * Time.deltaTime;
                p.tr.Rotate(p.spin * Time.deltaTime, p.spin * 0.7f * Time.deltaTime, 0);
                if (p.tr.position.y < 0.02f) p.vel = Vector3.zero;
            }
        }
    }

    // ================= physics: gift boxes with Rigidbodies fall around Riri when she wins =================
    void GiftRain(Vector3 c)
    {
        Color[] cols = { new Color(1f, 0.45f, 0.75f), new Color(1f, 0.85f, 0.35f), new Color(0.75f, 0.6f, 1f), Color.white };
        for (int i = 0; i < 16; i++)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);   // comes with a BoxCollider
            box.name = "GiftBox";
            box.GetComponent<MeshRenderer>().sharedMaterial = RiriDoll.Mat(cols[i % cols.Length], 0.5f);
            float ang = i * 137.5f * Mathf.Deg2Rad, r = 1.4f + (i % 4) * 0.5f;   // spread them in a spiral around Riri
            box.transform.position = c + new Vector3(Mathf.Cos(ang) * r, 3.5f + i * 0.25f, Mathf.Sin(ang) * r);
            box.transform.rotation = Random.rotation;
            box.transform.localScale = Vector3.one * Random.Range(0.18f, 0.3f);
            var rb = box.AddComponent<Rigidbody>();
            rb.mass = 0.4f; rb.useGravity = true;                              // gravity pulls it down
            rb.AddTorque(Random.insideUnitSphere * 0.3f, ForceMode.Impulse);   // a force that makes it tumble
            var g = box.AddComponent<GiftBox>(); g.pop = pop;                  // GiftBox.OnCollisionEnter plays the pop
        }
    }

    // ================= camera: P switches to a top-down orthographic map view =================
    void SetMapView(bool on)
    {
        mapView = on;
        var c = PlayerCam; if (c == null) return;
        c.orthographic = on;                    // orthographic = no perspective, parallel lines stay parallel (like a floor plan)
        c.orthographicSize = 9f;                // half of the visible height, in metres
        player.cameraOverride = on;
        if (state == State.Explore) Toast(on ? "Map view (orthographic camera). Press P again to go back." : "Back to the normal (perspective) camera.");
    }
    void UpdateMapView()
    {
        // stay just under the ceiling of the floor Riri is on, looking straight down: the ceiling is behind the camera
        Vector3 p = player.transform.position;
        float ceiling = p.y < FloorYGame - 0.5f ? FloorYGame - 0.6f : p.y < 8.9f ? 8.4f : p.y + 6f;
        player.cam.position = new Vector3(p.x, ceiling, p.z);
        player.cam.rotation = Quaternion.Euler(90f, 0f, 0f);
    }

    // ================= sounds made in code (no audio files needed) =================
    static AudioClip MakePop()
    {
        int n = SR / 8; var d = new float[n];
        for (int i = 0; i < n; i++) { float tt = i / (float)SR; d[i] = Mathf.Sin(2f * Mathf.PI * (900f - 4000f * tt) * tt) * Mathf.Exp(-tt * 40f) * 0.6f; }
        var c = AudioClip.Create("Pop", n, 1, SR, false); c.SetData(d, 0); return c;
    }
    const int SR = 44100;
    static AudioClip MakeApplause()
    {
        int n = SR * 4; var d = new float[n]; var r = new System.Random(3);
        for (int k = 0; k < 900; k++)
        {
            int s0 = (int)(r.NextDouble() * (n - 2000)); float amp = 0.25f + (float)r.NextDouble() * 0.35f;
            float env = k < 700 ? 1f : 0.5f;
            for (int i = 0; i < 900; i++) d[s0 + i] += ((float)r.NextDouble() * 2f - 1f) * amp * env * Mathf.Exp(-i / 140f);
        }
        for (int i = 0; i < n; i++) { float fade = Mathf.Min(1f, i / (SR * 0.3f)) * Mathf.Min(1f, (n - i) / (SR * 0.8f)); d[i] = Mathf.Clamp(d[i] * 0.5f * fade, -1f, 1f); }
        var c = AudioClip.Create("Applause", n, 1, SR, false); c.SetData(d, 0); return c;
    }
    static AudioClip MakeBoo()
    {
        int n = (int)(SR * 3f); var d = new float[n];
        float[] f0 = { 118f, 131f, 142f, 105f, 156f };
        for (int v = 0; v < f0.Length; v++)
        {
            float ph = 0, start = v * 0.12f;
            for (int i = 0; i < n; i++)
            {
                float tt = i / (float)SR - start; if (tt < 0) continue;
                float f = f0[v] * (1f - 0.12f * tt / 3f) + Mathf.Sin(tt * 6f + v) * 3f;
                ph += 2f * Mathf.PI * f / SR;
                float env = Mathf.Min(1f, tt / 0.25f) * Mathf.Clamp01((2.8f - tt) / 0.6f);
                // "oo" sound: fundamental with a few soft harmonics
                d[i] += env * (Mathf.Sin(ph) + 0.5f * Mathf.Sin(2f * ph) + 0.18f * Mathf.Sin(3f * ph)) * 0.12f;
            }
        }
        var c = AudioClip.Create("Boo", n, 1, SR, false); c.SetData(d, 0); return c;
    }
    // ---- little background tunes for the shows (made with sine/triangle waves and noise) ----
    const int MR = 22050;
    static float Note(int midi) { return 440f * Mathf.Pow(2f, (midi - 69) / 12f); }
    static float Tri(float ph) { float x = ph / (2f * Mathf.PI) % 1f; return 4f * Mathf.Abs(x - 0.5f) - 1f; }
    static void Tone(float[] d, float start, float dur, float f, float vol, float att, float rel, int shape = 0, float vib = 0f)
    {
        int s0 = (int)(start * MR), n = (int)(dur * MR); float ph = 0f;
        for (int i = 0; i < n && s0 + i < d.Length; i++)
        {
            float t = i / (float)MR; float env = Mathf.Min(1f, t / att) * Mathf.Clamp01((dur - t) / rel);
            ph += 2f * Mathf.PI * f * (1f + vib * Mathf.Sin(t * 30f)) / MR;
            float v = shape == 0 ? Mathf.Sin(ph) : shape == 1 ? Tri(ph) : (Mathf.Sin(ph) + 0.5f * Mathf.Sin(2 * ph) + 0.33f * Mathf.Sin(3 * ph) + 0.2f * Mathf.Sin(4 * ph)) * 0.6f;
            d[s0 + i] += v * vol * env;
        }
    }
    static void Noise(float[] d, float start, float dur, float vol, System.Random r)
    {
        int s0 = (int)(start * MR), n = (int)(dur * MR);
        for (int i = 0; i < n && s0 + i < d.Length; i++) d[s0 + i] += ((float)r.NextDouble() * 2f - 1f) * vol * Mathf.Exp(-i / (float)(n * 0.25f));
    }
    static void Kick(float[] d, float start)
    {
        int s0 = (int)(start * MR); float ph = 0;
        for (int i = 0; i < MR / 5 && s0 + i < d.Length; i++) { float t = i / (float)MR; ph += 2f * Mathf.PI * (50f + 100f * Mathf.Exp(-t * 30f)) / MR; d[s0 + i] += Mathf.Sin(ph) * 0.6f * Mathf.Exp(-t * 12f); }
    }
    static AudioClip Finish(string name, float[] d)
    {
        float mx = 0.001f; foreach (var v in d) mx = Mathf.Max(mx, Mathf.Abs(v));
        for (int i = 0; i < d.Length; i++) d[i] = d[i] / mx * 0.8f;
        var c = AudioClip.Create(name, d.Length, 1, MR, false); c.SetData(d, 0); return c;
    }
    // LA: slow dreamy chords (Cmaj7 - Am7 - Fmaj7 - G6), soft arpeggio
    static AudioClip MusicLA()
    {
        float bar = 4f; var d = new float[(int)(MR * bar * 4)];
        int[][] ch = { new[] { 48, 55, 59, 64 }, new[] { 45, 52, 55, 60 }, new[] { 41, 48, 52, 57 }, new[] { 43, 50, 55, 59 } };
        for (int b = 0; b < 4; b++)
        {
            foreach (int m in ch[b]) Tone(d, b * bar, bar, Note(m), 0.12f, 0.8f, 1.0f, 1, 0.003f);
            for (int k = 0; k < 8; k++) Tone(d, b * bar + k * 0.5f, 0.9f, Note(ch[b][k % 4] + 24), 0.06f, 0.01f, 0.8f);
        }
        return Finish("MusicLA", d);
    }
    // Red carpet: swing jazz, walking bass, brushed hi-hat and a saxophone-like melody
    static AudioClip MusicJazz()
    {
        float beat = 0.55f; int bars = 8; var d = new float[(int)(MR * beat * 4 * bars)]; var r = new System.Random(2);
        int[] roots = { 50, 55, 48, 45, 50, 55, 48, 43 };
        int[] mel = { 74, 72, 69, 72, 71, 67, 69, 64, 72, 71, 69, 67, 66, 69, 67, 62 };
        for (int b = 0; b < bars; b++)
        {
            for (int k = 0; k < 4; k++)
            {
                float t0 = (b * 4 + k) * beat;
                Tone(d, t0, beat * 0.95f, Note(roots[b] - 12 + new[] { 0, 4, 7, 9 }[k]), 0.35f, 0.01f, 0.1f);
                Noise(d, t0 + beat * 0.66f, 0.08f, 0.05f, r); if (k % 2 == 1) Noise(d, t0, 0.15f, 0.08f, r);
            }
            Tone(d, b * 4 * beat, beat * 2.2f, Note(mel[(b * 2) % 16]), 0.16f, 0.06f, 0.3f, 2, 0.006f);
            Tone(d, (b * 4 + 2.66f) * beat, beat * 1.3f, Note(mel[(b * 2 + 1) % 16]), 0.16f, 0.06f, 0.3f, 2, 0.006f);
        }
        return Finish("MusicJazz", d);
    }
    // New York: upbeat four-on-the-floor beat, synth bass and chord stabs
    static AudioClip MusicNY()
    {
        float beat = 0.5f; int bars = 8; var d = new float[(int)(MR * beat * 4 * bars)]; var r = new System.Random(4);
        int[] roots = { 45, 45, 41, 43, 45, 45, 41, 43 };
        for (int b = 0; b < bars; b++)
            for (int k = 0; k < 4; k++)
            {
                float t0 = (b * 4 + k) * beat;
                Kick(d, t0);
                Noise(d, t0 + beat * 0.5f, 0.05f, 0.08f, r);
                if (k % 2 == 1) Noise(d, t0, 0.18f, 0.25f, r);
                Tone(d, t0, beat * 0.45f, Note(roots[b] - 12), 0.3f, 0.005f, 0.05f, 1);
                Tone(d, t0 + beat * 0.5f, beat * 0.45f, Note(roots[b]), 0.2f, 0.005f, 0.05f, 1);
                if (k == 1 || k == 3) foreach (int m in new[] { 0, 3, 7 }) Tone(d, t0 + beat * 0.5f, 0.18f, Note(roots[b] + 12 + m), 0.08f, 0.005f, 0.08f, 2);
            }
        return Finish("MusicNY", d);
    }

    static AudioClip MakeChime()
    {
        int n = (int)(SR * 1.8f); var d = new float[n];
        float[] notes = { 1318.5f, 1568f, 1975.5f, 2637f, 3136f };
        for (int k = 0; k < notes.Length; k++)
        {
            int s0 = (int)(k * 0.11f * SR);
            for (int i = 0; s0 + i < n; i++) { float tt = i / (float)SR; d[s0 + i] += Mathf.Sin(2f * Mathf.PI * notes[k] * tt) * Mathf.Exp(-tt * 3.5f) * 0.18f; }
        }
        var c = AudioClip.Create("Chime", n, 1, SR, false); c.SetData(d, 0); return c;
    }

    // ================= GUI =================
    GUIStyle title, big, txt, btn, small, card; Texture2D pinkTex, whiteTex, darkTex; float S;
    static Texture2D Solid(Color c) { var t = new Texture2D(1, 1); t.SetPixel(0, 0, c); t.Apply(); return t; }
    readonly Dictionary<Color, Texture2D> swatch = new Dictionary<Color, Texture2D>();
    Texture2D Sw(Color c) { if (!swatch.TryGetValue(c, out var tx)) { tx = Solid(c); swatch[c] = tx; } return tx; }
    float stylesFor = -1f;
    void Styles()
    {
        if (Mathf.Approximately(stylesFor, Screen.height) && title != null) return;
        stylesFor = Screen.height;
        S = Screen.height / 1080f;
        if (pinkTex == null) { pinkTex = Solid(new Color(1f, 0.42f, 0.72f, 0.95f)); whiteTex = Solid(new Color(1f, 0.96f, 0.98f, 0.95f)); darkTex = Solid(new Color(0.15f, 0.05f, 0.12f, 0.55f)); }
        title = new GUIStyle(GUI.skin.label) { fontSize = (int)(84 * S), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        title.normal.textColor = Color.white; title.hover.textColor = Color.white;
        big = new GUIStyle(title) { fontSize = (int)(46 * S) };
        txt = new GUIStyle(GUI.skin.label) { fontSize = (int)(28 * S), wordWrap = true, alignment = TextAnchor.MiddleCenter };
        txt.normal.textColor = new Color(0.45f, 0.1f, 0.3f); txt.hover.textColor = txt.normal.textColor;
        small = new GUIStyle(txt) { fontSize = (int)(22 * S), alignment = TextAnchor.MiddleLeft }; small.normal.textColor = Color.white; small.hover.textColor = Color.white;
        btn = new GUIStyle(GUI.skin.button) { fontSize = (int)(32 * S), fontStyle = FontStyle.Bold };
        btn.normal.background = pinkTex; btn.hover.background = Sw(new Color(1f, 0.25f, 0.6f)); btn.active.background = btn.hover.background;
        btn.normal.textColor = btn.hover.textColor = btn.active.textColor = Color.white;
        card = new GUIStyle(GUI.skin.box); card.normal.background = whiteTex;
    }
    Rect R(float x, float y, float w, float h) { return new Rect(Screen.width / 2f + x * S, Screen.height / 2f + y * S, w * S, h * S); }
    void Shadowed(Rect r, string s, GUIStyle st)
    {
        var c = st.normal.textColor; st.normal.textColor = new Color(0.6f, 0.05f, 0.35f, 0.8f);
        GUI.Label(new Rect(r.x + 4 * S, r.y + 4 * S, r.width, r.height), s, st); st.normal.textColor = c; GUI.Label(r, s, st);
    }

    void OnGUI()
    {
        Styles();
        switch (state)
        {
            case State.Menu:
                Shadowed(R(-700, -380, 1400, 140), "Riri's Dream House", title);
                Shadowed(R(-700, -250, 1400, 60), "a fashion show game", big);
                if (showHelp)
                {
                    GUI.Box(R(-560, -200, 1120, 560), "", card);
                    GUI.Label(R(-530, -185, 1060, 70), "How to play", new GUIStyle(txt) { fontStyle = FontStyle.Bold, fontSize = (int)(44 * S) });
                    GUI.Label(R(-530, -110, 1060, 360),
                        "Fashion Show: pick a show, find the closet upstairs, pick the outfit that fits the theme and walk the runway. The wrong look gets booed!\n\n" +
                        "WASD walk   Shift run   Mouse look   Scroll zoom   C front view   V first person   P map view\n" +
                        "1 dance   2 wave   3 blow a kiss   4 twirl   5 photo pose   6 sit\n" +
                        "Left click: pick objects (perfume, vases, trophies...)   O wardrobe (in the closet)   M menu   Esc free the mouse", txt);
                    if (GUI.Button(R(-150, 270, 300, 70), "Back", btn)) showHelp = false;
                    break;
                }
                if (GUI.Button(R(-230, -110, 460, 90), "Fashion Show", btn)) SetState(State.Themes);
                if (GUI.Button(R(-230, -5, 460, 90), "Explore the House", btn)) StartExplore();
                if (GUI.Button(R(-230, 100, 460, 80), "How to Play", btn)) showHelp = true;
                if (GUI.Button(R(-230, 195, 220, 75), "Restart", btn)) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                if (GUI.Button(R(10, 195, 220, 75), "Quit", btn)) Quit();
                break;
            case State.Themes:
                Shadowed(R(-700, -400, 1400, 110), "Pick the show", title);
                for (int i = 0; i < 3; i++)
                {
                    float x = -660 + i * 450;
                    GUI.Box(R(x, -220, 420, 380), "", card);
                    GUI.Label(R(x + 20, -200, 380, 60), ThemeNames[i], new GUIStyle(txt) { fontStyle = FontStyle.Bold, fontSize = (int)(34 * S) });
                    GUI.Label(R(x + 20, -130, 380, 180), ThemeText[i], txt);
                    if (GUI.Button(R(x + 60, 70, 300, 70), "Play", btn)) StartShow(i);
                }
                if (GUI.Button(R(-150, 220, 300, 70), "Back", btn)) GoMenu();
                break;
            case State.ThemeCard:
                GUI.Box(R(-450, -260, 900, 480), "", card);
                GUI.Label(R(-420, -240, 840, 80), "Tonight: " + ThemeNames[theme], new GUIStyle(txt) { fontStyle = FontStyle.Bold, fontSize = (int)(44 * S) });
                GUI.Label(R(-420, -150, 840, 150), ThemeText[theme], txt);
                GUI.Label(R(-420, 0, 840, 120), "Go upstairs to the closet (through the glam room) and pick the perfect look. The wrong look and the audience will boo!", txt);
                if (GUI.Button(R(-170, 130, 340, 75), "Let's go!", btn)) { SetState(State.ToCloset); Play(true); }
                break;
            case State.Choosing:
                Shadowed(R(-700, -470, 1400, 90), "Riri's Wardrobe", big);
                var outfits = RiriDoll.Outfits;
                for (int i = 0; i < outfits.Length; i++)
                {
                    float x = -690 + (i % 3) * 470, y = -370 + (i / 3) * 330;
                    var o = outfits[i];
                    GUI.Box(R(x, y, 440, 300), "", card);
                    GUI.DrawTexture(R(x + 20, y + 20, 120, 170), Sw(o.top));                  // little colour preview: top / skirt
                    GUI.DrawTexture(R(x + 20, y + 120, 120, 70 + (o.skirtLen > 0.9f ? 60 : 0)), Sw(o.skirt));
                    GUI.Label(R(x + 150, y + 15, 280, 60), o.name, new GUIStyle(txt) { fontStyle = FontStyle.Bold, fontSize = (int)(32 * S) });
                    GUI.Label(R(x + 150, y + 75, 280, 140), o.style, txt);
                    if (GUI.Button(R(x + 150, y + 220, 270, 60), "Wear it", btn)) Choose(o);
                }
                if (exploreWardrobe && GUI.Button(R(-150, 330, 300, 65), "Close", btn)) { SetState(State.Explore); Play(true); }
                break;
            case State.Cover:
            {
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), darkTex);
                // the magazine covers (pictures in Assets/Textures: CoverWin.png and CoverLose.png)
                int oi = System.Array.IndexOf(RiriDoll.Outfits, doll.current);
                Texture2D cov = won ? winCover : loseCover;
                var arr = won ? winCovers : loseCovers;
                if (arr != null && oi >= 0 && oi < arr.Length && arr[oi] != null) cov = arr[oi];
                Rect c = R(-600, -500, 826, 1000);
                if (cov != null) GUI.DrawTexture(c, cov, ScaleMode.ScaleToFit);
                Shadowed(R(240, -300, 620, 80), won ? "You won!" : "Oh no...", big);
                GUI.Label(R(240, -200, 560, 160), won ? "The audience loved your " + doll.current.name + " look. You are on the cover!" :
                    "That look was not right for the " + ThemeNames[theme] + ". The magazines call it a fashion disaster!", new GUIStyle(txt) { normal = { textColor = Color.white } });
                if (GUI.Button(R(300, 20, 420, 80), "Play again", btn)) { EndCover(); StartShow(theme); }
                if (GUI.Button(R(300, 130, 420, 80), "Other show", btn)) { EndCover(); SetState(State.Themes); ShowAudience(false); player.cameraOverride = true; }
                if (GUI.Button(R(300, 240, 420, 80), "Main menu", btn)) { EndCover(); GoMenu(); }
                break;
            }
        }
        // objective line at the top and the help line at the bottom while playing
        string goal = state == State.ToCloset ? "Find the closet upstairs (through the glam room) and pick an outfit"
                    : state == State.ToRunway ? RGoal[theme]
                    : state == State.Explore ? "Explore mode" : null;
        if (goal != null)
        {
            GUI.DrawTexture(new Rect(0, 0, Screen.width, 60 * S), darkTex);
            GUI.Label(new Rect(20 * S, 0, Screen.width, 60 * S), (state == State.Explore ? "" : ThemeNames[theme] + ":  ") + goal, small);
            GUI.DrawTexture(new Rect(0, Screen.height - 46 * S, Screen.width, 46 * S), darkTex);
            GUI.Label(new Rect(20 * S, Screen.height - 46 * S, Screen.width, 46 * S),
                "WASD walk   Shift run   Mouse camera   C see Riri   V first person   1-6 moves   Click pick   " + (state == State.Explore ? "P map   O wardrobe (in the closet)   " : "") + "M menu   Esc mouse", small);
        }
        if (toastT > 0 && toast != null)
        {
            GUI.DrawTexture(R(-500, 300, 1000, 80), pinkTex);
            GUI.Label(R(-500, 300, 1000, 80), toast, new GUIStyle(txt) { normal = { textColor = Color.white } });
        }
        if (state == State.Explore && liftHere >= 0)   // elevator buttons
        {
            GUI.Box(R(-330, -290, 660, 600), "", card);
            int grp = LiftGroup[liftHere], hereStop = liftHere;
            GUI.Label(R(-310, -275, 620, 70), grp == 1 ? "Closet elevator" : "Elevator", new GUIStyle(txt) { fontStyle = FontStyle.Bold, fontSize = (int)(46 * S) });
            int row = 0;
            for (int k = 0; k < LiftOrder.Length; k++)
            {
                int i = LiftOrder[k]; if (LiftGroup[i] != grp) continue;
                bool here = i == hereStop;
                GUI.enabled = !here;
                if (GUI.Button(R(-260, -190 + row * 92, 520, 76), (here ? "You are here: " : "") + LiftName[i], btn)) { GUI.enabled = true; LiftGo(i); break; }
                row++;
                GUI.enabled = true;
            }
            if (GUI.Button(R(-150, 200, 300, 65), "Close", btn)) { liftHere = -1; liftReady = false; Play(true); }
        }
        if (fade > 0f) { var c0 = GUI.color; GUI.color = new Color(0, 0, 0, Mathf.Clamp01(fade * 1.5f)); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = c0; }
        if (state == State.Reaction && t > 1.2f)
            Shadowed(R(-700, -420, 1400, 140), won ? "They LOVE it!" : "BOOOO!", title);
        // a small dot in the middle of the screen = where the click ray goes when the mouse is locked
        if (CanPick && Cursor.lockState == CursorLockMode.Locked && !mapView)
            GUI.DrawTexture(new Rect(Screen.width / 2f - 3, Screen.height / 2f - 3, 6, 6), Texture2D.whiteTexture);
    }

    static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
