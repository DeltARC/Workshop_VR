using UnityEngine;

public class Stove : MonoBehaviour
{
    [SerializeField] private GameObject fireVFX;
private void OnTriggerEnter(Collider other)
    {
        Fire fire = other.GetComponentInParent<Fire>();

        if (fire)
        {
            fireVFX.SetActive(true);
        }

        WaterBall waterBall = other.GetComponentInParent<WaterBall>();

        if (waterBall)
        {
            fireVFX.SetActive(false);
        }
    }
}