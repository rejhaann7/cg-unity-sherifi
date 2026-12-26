// Riri's Dream House - our own Bezier curve (no spline package).
// A cubic Bezier curve has 4 control points: it starts at P0, ends at P3,
// and P1/P2 "pull" the curve towards them without the curve passing through them.
using UnityEngine;

public static class BezierCurve
{
    // De Casteljau's algorithm: interpolate between every pair of neighbouring points with Lerp(t),
    // which gives one point less; repeat until a single point is left. That point is on the curve.
    //   level 1: P0P1, P1P2, P2P3   (3 points)
    //   level 2: two points
    //   level 3: one point = B(t)
    public static Vector3 Evaluate(Vector3[] points, float t)
    {
        var tmp = (Vector3[])points.Clone();
        for (int count = tmp.Length - 1; count > 0; count--)
            for (int i = 0; i < count; i++)
                tmp[i] = Vector3.Lerp(tmp[i], tmp[i + 1], t);
        return tmp[0];
    }

    // direction of travel at t (small step forward minus the point) - used to aim the camera along the rail
    public static Vector3 Tangent(Vector3[] points, float t)
    {
        float a = Mathf.Clamp01(t - 0.01f), b = Mathf.Clamp01(t + 0.01f);
        return (Evaluate(points, b) - Evaluate(points, a)).normalized;
    }
}
