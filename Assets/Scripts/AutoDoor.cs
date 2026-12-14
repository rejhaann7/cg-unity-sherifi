// Riri's Dream House - door that opens by itself when the player comes close.
// Put it on the door's hinge (pivot). The door leaf is a child of the pivot.
using UnityEngine;

public class AutoDoor : MonoBehaviour
{
    public float openAngle = 100f;    // how far the door turns when open (degrees)
    public float openDistance = 4f;   // player closer than this -> door opens
    public float speed = 4f;          // how fast it swings
    public Vector3 checkPoint;        // world position used to measure the distance (middle of the doorway)

    Quaternion closedRot, openRot;
    Transform player;

    void Start()
    {
        closedRot = transform.localRotation;
        openRot = closedRot * Quaternion.Euler(0f, openAngle, 0f);
        var p = GameObject.Find("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;
        bool near = Vector3.Distance(player.position, checkPoint) < openDistance;
        // Slerp moves a little each frame towards the target rotation = smooth swing
        transform.localRotation = Quaternion.Slerp(transform.localRotation, near ? openRot : closedRot, Time.deltaTime * speed);
    }
}
