using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float forwardSpeed = 6f;
    public float horizontalSpeed = 12f;
    public float horizontalLimit = 4f;

    [Header("Smoothing")]
    public float smoothTime = 0.1f;

    private SwipeInput input;
    private float currentVelocity;

    void Awake()
    {
        input = GetComponent<SwipeInput>();
    }

    void Update()
    {
        Move();
    }

    void Move()
    {
        transform.position += Vector3.forward * forwardSpeed * Time.deltaTime;

        float targetX = transform.position.x +
                        input.GetHorizontal() * horizontalSpeed;

        targetX = Mathf.Clamp(targetX, -horizontalLimit, horizontalLimit);

        float smoothX = Mathf.SmoothDamp(
            transform.position.x,
            targetX,
            ref currentVelocity,
            smoothTime
        );

        transform.position = new Vector3(
            smoothX,
            transform.position.y,
            transform.position.z
        );
    }
}
