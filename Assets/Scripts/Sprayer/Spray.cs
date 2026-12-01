using UnityEngine;
using UnityEngine.XR;

public class Spray : MonoBehaviour
{
    [SerializeField] private GameObject sprayTrigger;

    private bool gripWasPressed;

    private void Update()
    {
        var leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        var rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        var gripPressed =
            leftController.TryGetFeatureValue(CommonUsages.gripButton, out var leftGripPressed) && leftGripPressed ||
            rightController.TryGetFeatureValue(CommonUsages.gripButton, out var rightGripPressed) && rightGripPressed;

        if (gripPressed && !gripWasPressed)
        {
            OnTriggerPress();
        }

        gripWasPressed = gripPressed;
    }

    private void OnTriggerPress()
    {
        RotateSprayTrigger();
        Debug.Log("Spray trigger pressed");
    }
    
    // rotate the spray trigger from -90 degrees to -60 degrees on the X axis when the player presses the trigger, and back to -90 degrees when the player releases the trigger
    private void RotateSprayTrigger()
    {
        if (sprayTrigger.transform.localEulerAngles.x == 270)
        {
            sprayTrigger.transform.localEulerAngles = new Vector3(300, 0, 0);
        }
        else
        {
            sprayTrigger.transform.localEulerAngles = new Vector3(270, 0, 0);
        }
    }


}