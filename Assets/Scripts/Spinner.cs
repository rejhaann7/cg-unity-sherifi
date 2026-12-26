// Riri's Dream House - moves, turns and scales an object every frame, using Time.deltaTime
//   - the clothes carousels in the closets only turn (bobHeight = 0, pulse = 0)
//   - the Blender perfume on the closet island turns, floats up and down and gently "breathes" (gets bigger/smaller)
// Time.deltaTime = seconds since the last frame, so the speed is the same at 30 FPS or 144 FPS.
using UnityEngine;

public class Spinner : MonoBehaviour
{
    public float degreesPerSecond = 14f;   // rotation speed
    public float bobHeight = 0f;           // how far it moves up and down (metres)
    public float bobSpeed = 1.5f;          // up/down waves per second (radians)
    public float pulse = 0f;               // how much it scales: 0.05 = +/- 5 %

    Vector3 startPos, startScale;
    float t;

    void Start()
    {
        startPos = transform.localPosition;
        startScale = transform.localScale;
    }

    void Update()
    {
        t += Time.deltaTime;
        // ROTATE: degrees per second x seconds of this frame
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        // MOVE: a sine wave up and down around the start position
        if (bobHeight > 0f) transform.localPosition = startPos + Vector3.up * (Mathf.Sin(t * bobSpeed) * 0.5f + 0.5f) * bobHeight;
        // SCALE: a slow pulse around the start size
        if (pulse > 0f) transform.localScale = startScale * (1f + Mathf.Sin(t * bobSpeed * 2f) * pulse);
    }
}
