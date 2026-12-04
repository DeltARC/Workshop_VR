
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(SeedDetacher))]
public class ShearCut : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectionRadius = 0.2f;

    private XRGrabInteractable grabInteractable;
    private SeedDetacher seedDetacher;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        seedDetacher = GetComponent<SeedDetacher>();
    }

    private void OnEnable()
    {
        grabInteractable.activated.AddListener(OnActivated);
    }

    private void OnDisable()
    {
        grabInteractable.activated.RemoveListener(OnActivated);
    }

    // Appelé lorsque le joueur appuie sur la gâchette de l'index.


    private void OnActivated(ActivateEventArgs args)
    {
        Debug.Log("//=== ACTIVATION CISAILLES ===");

        SeedDetect[] pots = FindObjectsByType<SeedDetect>(FindObjectsSortMode.None);

        SeedDetect nearestPot = null;
        float nearestDistance = detectionRadius;

        foreach (SeedDetect pot in pots)
        {
            Debug.Log("POT : " + pot.name +
                      " | Isplant : " + pot.Isplant +
                      " | Seed : " + (pot.Seed != null ? pot.Seed.name : "NULL"));

            if (!pot.Isplant || pot.Seed == null)
                continue;

            float distance = Vector3.Distance(transform.position, pot.Seed.transform.position);

            Debug.Log("//Distance plante : " + distance);

            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearestPot = pot;
            }
        }

        if (nearestPot != null)
        {
            Debug.Log("//PLANTE COUPEE : " + nearestPot.Seed.name);
            seedDetacher.DetachSeed(nearestPot);
        }
    }
}
