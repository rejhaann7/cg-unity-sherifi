// Riri's Dream House - turns an object slowly around its own vertical axis (the clothes carousels in the closets)
using UnityEngine;

public class Spinner : MonoBehaviour
{
    public float degreesPerSecond = 14f;

    void Update()
    {
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
    }
}
