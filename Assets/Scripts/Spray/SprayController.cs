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

        // Determine which hand holds the spray
        string handName = args.interactorObject.transform
            .root.name.ToLower();

        if (handName.Contains("left"))
        {
            currentInput = leftTrigger.action;
        }
        else
        {
            currentInput = rightTrigger.action;
        }

        currentInput.Enable();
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
        if (currentInput != null)
        {
            currentInput.Disable();
            currentInput = null;
        }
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

    private void StartSpraying()
    {
        isSpraying = true;
        sprayTimer = sprayDuration;

        spraySphere.transform.position = sprayPoint.position;
        spraySphere.transform.rotation = sprayPoint.rotation;

        spraySphere.SetActive(true);

        sprayParticles.Play();
        sprayAudio.Play();
    }
}