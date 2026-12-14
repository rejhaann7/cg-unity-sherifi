// Riri's Dream House - makes the light pattern on the water move slowly, so the pool looks alive
using UnityEngine;

public class WaterFlow : MonoBehaviour
{
    public Vector2 speed = new Vector2(0.025f, 0.015f);
    Material mat;

    void Start()
    {
        var r = GetComponent<Renderer>();
        if (r != null) mat = r.material;   // own copy of the material for this object
    }

    void Update()
    {
        if (mat == null) return;
        Vector2 offset = speed * Time.time;
        mat.SetTextureOffset("_BaseMap", offset);
        mat.mainTextureOffset = offset;
    }
}
