using UnityEngine;

public class NumberPickup : MonoBehaviour
{
    public int value = 2;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameEvents.NumberCollected(value);
            Destroy(gameObject);
        }
    }
}
