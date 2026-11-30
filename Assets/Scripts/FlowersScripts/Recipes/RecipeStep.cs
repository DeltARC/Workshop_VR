using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;

public class RecipeStep : MonoBehaviour
{
    [SerializeField]public PlantRecipe RecipeSelected;
    [SerializeField]public SeedDetect SeedDetect;
    int i = 0;
    int indexStep = 0;


    private void OnTriggerEnter(Collider other)
    {

        //Debug.Log(other.GetComponent(RecipeSelected.Selected[i].GetClass()));
        Debug.Log("Step to grow = "+ RecipeSelected.SelectedStep[indexStep]);

        

        if (i <= RecipeSelected.Selected.Length) {

            if (other.GetComponent(RecipeSelected.Selected[i].GetClass()))
            {
                RecipeSelected.SelectedCheck[i] = true;
                i++;
                Debug.Log(" I = "+i);
            }

            
        }

        if (i == RecipeSelected.SelectedStep[indexStep])
        {
            SeedDetect.Seed.GetComponent<Seed>().Step[indexStep].gameObject.SetActive(true);
            indexStep++;
            Debug.Log(" indexStep = " + i);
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

        //Do the action after the delay time has finished.
    }
}
