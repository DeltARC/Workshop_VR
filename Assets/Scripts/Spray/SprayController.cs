using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class SprayController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;
    [SerializeField] private Transform trigger;
    [SerializeField] private Transform sprayPoint;
    [SerializeField] private GameObject spraySphere;

    [Header("Audio")]
    [SerializeField] private AudioSource sprayAudio;
    public AudioClip[] spraySounds;

    [Header("Water Projectile")]
    [SerializeField] private float spraySpeed = 4f;
    [SerializeField] private float sprayDistance = 5f;
    [SerializeField] private ParticleSystem sprayParticles;

    [Header("Trigger Settings")]
    [SerializeField] private float triggerAngle = 30f;
    [SerializeField] private float triggerSpeed = 15f;

    [Header("Spray Settings")]
    [SerializeField] private float sprayDuration = 1f;

    [Header("Input")]
    [SerializeField] private InputActionReference leftTrigger;
    [SerializeField] private InputActionReference rightTrigger;

    private Quaternion initialTriggerRotation;
    private Quaternion pressedTriggerRotation;

    private InputAction currentInput;

    private bool isHeld;
    private bool isSpraying;
    private float sprayTimer;

    private void Awake()
    {
        initialTriggerRotation = trigger.localRotation;

        pressedTriggerRotation =
            initialTriggerRotation *
            Quaternion.Euler(0f, -triggerAngle, 0f);

        spraySphere.SetActive(false);
    }

    private void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrab);
        grabInteractable.selectExited.RemoveListener(OnRelease);

        DisableCurrentInput();
    }

   private void OnGrab(SelectEnterEventArgs args)
{
    isHeld = true;

    Transform current = args.interactorObject.transform;

    bool isLeftHand = false;
    bool isRightHand = false;

    // Parcourt toute la hiérarchie de l'interacteur
    while (current != null)
    {
        string objectName = current.name.ToLower();

        if (objectName.Contains("left"))
            isLeftHand = true;

        if (objectName.Contains("right"))
            isRightHand = true;

        current = current.parent;
    }

    if (isLeftHand)
    {
        currentInput = leftTrigger.action;
        Debug.Log("Spray : MAIN GAUCHE");
    }
    else if (isRightHand)
    {
        currentInput = rightTrigger.action;
        Debug.Log("Spray : MAIN DROITE");
    }
    else
    {
        Debug.LogError("Impossible d'identifier la main !");
        isHeld = false;
        return;
    }

    Debug.Log("Input utilisé : " + currentInput.name);
}

    private void OnRelease(SelectExitEventArgs args)
    {
        isHeld = false;

        DisableCurrentInput();

        isSpraying = false;
        spraySphere.SetActive(false);
    }

    private void DisableCurrentInput()
    {
            currentInput = null;
    }

    private void Update()
    {
        if (!isHeld)
            return;

        bool pressed = currentInput != null &&
                       currentInput.IsPressed();

        // Animate trigger
        Quaternion targetRotation = pressed
            ? pressedTriggerRotation
            : initialTriggerRotation;

        trigger.localRotation = Quaternion.Lerp(
            trigger.localRotation,
            targetRotation,
            Time.deltaTime * triggerSpeed
        );

        // Start spraying
        if (pressed && !isSpraying)
        {
            StartSpraying();
        }

        // Spray duration
// Spray movement and duration
        if (isSpraying)
        {
            spraySphere.transform.position +=
                spraySphere.transform.forward *
                spraySpeed * Time.deltaTime;

            sprayTimer -= Time.deltaTime;

            if (sprayTimer <= 0f)
            {
                isSpraying = false;
                spraySphere.SetActive(false);
            }
        }
    }

    private void PlayRandomSound(AudioSource source, AudioClip[] sounds)
    {
        if (sounds.Length == 0) return;

        AudioClip clip = sounds[Random.Range(0, sounds.Length)];

        source.PlayOneShot(clip);
    }

    private void StartSpraying()
    {
        isSpraying = true;
        sprayTimer = sprayDuration;

        spraySphere.transform.position = sprayPoint.position;
        spraySphere.transform.rotation = sprayPoint.rotation;

        spraySphere.SetActive(true);

        sprayParticles.Play();
        PlayRandomSound(sprayAudio, spraySounds);
    }
}