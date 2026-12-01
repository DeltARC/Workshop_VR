
using UnityEngine;

public class ShearCollisionIgnore : MonoBehaviour
{
    private void Start()
    {
        // Récupère tous les colliders des cisailles, y compris ceux de leurs objets enfants.
        Collider[] scissorsColliders = GetComponentsInChildren<Collider>();

        // Recherche tous les pots présents dans la scène.
        SeedDetect[] pots = FindObjectsByType<SeedDetect>(
            FindObjectsSortMode.None
        );

        foreach (SeedDetect pot in pots)
        {
            // Récupère les colliders du pot et de ses enfants.
            Collider[] potColliders = pot.GetComponentsInChildren<Collider>();

            foreach (Collider potCollider in potColliders)
            {
                // Ne modifie pas les collisions de la graine lorsqu'elle est encore attachée au pot.
                if (potCollider.GetComponentInParent<Seed>() != null)
                    continue;

                foreach (Collider scissorsCollider in scissorsColliders)
                {
                    // Ignore uniquement les collisions entre les cisailles et ce collider du pot.
                    Physics.IgnoreCollision(scissorsCollider, potCollider, true);
                }
            }
        }
    }
}
