using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;

public class RotationClock : MonoBehaviour
{
    public float duration = 2f;

    public Vector3 axis = Vector3.back;

    void Update()
    {
        if (duration <= 0f) return;

        float degreesPerSecond = 360f / duration;
        transform.Rotate(axis * degreesPerSecond * Time.deltaTime, Space.Self);
    }
}
