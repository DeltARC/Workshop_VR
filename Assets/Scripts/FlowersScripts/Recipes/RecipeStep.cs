using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;

public class RecipeStep : MonoBehaviour
{
    [SerializeField] public PlantRecipe RecipeSelected;
    [SerializeField] public SeedDetect SeedDetect;
    int i = 0;
    int indexStep = 0;
    bool delayactive = false;
    bool next = false;
    [SerializeField] public ParticleSystem UpgradeParticles;
    [SerializeField] public AudioSource UpgradeSound;

    private void Update()
    {
        if (i == RecipeSelected.SelectedStep[indexStep] && next == false)
        {
            next = true;

            nextstep();
        }

        if (RecipeSelected.Selected[i] == RecipeSelected.Wait && delayactive == false)
        {
            Debug.Log("wait 10s");
            delayactive = true;
            DoDelayAction(10);
        }

        
    }


    private void OnTriggerEnter(Collider other)
    {

        //Debug.Log(other.GetComponent(RecipeSelected.Selected[i].GetClass()));
        //Debug.Log("Step to grow = "+ RecipeSelected.SelectedStep[indexStep]);



        if (i <= RecipeSelected.Selected.Length)
        {

            if (other.GetComponent(RecipeSelected.Selected[i]))
            {
                RecipeSelected.SelectedCheck[i] = true;
                i++;
                Debug.Log(" I = " + i);
            }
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
        RecipeSelected.SelectedCheck[i] = true;
        i++;
        Debug.Log(" I = " + i);
        delayactive = false;
        //Do the action after the delay time has finished.
    }

    void nextstep()
    {
        for (int j = 0; j < SeedDetect.Seed.GetComponent<Seed>().Step.Length; j++)
        {
            SeedDetect.Seed.GetComponent<Seed>().Step[j].SetActive(false);
        }
        SeedDetect.Seed.GetComponent<Seed>().Step[indexStep].gameObject.SetActive(true);

        SeedColliderGrowth colliderGrowth = SeedDetect.Seed.GetComponent<SeedColliderGrowth>();
        colliderGrowth.ApplyStage(indexStep);

        indexStep++;
        Debug.Log(" indexStep = " + indexStep);
        next = false;


        UpgradeParticles.Play();
        UpgradeSound.Play();

        
    }


    // DEBUT AJOUT : RESET DE LA PROGRESSION
    public void ResetProgress()
    {
        StopAllCoroutines();

        i = 0;
        indexStep = 0;
        delayactive = false;
        next = false;

        enabled = false;

        Debug.Log("Progression des étapes réinitialisée !");
    }
    // FIN AJOUT : RESET DE LA PROGRESSION


}