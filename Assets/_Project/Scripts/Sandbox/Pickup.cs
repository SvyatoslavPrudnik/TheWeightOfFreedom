using UnityEngine;

// Подбираемый предмет: исчезает, когда в его триггер входит игрок.
public class Pickup : MonoBehaviour
{
    private const string PlayerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(PlayerTag))
        {
            return;
        }

        Debug.Log($"Подобрано: {name}");
        Destroy(gameObject);
    }
}
