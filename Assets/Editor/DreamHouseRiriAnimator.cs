// Riri's Dream House - Riri's animations: keyframe clips + an Animator Controller (state machine with a blend tree).
// Riri's body is a skeleton of joints (Hips -> Chest -> Shoulder -> Elbow ...) that RiriDoll builds at runtime;
// every body part hangs under one joint (rigid skinning: each part follows 100% of its bone).
// This editor script writes the keyframes of every clip (Assets/Animations/*.anim, you can open them in the
// Animation window) and builds Riri.controller:
//   Locomotion (blend tree on Speed: Idle 0 -> Walk 1 -> Run 1.9)   <->  Catwalk (bool)
//   Any State -> Cheer / Sad / RunwayPose (bools from FashionGame)
//   Dance, Sit (loop until Riri moves), Wave, Kiss, Twirl, PhotoPose (play once, then back) - keys 1-6
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public static partial class DreamHouseBuilder
{
    const string AnimFolder = "Assets/Animations";

    // joint name -> path from the Player object (RiriDoll builds these GameObjects with exactly these names)
    static readonly Dictionary<string, string> JointPath = new Dictionary<string, string>
    {
        { "Hips", "RiriModel/Hips" }, { "Chest", "RiriModel/Hips/Chest" }, { "Head", "RiriModel/Hips/Chest/Head" },
        { "ShL", "RiriModel/Hips/Chest/ShoulderL" }, { "ShR", "RiriModel/Hips/Chest/ShoulderR" },
        { "ElL", "RiriModel/Hips/Chest/ShoulderL/ElbowL" }, { "ElR", "RiriModel/Hips/Chest/ShoulderR/ElbowR" },
        { "HipL", "RiriModel/Hips/HipL" }, { "HipR", "RiriModel/Hips/HipR" },
        { "KnL", "RiriModel/Hips/HipL/KneeL" }, { "KnR", "RiriModel/Hips/HipR/KneeR" },
    };
    const float HipsY = 0.92f;   // standing height of the hips joint

    // a pose = Euler angles for every joint + the height of the hips
    class Pose
    {
        public Dictionary<string, Vector3> r = new Dictionary<string, Vector3>();
        public float y = HipsY;
        public Pose()
        {
            foreach (var k in JointPath.Keys) r[k] = Vector3.zero;
            r["ShL"] = new Vector3(0, 0, -8f); r["ShR"] = new Vector3(0, 0, 8f);      // arms relaxed, a little away from the body
            r["ElL"] = r["ElR"] = new Vector3(-12f, 0, 0);                           // elbows slightly bent
        }
        public Pose Set(string j, float x, float yy, float z) { r[j] = new Vector3(x, yy, z); return this; }
    }

    // ---- the poses (Euler degrees). Conventions: leg forward = -x, knee bends = +x, arm forward = -x,
    //      left arm out = -z, right arm out = +z, elbow bends = -x ----
    static Pose HandOnHip(float breathe)
    {
        return new Pose { y = HipsY - 0.004f * breathe }
            .Set("Hips", 0, 0, 6f).Set("Chest", breathe * 1.5f, 0, -9f).Set("Head", -4f + breathe, 0, 9f)
            .Set("ShR", 8f, 0, 48f).Set("ElR", -25f, 0, -105f).Set("ShL", -5f, 0, -12f).Set("ElL", -18f, 0, 0)
            .Set("HipR", -6f, 0, 6f).Set("KnR", 14f, 0, 0);
    }

    static Pose WalkPose(float t, float legA, float armA, float sway, bool catwalk, float lean, float elbow)
    {
        float ph = t * Mathf.PI * 2f, sw = Mathf.Sin(ph);
        float inward = catwalk ? 4f : 0f;
        var p = new Pose();
        p.Set("HipL", -sw * legA, 0, -inward).Set("HipR", sw * legA, 0, inward);
        p.Set("KnL", 8f + 30f * Mathf.Max(0f, Mathf.Sin(ph - 1.4f)), 0, 0);
        p.Set("KnR", 8f + 30f * Mathf.Max(0f, Mathf.Sin(ph + Mathf.PI - 1.4f)), 0, 0);
        float sw2 = Mathf.Sin(ph) * sway;
        p.Set("Hips", 0, sw2 * (catwalk ? 1.2f : 0.6f), sw2).Set("Chest", lean, -sw2 * 0.8f, -sw2 * 1.3f);
        p.Set("ShL", sw * armA, 0, -8f).Set("ShR", -sw * armA, 0, 8f).Set("ElL", elbow, 0, 0).Set("ElR", elbow, 0, 0);
        p.y = HipsY + Mathf.Abs(Mathf.Cos(ph)) * 0.018f - (1f - Mathf.Cos(Mathf.Abs(sw) * legA * Mathf.Deg2Rad)) * 0.43f;
        return p;
    }

    static Pose DancePose(float t)
    {
        float ph = t * Mathf.PI * 2f;          // one clip = 2 beats left/right
        float beat = Mathf.Abs(Mathf.Sin(ph * 2f));
        var p = new Pose { y = HipsY - 0.05f * beat };
        float s = Mathf.Sin(ph);
        p.Set("Hips", 0, 18f * s, 9f * s).Set("Chest", 4f, -10f * s, -12f * s).Set("Head", -6f * beat, 0, 10f * s);
        p.Set("KnL", 22f * beat, 0, 0).Set("KnR", 22f * beat, 0, 0).Set("HipL", -14f * beat, 0, -4f).Set("HipR", -14f * beat, 0, 4f);
        // arms: one up, one down, swapping every beat
        p.Set("ShL", -20f, 0, -95f - 55f * s).Set("ShR", -20f, 0, 95f - 55f * s);
        p.Set("ElL", -40f - 30f * beat, 0, 0).Set("ElR", -40f - 30f * beat, 0, 0);
        return p;
    }

    static Pose CheerPose(float t)
    {
        float w = Mathf.Sin(t * Mathf.PI * 2f), jump = Mathf.Max(0f, Mathf.Sin(t * Mathf.PI * 2f));
        return new Pose { y = HipsY + 0.04f * jump }
            .Set("ShL", 0, 0, -150f - 12f * w).Set("ShR", 0, 0, 150f + 12f * w).Set("ElL", -10f, 0, 0).Set("ElR", -10f, 0, 0)
            .Set("Head", -12f, 0, 0).Set("KnL", 12f * (1f - jump), 0, 0).Set("KnR", 12f * (1f - jump), 0, 0);
    }

    static Pose SadPose(float t)
    {
        float sob = Mathf.Sin(t * Mathf.PI * 4f) * 3f;
        return new Pose()
            .Set("ShL", -62f + sob, 0, 20f).Set("ShR", -62f + sob, 0, -20f).Set("ElL", -112f, 0, 0).Set("ElR", -112f, 0, 0)
            .Set("Head", 20f + sob, 0, 0).Set("Chest", 8f + sob * 0.5f, 0, 0);
    }

    // ---- building clips ----
    static void Curve(AnimationClip clip, string path, System.Type type, string prop, List<Keyframe> keys)
    {
        var c = new AnimationCurve(keys.ToArray());
        for (int i = 0; i < c.length; i++)   // ClampedAuto tangents = smooth ease in / ease out between keys
        {
            AnimationUtility.SetKeyLeftTangentMode(c, i, AnimationUtility.TangentMode.ClampedAuto);
            AnimationUtility.SetKeyRightTangentMode(c, i, AnimationUtility.TangentMode.ClampedAuto);
        }
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, type, prop), c);
    }

    // a clip from a list of (time, pose) keyframes
    static AnimationClip MakeClip(string name, bool loop, IList<KeyValuePair<float, Pose>> frames)
    {
        var clip = new AnimationClip { name = name, frameRate = 30f };
        foreach (var j in JointPath)
            for (int axis = 0; axis < 3; axis++)
            {
                var keys = new List<Keyframe>();
                foreach (var f in frames) keys.Add(new Keyframe(f.Key, f.Value.r[j.Key][axis]));
                Curve(clip, j.Value, typeof(Transform), "localEulerAnglesRaw." + "xyz"[axis], keys);
            }
        var ky = new List<Keyframe>(); var k0 = new List<Keyframe>();
        foreach (var f in frames) { ky.Add(new Keyframe(f.Key, f.Value.y)); k0.Add(new Keyframe(f.Key, 0f)); }
        Curve(clip, JointPath["Hips"], typeof(Transform), "m_LocalPosition.x", k0);
        Curve(clip, JointPath["Hips"], typeof(Transform), "m_LocalPosition.y", ky);
        Curve(clip, JointPath["Hips"], typeof(Transform), "m_LocalPosition.z", k0);
        var s = AnimationUtility.GetAnimationClipSettings(clip); s.loopTime = loop; AnimationUtility.SetAnimationClipSettings(clip, s);
        AssetDatabase.CreateAsset(clip, AnimFolder + "/Riri_" + name + ".anim");
        return clip;
    }

    // a looping clip sampled from a function of t (0..1)
    static AnimationClip SampledClip(string name, float length, int samples, System.Func<float, Pose> f)
    {
        var frames = new List<KeyValuePair<float, Pose>>();
        for (int i = 0; i <= samples; i++) frames.Add(new KeyValuePair<float, Pose>(length * i / samples, f(i == samples ? 0f : i / (float)samples)));
        return MakeClip(name, true, frames);
    }

    static KeyValuePair<float, Pose> K(float t, Pose p) { return new KeyValuePair<float, Pose>(t, p); }

    [MenuItem("Riri/Make Riri Animations")]
    public static void MakeRiriAnimatorMenu() { MakeRiriAnimator(); }

    public static RuntimeAnimatorController MakeRiriAnimator()
    {
        AssetDatabase.DeleteAsset(AnimFolder);
        AssetDatabase.CreateFolder("Assets", "Animations");

        var idle = SampledClip("Idle", 4f, 8, t => HandOnHip(Mathf.Sin(t * Mathf.PI * 2f)));
        var walk = SampledClip("Walk", 0.95f, 12, t => WalkPose(t, 30f, 22f, 3f, false, 0f, -22f));
        var run = SampledClip("Run", 0.6f, 12, t => WalkPose(t, 40f, 45f, 4f, false, 8f, -75f));
        var catwalk = SampledClip("Catwalk", 1.15f, 12, t => WalkPose(t, 24f, 14f, 7f, true, -2f, -20f));
        var dance = SampledClip("Dance", 1.2f, 16, DancePose);
        var cheer = SampledClip("Cheer", 0.7f, 8, CheerPose);
        var sad = SampledClip("Sad", 0.9f, 8, SadPose);
        var runwayPose = SampledClip("RunwayPose", 3f, 6, t => HandOnHip(Mathf.Sin(t * Mathf.PI * 2f) * 0.5f));

        // one-shot actions: hand-made keyframes, eased by the smooth tangents
        var rest = new Pose();
        var wave = MakeClip("Wave", false, new[] {
            K(0f, rest),
            K(0.35f, new Pose().Set("ShR", -10f, 0, 150f).Set("ElR", -20f, 0, 25f).Set("Head", 0, 0, 6f)),
            K(0.6f, new Pose().Set("ShR", -10f, 0, 150f).Set("ElR", -20f, 0, -25f).Set("Head", 0, 0, 6f)),
            K(0.85f, new Pose().Set("ShR", -10f, 0, 150f).Set("ElR", -20f, 0, 25f).Set("Head", 0, 0, 6f)),
            K(1.1f, new Pose().Set("ShR", -10f, 0, 150f).Set("ElR", -20f, 0, -25f).Set("Head", 0, 0, 6f)),
            K(1.5f, rest) });
        var kiss = MakeClip("Kiss", false, new[] {
            K(0f, rest),
            K(0.45f, new Pose().Set("ShR", -60f, 0, -14f).Set("ElR", -125f, 0, 0).Set("Head", 6f, 0, 8f)),           // hand to the lips
            K(0.75f, new Pose().Set("ShR", -60f, 0, -14f).Set("ElR", -125f, 0, 0).Set("Head", 6f, 0, 8f)),
            K(1.05f, new Pose().Set("ShR", -85f, 0, 18f).Set("ElR", -8f, 0, 0).Set("Head", -6f, 0, -4f).Set("Chest", -4f, 0, 0)),   // blow it away
            K(1.5f, new Pose().Set("ShR", -85f, 0, 18f).Set("ElR", -8f, 0, 0).Set("Head", -6f, 0, -4f)),
            K(1.9f, rest) });
        var spin = new Pose().Set("ShL", 0, 0, -80f).Set("ShR", 0, 0, 80f).Set("ElL", -5f, 0, 0).Set("ElR", -5f, 0, 0).Set("HipR", -20f, 0, 0).Set("KnR", 50f, 0, 0);
        var twirl = MakeClip("Twirl", false, new[] {
            K(0f, rest),
            K(0.25f, new Pose().Set("ShL", 0, 0, -80f).Set("ShR", 0, 0, 80f).Set("ElL", -5f, 0, 0).Set("ElR", -5f, 0, 0)),
            K(0.6f, Copy(spin).Set("Hips", 0, 180f, 0)),
            K(0.95f, Copy(spin).Set("Hips", 0, 360f, 0)),
            K(1.3f, new Pose().Set("Hips", 0, 360f, 0)) });
        var photo = new Pose().Set("Hips", 0, -15f, 8f).Set("Chest", -3f, 10f, -10f).Set("Head", -8f, -10f, 12f)
            .Set("ShR", -25f, 0, 150f).Set("ElR", -110f, 0, 0)        // right hand behind the head
            .Set("ShL", 8f, 0, 48f * -1f).Set("ElL", -25f, 0, 105f)   // left hand on the hip
            .Set("HipL", -12f, 0, -4f).Set("KnL", 18f, 0, 0);
        var photoPose = MakeClip("PhotoPose", false, new[] { K(0f, rest), K(0.4f, photo), K(2.2f, photo), K(2.6f, rest) });
        var sitPose = new Pose { y = 0.13f }.Set("HipL", -90f, 0, -4f).Set("KnL", 0, 0, 0).Set("HipR", -125f, 0, 6f).Set("KnR", 110f, 0, 0)
            .Set("Chest", -6f, 0, 0).Set("ShL", 18f, 0, -24f).Set("ElL", -5f, 0, 0).Set("ShR", -45f, 0, -10f).Set("ElR", -40f, 0, 0).Set("Head", -4f, 0, 8f);
        var sit = MakeClip("Sit", true, new[] { K(0f, sitPose), K(1.5f, Copy(sitPose).Set("Head", -2f, 0, 4f)), K(3f, sitPose) });

        // ---- the Animator Controller ----
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(AnimFolder + "/Riri.controller");
        ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
        foreach (var b in new[] { "Catwalk", "Cheer", "Sad", "Pose" }) ctrl.AddParameter(b, AnimatorControllerParameterType.Bool);
        var sm = ctrl.layers[0].stateMachine;

        var loco = ctrl.CreateBlendTreeInController("Locomotion", out BlendTree tree, 0);
        tree.blendParameter = "Speed"; tree.useAutomaticThresholds = false;
        tree.AddChild(idle, 0f); tree.AddChild(walk, 1f); tree.AddChild(run, 1.9f);
        sm.defaultState = loco;

        System.Func<string, Motion, AnimatorState> State = (n, m) => { var s = sm.AddState(n); s.motion = m; s.writeDefaultValues = true; return s; };
        var sCat = State("Catwalk", catwalk);
        T(loco, sCat, 0.2f).AddCondition(AnimatorConditionMode.If, 0, "Catwalk");
        T(sCat, loco, 0.2f).AddCondition(AnimatorConditionMode.IfNot, 0, "Catwalk");

        foreach (var pair in new (string, Motion, string)[] { ("Cheer", cheer, "Cheer"), ("Sad", sad, "Sad"), ("RunwayPose", runwayPose, "Pose") })
        {
            var s = State(pair.Item1, pair.Item2);
            var a = sm.AddAnyStateTransition(s); a.duration = 0.25f; a.canTransitionToSelf = false;
            a.AddCondition(AnimatorConditionMode.If, 0, pair.Item3);
            T(s, loco, 0.3f).AddCondition(AnimatorConditionMode.IfNot, 0, pair.Item3);
        }
        foreach (var pair in new (string, Motion)[] { ("Dance", dance), ("Sit", sit) })   // loops: stop when Riri walks
            T(State(pair.Item1, pair.Item2), loco, 0.3f).AddCondition(AnimatorConditionMode.Greater, 0.15f, "Speed");
        foreach (var pair in new (string, Motion)[] { ("Wave", wave), ("Kiss", kiss), ("Twirl", twirl), ("PhotoPose", photoPose) })   // play once
        {
            var tr = T(State(pair.Item1, pair.Item2), loco, 0.25f);
            tr.hasExitTime = true; tr.exitTime = 0.95f;
        }
        AssetDatabase.SaveAssets();
        return ctrl;
    }

    static AnimatorStateTransition T(AnimatorState from, AnimatorState to, float dur)
    {
        var t = from.AddTransition(to); t.hasExitTime = false; t.duration = dur; return t;
    }

    static Pose Copy(Pose p)
    {
        var c = new Pose { y = p.y };
        foreach (var kv in p.r) c.r[kv.Key] = kv.Value;
        return c;
    }
}
