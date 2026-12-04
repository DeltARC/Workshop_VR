
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Collections;

public class SeedDetacher : MonoBehaviour
{
    public void DetachSeed(SeedDetect seedDetect)
    {
        GameObject seed = seedDetect.Seed;

        if (seed == null)
        {
            Debug.LogWarning("Aucune plante à détacher !");
            return;
        }

        SphereCollider sphere = seed.GetComponent<SphereCollider>();
        Rigidbody rb = seed.GetComponent<Rigidbody>();
        XRGrabInteractable grab = seed.GetComponent<XRGrabInteractable>();

        if (sphere == null || rb == null || grab == null)
        {
            Debug.LogError("Un composant nécessaire est absent de la plante !");
            return;
        }

        Collider[] potColliders = seedDetect.GetComponentsInChildren<Collider>();

        seed.transform.SetParent(null);

        rb.isKinematic = false;
        rb.useGravity = true;
        grab.enabled = true;

        sphere.enabled = true;
        sphere.isTrigger = false;

        foreach (Collider col in potColliders)
        {
            if (col != sphere)
                Physics.IgnoreCollision(sphere, col, true);
        }

        seedDetect.Isplant = false;
        seedDetect.Seed = null;

        FlowerPot flowerPot = seedDetect.GetComponent<FlowerPot>();

        if (flowerPot != null)
            flowerPot.isSeed = false;

        StartCoroutine(RestorePotCollisions(sphere, potColliders));

        Debug.Log("Plante détachée du pot !");
    }

    private IEnumerator RestorePotCollisions(SphereCollider sphere, Collider[] potColliders)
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
