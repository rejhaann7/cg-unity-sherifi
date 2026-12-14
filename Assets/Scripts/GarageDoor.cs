// Riri's Dream House - garage door that opens by itself (version 8).
// When the player comes closer than openDistance to checkPoint, the door tilts up and slides under the ceiling
// (like a real up-and-over garage door). When the player goes away, it closes again.
using UnityEngine;

public class GarageDoor : MonoBehaviour
{
    public Vector3 openPos;           // local position when the door is open (lying under the ceiling)
    public Vector3 openEuler;         // local rotation when open (degrees)
    public Vector3 checkPoint;        // world position in the middle of the door opening
    public float openDistance = 5f;   // player closer than this -> door opens
    public float speed = 2.5f;        // how fast it moves

    Vector3 closedPos;
    Quaternion closedRot, openRot;
    Transform player;

    void Start()
    {
        closedPos = transform.localPosition;
        closedRot = transform.localRotation;
        openRot = Quaternion.Euler(openEuler);
        var p = GameObject.Find("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;
        bool near = Vector3.Distance(player.position, checkPoint) < openDistance;
        float t = Time.deltaTime * speed;
        // Lerp / Slerp move a little each frame towards the target = smooth movement
        transform.localPosition = Vector3.Lerp(transform.localPosition, near ? openPos : closedPos, t);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, near ? openRot : closedRot, t);
    }
}
