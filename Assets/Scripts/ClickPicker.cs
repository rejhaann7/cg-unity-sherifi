// Riri's Dream House - ray casting from the camera.
// Left click (mouse locked = the dot in the middle of the screen, mouse free = the mouse position):
// we shoot a ray from the camera into the scene with Physics.Raycast. The first collider it hits is the
// picked object: its name and distance are shown, and small decor objects (perfume, vases, trophies...) jump.
using UnityEngine;
using UnityEngine.InputSystem;

public class ClickPicker : MonoBehaviour
{
    public float maxDistance = 9f;
    static readonly string[] Keys = { "Perfume", "Vase", "Handbag", "Trophy", "Teddy", "Mirror", "Ball", "TVScreen", "Piano", "Cake", "Lamp", "Award", "Crystal", "Pouf", "Pillow", "Cushion", "Book", "Shoe", "Candle", "Plant", "Pot", "Flower", "Cup", "Bottle", "Box", "Hat", "Dress", "Bag", "Clock", "Frame", "Pouf" };

    Transform bouncing; Vector3 bounceScale; float bounceT;

    void Update()
    {
        var mouse = Mouse.current;
        var game = FashionGame.Instance;
        Camera cam = game != null ? game.PlayerCam : null;
        if (mouse == null || cam == null || !game.CanPick) return;

        if (mouse.leftButton.wasPressedThisFrame && GUIUtility.hotControl == 0)
        {
            // ray from the camera: through the screen centre when the cursor is locked, else through the mouse
            Ray ray = Cursor.lockState == CursorLockMode.Locked
                ? cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f))
                : cam.ScreenPointToRay(mouse.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, ~0, QueryTriggerInteraction.Ignore))
            {
                // a "fun" object (perfume, vase...) jumps; anything else just tells you what the ray hit
                Transform picked = FindPickable(hit.transform);
                if (picked != null) Pick(picked, game);
                else if (hit.transform.GetComponent<RiriController>() == null)
                    game.ShowToast("Ray hit: " + hit.transform.name + "  (" + hit.distance.ToString("0.0") + " m away)");
            }
        }

        // small "jump" animation of the picked object (scale up and back with a sine)
        if (bouncing != null)
        {
            bounceT += Time.deltaTime * 4f;
            float k = 1f + 0.25f * Mathf.Sin(Mathf.Min(bounceT, 1f) * Mathf.PI);
            bouncing.localScale = bounceScale * k;
            if (bounceT >= 1f) { bouncing.localScale = bounceScale; bouncing = null; }
        }
    }

    static Transform FindPickable(Transform t)
    {
        for (int up = 0; t != null && up < 3; up++, t = t.parent)
            foreach (var k in Keys) if (t.name.StartsWith(k)) return t;
        return null;
    }

    void Pick(Transform t, FashionGame game)
    {
        if (bouncing != null) bouncing.localScale = bounceScale;
        bouncing = t; bounceScale = t.localScale; bounceT = 0f;
        game.ShowToast("You picked: " + t.name);
    }
}
