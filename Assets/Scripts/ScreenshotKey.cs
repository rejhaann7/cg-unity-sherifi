// Riri's Dream House - screenshot helper (used to make the README / slide pictures)
//   F12 = one screenshot at double resolution  -> <project>/Screenshots/shot_*.png
//   F11 = record a short clip as 45 frames      -> <project>/Screenshots/gif/frame_###.png (turned into a GIF later)
// It creates itself when the game starts, so it does not need to be in the scene.
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ScreenshotKey : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        var go = new GameObject("ScreenshotKey");
        DontDestroyOnLoad(go);
        go.AddComponent<ScreenshotKey>();
    }

    bool recording;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.f12Key.wasPressedThisFrame)
        {
            System.IO.Directory.CreateDirectory("Screenshots");
            string file = "Screenshots/shot_" + System.DateTime.Now.ToString("HHmmss_fff") + ".png";
            ScreenCapture.CaptureScreenshot(file, 2);
            Debug.Log("Screenshot saved: " + file);
        }
        if (kb.f11Key.wasPressedThisFrame && !recording) StartCoroutine(Record());
    }

    IEnumerator Record()
    {
        recording = true;
        System.IO.Directory.CreateDirectory("Screenshots/gif");
        for (int i = 0; i < 45; i++)
        {
            ScreenCapture.CaptureScreenshot("Screenshots/gif/frame_" + i.ToString("000") + ".png", 1);
            yield return new WaitForSecondsRealtime(0.1f);
        }
        Debug.Log("GIF frames saved in Screenshots/gif");
        recording = false;
    }
}
