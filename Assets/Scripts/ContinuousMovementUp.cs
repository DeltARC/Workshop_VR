
using UnityEngine;

public class ContinuousMovementUp : MonoBehaviour
{
    [Header("Floating Settings")]
    [SerializeField] private float amplitude = 0.25f;
    [SerializeField] private float speed = 1f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.localPosition;
    }

    private void Update()
    {
        float newZ = startPosition.z + Mathf.Sin(Time.time * speed) * amplitude;

        transform.localPosition = new Vector3(
            startPosition.x,
            startPosition.y,
            newZ
        );
    }
}
