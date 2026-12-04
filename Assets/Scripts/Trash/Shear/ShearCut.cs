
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
        Debug.Log("Activation des cisailles !");
        // Recherche les colliders présents autour des cisailles.
        Collider[] colliders = Physics.OverlapSphere(transform.position, detectionRadius);

        foreach (Collider col in colliders)
        {
            // Recherche le script SeedDetect sur le pot ou ses parents.
            SeedDetect seedDetect = col.GetComponentInParent<SeedDetect>();
            if (seedDetect != null)
                Debug.Log("Pot détecté : " + seedDetect.name + " | Graine : " + seedDetect.Seed);

            // Ignore les objets qui ne sont pas des pots ou qui ne contiennent pas de graine.
            if (seedDetect == null || !seedDetect.Isplant || seedDetect.Seed == null)
                continue;

            // Demande au script spécialisé de détacher la graine.
            seedDetacher.DetachSeed(seedDetect);

            return;
        }
    }
}
