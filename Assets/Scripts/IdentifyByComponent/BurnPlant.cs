
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class BurnPlant : MonoBehaviour
{
    private BoxCollider burnCollider;

    private void Awake()
    {
        burnCollider = GetComponent<BoxCollider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Seed seed = other.GetComponentInParent<Seed>();

        if (seed == null)
            return;

        if (seed.Step == null || seed.Step.Length < 4)
        {
            Debug.LogWarning("La plante ne possède pas de quatrième étape !");
            return;
        }

        // Désactive tous les modèles de la plante
        foreach (GameObject step in seed.Step)
        {
            if (step != null)
                step.SetActive(false);
        }

        // Active la quatrième étape
        seed.Step[3].SetActive(true);

        Debug.Log("PLANTE BRÛLÉE : " + seed.type);
    }
}
