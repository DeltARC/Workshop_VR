using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BookPage : MonoBehaviour
{
    [Header("Page State")]
    public bool IsTurnable = false;
    public bool OnTheLeft = false;

    [Header("Rotation Settings")]
    [SerializeField] private Vector3 rotationAxis = Vector3.up;
    [SerializeField] private float rotationDuration = 0.6f;

    private Rigidbody rb;
    private Quaternion initialRotation;
    private bool isRotating = false;
    public bool IsRotating => isRotating;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;

        initialRotation = transform.localRotation;
    }

    public void TurnPage()
    {
        if (!IsTurnable || isRotating)
            return;

        float angle = OnTheLeft ? -180f : 180f;

        Quaternion targetRotation =
            initialRotation * Quaternion.AngleAxis(angle, rotationAxis.normalized);

        StartCoroutine(RotatePage(targetRotation));
    }

    private IEnumerator RotatePage(Quaternion targetRotation)
    {
        isRotating = true;

        Quaternion startRotation = transform.localRotation;
        float elapsed = 0f;

        while (elapsed < rotationDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / rotationDuration);
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

            transform.localRotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                smoothProgress
            );

            yield return null;
        }

        transform.localRotation = targetRotation;
        isRotating = false;
    }
}
