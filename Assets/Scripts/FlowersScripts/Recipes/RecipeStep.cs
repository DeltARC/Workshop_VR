using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using System;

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

    // DEBUT AJOUT : FERTILIZER FEEDBACK
    [Header("Fertilizer Feedback")]
    [SerializeField] private GameObject FertilizerFeedbackLayer;
    [SerializeField] private float fertilizerFeedbackDuration = 1.5f;

    private Coroutine fertilizerFeedbackCoroutine;
    // FIN AJOUT : FERTILIZER FEEDBACK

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
        // DEBUT AJOUT : DETECTION DE L'ENGRAIS A CHAQUE CONTACT
        if (RecipeSelected.Fertilizer != null &&
            other.GetComponent(RecipeSelected.Fertilizer) != null)
        {
            Debug.Log("ENGRAIS DETECTE : AFFICHAGE FEEDBACK");
            ShowFertilizerFeedback();
        }
        // FIN AJOUT : DETECTION DE L'ENGRAIS

        // VALIDATION NORMALE DE LA RECETTE
        if (i < RecipeSelected.Selected.Length)
        {
            Type expectedType = RecipeSelected.Selected[i];

            Debug.Log("INGREDIENT ATTENDU : " + expectedType);
            Debug.Log("OBJET DETECTE : " + other.name);

            Component detected = other.GetComponent(expectedType);

            if (detected != null)
            {
                Debug.Log("INGREDIENT VALIDE : " + expectedType.Name);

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

    // DEBUT AJOUT : AFFICHAGE DU FERTILIZER FEEDBACK
    private void ShowFertilizerFeedback()
    {
        if (FertilizerFeedbackLayer == null)
            return;

        if (fertilizerFeedbackCoroutine != null)
            StopCoroutine(fertilizerFeedbackCoroutine);

        fertilizerFeedbackCoroutine = StartCoroutine(HideFertilizerFeedback());
    }

    private IEnumerator HideFertilizerFeedback()
    {
        FertilizerFeedbackLayer.SetActive(true);

        yield return new WaitForSeconds(fertilizerFeedbackDuration);

        FertilizerFeedbackLayer.SetActive(false);

        fertilizerFeedbackCoroutine = null;
    }
    // FIN AJOUT : AFFICHAGE DU FERTILIZER FEEDBACK
}