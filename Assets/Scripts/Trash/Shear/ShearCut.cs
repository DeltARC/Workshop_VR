
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(SeedDetacher))]
public class ShearCut : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectionRadius = 0.2f;

    public AudioSource ShearAudio;
    public AudioClip[] ShearSounds;

    [Header("Animation")]
    [SerializeField] private Transform LeftSide;
    [SerializeField] private Transform RightSide;
    [SerializeField] private Transform Spring;

    [SerializeField] private float LeftRotation = 15f;
    [SerializeField] private float RightRotation = -15f;
    [SerializeField] private float SpringScaleX = 0.5f;

    [SerializeField] private float animationDuration = 0.1f;

    private Quaternion leftInitialRotation;
    private Quaternion rightInitialRotation;
    private Vector3 springInitialScale;

    private Coroutine animationCoroutine;

    private XRGrabInteractable grabInteractable;
    private SeedDetacher seedDetacher;

    private void PlayRandomSound(AudioSource source, AudioClip[] sounds)
    {
        if (sounds.Length == 0) return;

        AudioClip clip = sounds[Random.Range(0, sounds.Length)];

        source.PlayOneShot(clip);
    }

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        seedDetacher = GetComponent<SeedDetacher>();

        leftInitialRotation = LeftSide.localRotation;
        rightInitialRotation = RightSide.localRotation;
        springInitialScale = Spring.localScale;
    }

    private void OnEnable()
    {
        Debug.Log("SHEAR CUT : SCRIPT ACTIVE");

        grabInteractable.activated.AddListener(OnActivated);
        grabInteractable.selectEntered.AddListener(OnSelectEntered);
        grabInteractable.selectExited.AddListener(OnSelectExited);
    }

    private void OnDisable()
    {
        Debug.Log("SHEAR CUT : SCRIPT DESACTIVE");

        grabInteractable.activated.RemoveListener(OnActivated);
        grabInteractable.selectEntered.RemoveListener(OnSelectEntered);
        grabInteractable.selectExited.RemoveListener(OnSelectExited);
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        Debug.Log("SHEAR CUT : CISAILLES PRISES EN MAIN");
    }

    private void OnSelectExited(SelectExitEventArgs args)
    {
        Debug.Log("SHEAR CUT : CISAILLES RELACHEES");
    }

    private void AnimateShears()
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine = StartCoroutine(ShearAnimation());
    }

    private IEnumerator ShearAnimation()
    {
        Quaternion leftTarget = leftInitialRotation * Quaternion.Euler(0, 0, LeftRotation);
        Quaternion rightTarget = rightInitialRotation * Quaternion.Euler(0, 0, RightRotation);

        Vector3 springTarget = new Vector3(
            SpringScaleX,
            springInitialScale.y,
            springInitialScale.z
        );

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / animationDuration);

            LeftSide.localRotation = Quaternion.Slerp(leftInitialRotation, leftTarget, t);
            RightSide.localRotation = Quaternion.Slerp(rightInitialRotation, rightTarget, t);
            Spring.localScale = Vector3.Lerp(springInitialScale, springTarget, t);

            yield return null;
        }

        elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / animationDuration);

            LeftSide.localRotation = Quaternion.Slerp(leftTarget, leftInitialRotation, t);
            RightSide.localRotation = Quaternion.Slerp(rightTarget, rightInitialRotation, t);
            Spring.localScale = Vector3.Lerp(springTarget, springInitialScale, t);

            yield return null;
        }

        LeftSide.localRotation = leftInitialRotation;
        RightSide.localRotation = rightInitialRotation;
        Spring.localScale = springInitialScale;

        animationCoroutine = null;
    }

    private void OnActivated(ActivateEventArgs args)
    {
        Debug.Log("=== ACTIVATION CISAILLES ===");
        PlayRandomSound(ShearAudio, ShearSounds);
        AnimateShears();

        Collider[] colliders = Physics.OverlapSphere(
            transform.position,
            detectionRadius,
            ~0,
            QueryTriggerInteraction.Collide
        );

        Debug.Log("Colliders détectés : " + colliders.Length);

        HashSet<SeedDetect> checkedPots = new HashSet<SeedDetect>();

        SeedDetect nearestPot = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider col in colliders)
        {
            SeedDetect pot = col.GetComponentInParent<SeedDetect>();

            Debug.Log("Collider : " + col.name +
                      " | Pot trouvé : " + (pot != null ? pot.name : "Aucun"));

            if (pot == null || !checkedPots.Add(pot))
                continue;

            Debug.Log("Pot : " + pot.name +
                      " | Isplant : " + pot.Isplant +
                      " | Seed : " + (pot.Seed != null ? pot.Seed.name : "NULL"));

            if (!pot.Isplant || pot.Seed == null)
                continue;

            float distance = Vector3.Distance(transform.position, pot.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestPot = pot;
            }
        }

        if (nearestPot == null)
        {
            Debug.Log("Aucun pot contenant une plante détecté !");
            return;
        }

        Debug.Log("PLANTE COUPÉE : " + nearestPot.Seed.name);
        seedDetacher.DetachSeed(nearestPot);
    }
}
