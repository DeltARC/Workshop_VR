using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
public class ReactingPot : MonoBehaviour
{
    public bool IsFilledByDirt = false;
    public bool IsWet = false;
    private bool HasASeed = false;

    [SerializeField] private GameObject DirtLayer;
    [SerializeField] private Material Wet;
    [SerializeField] private Material Dirt;
    
    public void OnTriggerEnter(Collider other)
    {
        DirtBall dirtBall = other.GetComponent<DirtBall>();
        if (dirtBall)
        {
            Debug.Log("Pot rempli de terre !");

            DirtFillVisual dirtVisual = DirtLayer.GetComponent<DirtFillVisual>();
            if (dirtVisual != null)
                dirtVisual.SetFill01(1f);
            else
                DirtLayer.SetActive(true);

            IsFilledByDirt = true;
            Destroy(dirtBall.gameObject);
        }

        if(other.GetComponent<Waterball>() && IsFilledByDirt && !IsWet)
        {
            Debug.Log("Wet");

            DirtLayer.GetComponent<MeshRenderer>().material = Wet;

            DoDelayAction(3);

            IsWet = true;
        }
    }

    void DoDelayAction(float delayTime)
    {
        StartCoroutine(DelayAction(delayTime));
    }

    IEnumerator DelayAction(float delayTime)
    {
        //Wait for the specified delay time before continuing.
        yield return new WaitForSeconds(delayTime);
        DirtLayer.GetComponent<MeshRenderer>().material = Dirt;
        IsWet = false;
        //Do the action after the delay time has finished.
    }
}