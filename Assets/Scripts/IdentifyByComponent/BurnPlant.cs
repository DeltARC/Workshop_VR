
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

        // Vérifie que la plante est minimum au stade 1
        if (!seed.Step[0].activeSelf &&
            !seed.Step[1].activeSelf &&
            !seed.Step[2].activeSelf &&
            !seed.Step[3].activeSelf)
            return;

        // Désactive le mesh de la graine
        foreach (Transform child in seed.transform)
        {
            if (child.gameObject != seed.Step[0] &&
                child.gameObject != seed.Step[1] &&
                child.gameObject != seed.Step[2] &&
                child.gameObject != seed.Step[3])
            {
                child.gameObject.SetActive(false);
            }
        }

        // Désactive toutes les étapes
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
