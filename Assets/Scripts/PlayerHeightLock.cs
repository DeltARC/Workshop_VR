
using UnityEngine;

public class PlayerHeightLock : MonoBehaviour
{
    [Header("Height Lock")]
    [SerializeField] private Transform xrOrigin;

    private float lockedY;

    private void Start()
    {
        if (xrOrigin == null)
            xrOrigin = transform;

        lockedY = xrOrigin.position.y;
    }

    private void LateUpdate()
    {
        Vector3 position = xrOrigin.position;
        position.y = lockedY;

        xrOrigin.position = position;
    }
}
