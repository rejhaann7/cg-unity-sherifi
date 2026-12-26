// Riri's Dream House - physics: gift boxes that rain down when Riri wins a show.
// They are real Rigidbodies: gravity pulls them down, they bounce on the floor and on each other,
// and OnCollisionEnter plays a little "pop" when they hit something hard enough.
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class GiftBox : MonoBehaviour
{
    public AudioClip pop;
    public float lifeTime = 9f;
    int hits;
    Vector3 startScale;

    void Start() { startScale = transform.localScale; }

    // called by the physics engine when this box's collider touches another collider
    void OnCollisionEnter(Collision collision)
    {
        if (pop != null && hits < 3 && collision.relativeVelocity.magnitude > 1.5f)
        {
            hits++;
            AudioSource.PlayClipAtPoint(pop, transform.position, 0.35f);
        }
    }

    void Update()
    {
        lifeTime -= Time.deltaTime;
        if (lifeTime < 1f) transform.localScale = startScale * Mathf.Max(0f, lifeTime);   // shrink away in the last second
        if (lifeTime <= 0f) Destroy(gameObject);
    }
}
