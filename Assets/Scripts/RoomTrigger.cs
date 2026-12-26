// Riri's Dream House - a trigger zone (collider with "Is Trigger" on).
// Riri's CharacterController does not bump into it; Unity only calls OnTriggerEnter / OnTriggerExit
// when she walks in or out, and we show a message.
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class RoomTrigger : MonoBehaviour
{
    [TextArea] public string message = "Press O to open the wardrobe";

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<RiriController>() != null && FashionGame.Instance != null)
            FashionGame.Instance.ShowToast(message);
    }
}
