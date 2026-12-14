// Riri's Dream House - simple first-person walker for exploring the house.
// W A S D = walk, Shift = run, mouse = look around,
// Esc = free the mouse cursor, left click = lock it again.
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonWalker : MonoBehaviour
{
    public float walkSpeed = 3.5f;
    public float runSpeed = 6.5f;
    public float mouseSensitivity = 0.12f;
    public float gravity = -15f;
    public Transform cam;

    CharacterController cc;
    float pitch;      // looking up/down (rotation around X, only the camera)
    float vy;         // vertical speed for gravity
    float ignoreMouseUntil;   // right after Play (or after locking the cursor) the first mouse jump is ignored

    void Start()
    {
        cc = GetComponent<CharacterController>();
        LockCursor(true);
    }

    void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
        if (locked) ignoreMouseUntil = Time.time + 0.4f;
    }

    void Update()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (kb == null) return;

        if (kb.escapeKey.wasPressedThisFrame) LockCursor(false);
        if (mouse != null && mouse.leftButton.wasPressedThisFrame) LockCursor(true);

        // look around: the body turns left/right (Y), the camera tilts up/down (X)
        if (mouse != null && Cursor.lockState == CursorLockMode.Locked && Time.time >= ignoreMouseUntil)
        {
            Vector2 d = mouse.delta.ReadValue() * mouseSensitivity;
            transform.Rotate(0f, d.x, 0f);
            pitch = Mathf.Clamp(pitch - d.y, -80f, 80f);
            cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        // walk: input is turned into a direction relative to where we are looking
        Vector2 input = Vector2.zero;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) input.y += 1;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) input.y -= 1;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input.x -= 1;
        float speed = kb.leftShiftKey.isPressed ? runSpeed : walkSpeed;
        Vector3 move = (transform.right * input.x + transform.forward * input.y).normalized * speed;

        // gravity keeps us on the floor and lets us walk down the stairs
        if (cc.isGrounded && vy < 0) vy = -2f;
        vy += gravity * Time.deltaTime;
        move.y = vy;

        cc.Move(move * Time.deltaTime);
    }
}
