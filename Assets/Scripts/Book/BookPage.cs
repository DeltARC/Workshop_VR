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
    private float currentAngle = 0f;
    private bool isRotating = false;

    public bool IsRotating => isRotating;

    public AudioSource PageAudio;

    public AudioClip[] PageSounds;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;

        initialRotation = transform.localRotation;
    }

    private void PlayRandomSound(AudioSource source, AudioClip[] sounds)
    {
        if (sounds.Length == 0) return;

        AudioClip clip = sounds[Random.Range(0, sounds.Length)];

        source.PlayOneShot(clip);
    }

    public void TurnPage()
    {
        if (!IsTurnable || isRotating)
            return;

        float targetAngle = OnTheLeft
            ? currentAngle - 180f
            : currentAngle + 180f;

        StartCoroutine(RotatePage(targetAngle));
    }

    private IEnumerator RotatePage(float targetAngle)
    {
        isRotating = true;

        float startAngle = currentAngle;
        float elapsed = 0f;

        while (elapsed < rotationDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / rotationDuration);
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

            currentAngle = Mathf.Lerp(startAngle, targetAngle, smoothProgress);

            transform.localRotation = initialRotation *
                Quaternion.AngleAxis(currentAngle, rotationAxis.normalized);

            PlayRandomSound(PageAudio, PageSounds);

            yield return null;
        }

        currentAngle = targetAngle;

        transform.localRotation = initialRotation *
            Quaternion.AngleAxis(currentAngle, rotationAxis.normalized);

        isRotating = false;
    }
}
