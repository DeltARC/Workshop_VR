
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

        BoxCollider box = seed.GetComponent<BoxCollider>();
        Rigidbody rb = seed.GetComponent<Rigidbody>();
        XRGrabInteractable grab = seed.GetComponent<XRGrabInteractable>();

        if (box == null || rb == null || grab == null)
        {
            Debug.LogError("Un composant nécessaire est absent de la plante !");
            return;
        }


        // DEBUT AJOUT : RESET DE LA RECETTE DU POT
        PlantRecipe plantRecipe = seedDetect.GetComponentInParent<PlantRecipe>();

        if (plantRecipe == null)
            plantRecipe = seedDetect.GetComponentInChildren<PlantRecipe>(true);

        if (plantRecipe != null)
            plantRecipe.ResetRecipe();
        // FIN AJOUT : RESET DE LA RECETTE DU POT


        Collider[] potColliders = seedDetect.GetComponentsInChildren<Collider>();

        seed.transform.SetParent(null);

        rb.isKinematic = false;
        rb.useGravity = true;
        grab.enabled = true;

        box.enabled = true;
        box.isTrigger = false;

        foreach (Collider col in potColliders)
        {
            if (col != box)
                Physics.IgnoreCollision(box, col, true);
        }

        seedDetect.Isplant = false;
        seedDetect.Seed = null;

        FlowerPot flowerPot = seedDetect.GetComponent<FlowerPot>();

        if (flowerPot != null)
            flowerPot.isSeed = false;

        StartCoroutine(RestorePotCollisions(box, potColliders));

        Debug.Log("Plante détachée du pot !");
    }

    private IEnumerator RestorePotCollisions(BoxCollider box, Collider[] potColliders)
    {
        bool stillInsidePot = true;

        while (stillInsidePot && box != null)
        {
            stillInsidePot = false;

            foreach (Collider col in potColliders)
            {
                if (col != null && col != box && box.bounds.Intersects(col.bounds))
                {
                    stillInsidePot = true;
                    break;
                }
            }

            yield return new WaitForFixedUpdate();
        }

        if (box != null)
        {
            foreach (Collider col in potColliders)
            {
                if (col != null && col != box)
                    Physics.IgnoreCollision(box, col, false);
            }
        }
    }
}
