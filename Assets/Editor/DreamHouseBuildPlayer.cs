// Riri's Dream House - one-click builds
//   Riri -> Build Windows : Builds/Windows/RirisDreamHouse.exe (for the GitHub release v1.0)
//   Riri -> Build WebGL   : Builds/WebGL (the live version on GitHub Pages)
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class DreamHouseBuildPlayer
{
    static string[] Scenes() { return new[] { "Assets/Scenes/DreamHouse.unity" }; }

    [MenuItem("Riri/Build Windows")]
    public static void BuildWindows()
    {
        Build(new BuildPlayerOptions
        {
            scenes = Scenes(), locationPathName = "Builds/Windows/RirisDreamHouse.exe",
            target = BuildTarget.StandaloneWindows64, targetGroup = BuildTargetGroup.Standalone, options = BuildOptions.None
        });
    }

    // zips the Windows build (without Unity's debug "BackUpThisFolder" folder) for the GitHub release
    [MenuItem("Riri/Zip Windows Build")]
    public static void ZipWindows()
    {
        string src = "Builds/Windows", zip = "Builds/RirisDreamHouse_Windows_v1.0.zip";
        if (System.IO.File.Exists(zip)) System.IO.File.Delete(zip);
        using (var z = System.IO.Compression.ZipFile.Open(zip, System.IO.Compression.ZipArchiveMode.Create))
            foreach (var f in System.IO.Directory.GetFiles(src, "*", System.IO.SearchOption.AllDirectories))
            {
                string rel = f.Substring(src.Length + 1).Replace('\\', '/');
                if (rel.Contains("DontShipItWithYourGame")) continue;
                System.IO.Compression.ZipFileExtensions.CreateEntryFromFile(z, f, "RirisDreamHouse/" + rel);
            }
        Debug.Log("ZIP ready: " + zip + "  " + (new System.IO.FileInfo(zip).Length / 1048576f).ToString("0.0") + " MB");
    }

    [MenuItem("Riri/Build WebGL")]
    public static void BuildWebGL()
    {
        // GitHub Pages does not send "Content-Encoding" headers, so the gzip files must be unpacked by the page itself
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.None;
        PlayerSettings.WebGL.dataCaching = true;
        UseQualityForWebGL("PC");   // the "Mobile" level strips the post-processing shaders, so the screen stays black
        Build(new BuildPlayerOptions
        {
            scenes = Scenes(), locationPathName = "Builds/WebGL",
            target = BuildTarget.WebGL, targetGroup = BuildTargetGroup.WebGL, options = BuildOptions.None
        });
    }

    // QualitySettings keeps a default quality level per platform (a map platform -> level index)
    static void UseQualityForWebGL(string levelName)
    {
        int level = System.Array.IndexOf(QualitySettings.names, levelName);
        if (level < 0) return;
        var asset = AssetDatabase.LoadMainAssetAtPath("ProjectSettings/QualitySettings.asset");
        var so = new SerializedObject(asset);
        var map = so.FindProperty("m_PerPlatformDefaultQuality");
        for (int i = 0; i < map.arraySize; i++)
        {
            var e = map.GetArrayElementAtIndex(i);
            if (e.FindPropertyRelative("first").stringValue == "WebGL") e.FindPropertyRelative("second").intValue = level;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        Debug.Log("WebGL quality level set to " + levelName);
    }

    static void Build(BuildPlayerOptions o)
    {
        BuildReport r = BuildPipeline.BuildPlayer(o);
        var s = r.summary;
        Debug.Log("BUILD " + o.target + ": " + s.result + "  size " + (s.totalSize / 1048576f).ToString("0.0") + " MB  time " + s.totalTime + "  errors " + s.totalErrors);
    }
}
