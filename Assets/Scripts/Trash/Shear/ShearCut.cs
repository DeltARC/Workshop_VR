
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
        // Recherche tous les pots présents dans la scène.
        SeedDetect[] pots = FindObjectsByType<SeedDetect>(
            FindObjectsSortMode.None
        );

        SeedDetect nearestPot = null;
        float nearestDistance = detectionRadius;

        foreach (SeedDetect pot in pots)
        {
            // Ignore les pots vides.
            if (!pot.Isplant || pot.Seed == null)
                continue;

            // Mesure la distance entre les cisailles et la plante.
            float distance = Vector3.Distance(
                transform.position,
                pot.Seed.transform.position
            );

            // Conserve le pot contenant la plante la plus proche.
            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearestPot = pot;
            }
        }

        // Si aucune plante n'est à portée, on ne fait rien.
        if (nearestPot == null)
            return;

        // Demande le détachement de toute la plante.
        seedDetacher.DetachSeed(nearestPot);
    }
}
