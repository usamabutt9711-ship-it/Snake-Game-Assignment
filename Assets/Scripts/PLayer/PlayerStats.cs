using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public float forwardSpeed = 6f;

    public void ReduceSpeed(float amount)
    {
        forwardSpeed -= amount;
        if (forwardSpeed < 2f)
            forwardSpeed = 2f;
    }
}