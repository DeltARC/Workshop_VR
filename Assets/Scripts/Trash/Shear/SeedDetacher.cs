
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Collections;

public class SeedDetacher : MonoBehaviour
{
    // Détache la graine et lui rend son fonctionnement normal.
    public void DetachSeed(SeedDetect seedDetect)
    {
        GameObject seed = seedDetect.Seed;
        Debug.Log("//=== PLANTE A DETACHER ===");
        Debug.Log("//Nom : " + seed.name);
        Debug.Log("//Parent : " + seed.transform.parent.name);
        Debug.Log("//Enfants : " + seed.transform.childCount);

        foreach (Transform child in seed.transform)
        {
            Debug.Log(
                "//Enfant : " + child.name +
                "// | Actif : " + child.gameObject.activeSelf
            );
        }

        // Récupère les composants de la graine.
        SphereCollider sphere = seed.GetComponent<SphereCollider>();
        Rigidbody rb = seed.GetComponent<Rigidbody>();
        XRGrabInteractable grab = seed.GetComponent<XRGrabInteractable>();

        // Vérifie que les composants nécessaires sont présents.
        if (sphere == null || rb == null || grab == null)
        {
            Debug.LogError("//Un composant nécessaire est absent de la graine !");
            return;
        }

        // Récupère les colliders du pot avant de détacher la graine.
        Collider[] potColliders = seedDetect.GetComponentsInChildren<Collider>();

        // Sépare la graine de son pot.
        seed.transform.SetParent(null);

        // Réactive la physique de la graine.
        rb.isKinematic = false;
        rb.useGravity = true;

        // Rend la graine à nouveau saisissable.
        grab.enabled = true;

        // Réactive les collisions physiques de la graine.
        sphere.enabled = true;
        sphere.isTrigger = false;

        // Ignore temporairement les collisions entre la graine et les colliders de son ancien pot.
        foreach (Collider col in potColliders)
        {
            if (col != sphere)
                Physics.IgnoreCollision(sphere, col, true);
        }

        // Réinitialise les informations concernant la présence de la graine.
        seedDetect.Isplant = false;
        seedDetect.Seed = null;

        FlowerPot flowerPot = seedDetect.GetComponent<FlowerPot>();

        if (flowerPot != null)
        flowerPot.isSeed = false;

        // Attend que la graine soit sortie du pot avant de rétablir les collisions.
        StartCoroutine(RestorePotCollisions(sphere, potColliders));

        Debug.Log("//Graine détachée du pot !");
    }

    // Réactive les collisions lorsque la graine a quitté le pot.
    private IEnumerator RestorePotCollisions(
        SphereCollider sphere,
        Collider[] potColliders)
    {
        bool stillInsidePot = true;

        while (stillInsidePot && sphere != null)
        {
            stillInsidePot = false;

            foreach (Collider col in potColliders)
            {
                if (col != null && col != sphere && sphere.bounds.Intersects(col.bounds))
                {
                    stillInsidePot = true;
                    break;
                }
            }

            yield return new WaitForFixedUpdate();
        }

        // La graine peut maintenant collisionner normalement avec son ancien pot.
        if (sphere != null)
        {
            foreach (Collider col in potColliders)
            {
                if (col != null && col != sphere)
                    Physics.IgnoreCollision(sphere, col, false);
            }
        }
    }
}
