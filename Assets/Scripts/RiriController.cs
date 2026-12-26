// Riri's Dream House - you play as Riri (third person).
// W A S D = walk (relative to the camera), Shift = run, mouse = turn the camera, scroll = zoom,
// C = look at Riri from the front, V = switch between third person and first person, Esc = free the mouse, left click = lock it again.
// 1-6 = doll moves (dance, wave, kiss, twirl, photo pose, sit).
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class RiriController : MonoBehaviour
{
    public Transform cam;
    public float walkSpeed = 2.6f, runSpeed = 5f, gravity = -15f, mouseSensitivity = 0.12f;

    [HideInInspector] public bool controlEnabled = true;   // FashionGame turns it off in menus and on the runway
    [HideInInspector] public bool cameraOverride;          // FashionGame moves the camera itself (menu, runway)
    [HideInInspector] public bool autoWalk;                // FashionGame drives Riri (runway)

    CharacterController cc;
    RiriDoll doll;
    float yaw, pitch = 12f, dist = 3.2f, vy, ignoreMouseUntil;
    bool firstPerson;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        doll = GetComponent<RiriDoll>();
        if (cam != null) cam.SetParent(null, true);   // the camera follows by itself (smooth, does not go through walls)
        yaw = transform.eulerAngles.y;
    }

    public void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
        if (locked) ignoreMouseUntil = Time.time + 0.3f;
    }

    // put Riri somewhere (CharacterController must be off while we move it)
    public void Teleport(Vector3 pos, float facing)
    {
        cc.enabled = false; transform.position = pos; transform.rotation = Quaternion.Euler(0, facing, 0); cc.enabled = true;
        yaw = facing; pitch = 12f; vy = 0f;
    }
    public void FaceCameraBehind() { yaw = transform.eulerAngles.y; }

    void Update()
    {
        var kb = Keyboard.current; var mouse = Mouse.current;
        if (kb == null) return;
        Vector3 move = Vector3.zero;
        if (controlEnabled)
        {
            if (kb.escapeKey.wasPressedThisFrame) LockCursor(false);
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && GUIUtility.hotControl == 0) LockCursor(true);
            if (kb.cKey.wasPressedThisFrame) { yaw = transform.eulerAngles.y + 180f; pitch = 6f; dist = 2.6f; }   // look at Riri from the front
            if (kb.vKey.wasPressedThisFrame) { firstPerson = !firstPerson; if (doll != null) doll.SetVisible(!firstPerson); }
            // doll moves: 1 dance, 2 wave, 3 blow a kiss, 4 twirl, 5 photo pose, 6 sit
            if (doll != null)
            {
                Key[] keys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6 };
                for (int i = 0; i < keys.Length; i++) if (kb[keys[i]].wasPressedThisFrame) doll.PlayMove(i);
            }
            if (mouse != null && Cursor.lockState == CursorLockMode.Locked && Time.time >= ignoreMouseUntil)
            {
                Vector2 d = mouse.delta.ReadValue() * mouseSensitivity;
                yaw += d.x; pitch = Mathf.Clamp(pitch - d.y, firstPerson ? -75f : -25f, firstPerson ? 75f : 65f);
            }
            if (mouse != null) dist = Mathf.Clamp(dist - mouse.scroll.ReadValue().y * 0.002f, 1.4f, 6f);
            Vector2 input = Vector2.zero;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) input.y += 1;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) input.y -= 1;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input.x -= 1;
            bool run = kb.leftShiftKey.isPressed;
            if (input.sqrMagnitude > 0.01f)
            {
                move = Quaternion.Euler(0, yaw, 0) * new Vector3(input.x, 0, input.y).normalized * (run ? runSpeed : walkSpeed);
                if (firstPerson) transform.rotation = Quaternion.Euler(0, yaw, 0);
                else transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 1f - Mathf.Exp(-Time.deltaTime * 12f));
            }
            else if (firstPerson) transform.rotation = Quaternion.Euler(0, yaw, 0);
            if (doll != null) doll.speed = move.magnitude / walkSpeed;
        }
        else if (!autoWalk && doll != null) doll.speed = 0f;

        if (cc.enabled)
        {
            if (cc.isGrounded && vy < 0) vy = -2f;
            vy += gravity * Time.deltaTime;
            move.y = vy;
            cc.Move(move * Time.deltaTime);
        }
    }

    void LateUpdate()
    {
        if (cam == null || cameraOverride) return;
        if (firstPerson)
        {
            cam.position = transform.position + Vector3.up * 1.6f + transform.forward * 0.1f;
            cam.rotation = Quaternion.Euler(pitch, yaw, 0);
            return;
        }
        Vector3 pivot = transform.position + Vector3.up * 1.45f;
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0);
        Vector3 back = rot * Vector3.back;
        float d = dist;
        // do not go through walls: stop the camera in front of whatever is behind Riri
        if (Physics.SphereCast(pivot, 0.2f, back, out RaycastHit hit, dist, ~0, QueryTriggerInteraction.Ignore))
            d = Mathf.Max(0.35f, hit.distance - 0.05f);
        cam.position = pivot + back * d;
        cam.rotation = rot;
    }
}
