using UnityEditor;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlantRecipe : MonoBehaviour
{
    private bool IsSeed = false;
    [SerializeField] public RecipeStep RecipeStep;


    // Condition
    public MonoScript Water;
    public MonoScript Sun;
    public MonoScript Shadow;
    public MonoScript Fertilizer;
    public MonoScript Wait;


    //Check
    public bool[] NebuctalysCheck = new bool[3];
    public bool[] AzelioCheck = new bool[5];
    public bool[] BiollanteCheck = new bool[6];
    public bool[] LyseaCheck = new bool[6];
    public bool[] FlatoliaCheck = new bool[4];
    public bool[] HeartyCheck = new bool[8];
    public bool[] YvisCheck = new bool[4];

    public bool[] SelectedCheck;

    //Recette
    private MonoScript[] Nebuctalys = new MonoScript[3];
    private MonoScript[] Azelio = new MonoScript[5];    
    private MonoScript[] Biollante = new MonoScript[6];
    private MonoScript[] Lysea = new MonoScript[6];
    private MonoScript[] Flatolia = new MonoScript[4];
    private MonoScript[] Hearty = new MonoScript[8];
    private MonoScript[] Yvis = new MonoScript[4];

    private int[] NebuctalysStep = new int[4];
    private int[] AzelioStep = new int[4];
    private int[] BiollanteStep = new int[4];
    private int[] LyseaStep = new int[4];
    private int[] FlatoliaStep = new int[4];
    private int[] HeartyStep = new int[4];
    private int[] YvisStep = new int[4];

    public int[] SelectedStep;


    public MonoScript[] Selected;

    private void Start()
    {
        NebSetup();
        AzeSetup();
        BioSetup();
        LysSetup();
        FlaSetup();
        HeaSetup();
        YviSetup();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Seed>() && IsSeed == false)
        {
            if(other.GetComponent<Seed>().type == Seed.SeedType.Nebuctalys)
            {
                Selected = Nebuctalys;
                SelectedCheck = NebuctalysCheck;
                SelectedStep = NebuctalysStep;
                IsSeed = true;
                Debug.Log("IsSeed = " + IsSeed +" "+ Selected.ToString());
                RecipeStep.enabled = true;
            }
            else if(other.GetComponent<Seed>().type == Seed.SeedType.Azelio)
            {
                Selected = Azelio;
                SelectedCheck = AzelioCheck;
                SelectedStep = AzelioStep;
                IsSeed = true;
                Debug.Log("IsSeed = " + IsSeed + " " + Selected.ToString());
                RecipeStep.enabled = true;
            }
            else if(other.GetComponent<Seed>().type == Seed.SeedType.Biollante)
            {
                Selected = Biollante;
                SelectedCheck = BiollanteCheck;
                SelectedStep = BiollanteStep;
                IsSeed = true;
                Debug.Log("IsSeed = " + IsSeed + " " + Selected.ToString());
                RecipeStep.enabled = true;
            }
            else if (other.GetComponent<Seed>().type == Seed.SeedType.Lysea)
            {
                Selected = Lysea;
                SelectedCheck = LyseaCheck;
                SelectedStep = LyseaStep;
                IsSeed = true;
                Debug.Log("IsSeed = " + IsSeed + " " + Selected.ToString());
                RecipeStep.enabled = true;
            }
            else if (other.GetComponent<Seed>().type == Seed.SeedType.Flatolia)
            {
                Selected = Flatolia;
                SelectedCheck = FlatoliaCheck;
                SelectedStep = FlatoliaStep;
                IsSeed = true;
                Debug.Log("IsSeed = " + IsSeed + " " + Selected.ToString());
                RecipeStep.enabled = true;
            }
            else if (other.GetComponent<Seed>().type == Seed.SeedType.Hearty)
            {
                Selected = Hearty;
                SelectedCheck = HeartyCheck;
                SelectedStep = HeartyStep;
                IsSeed = true;
                Debug.Log("IsSeed = " + IsSeed + " " + Selected.ToString());
                RecipeStep.enabled = true;
            }
            else if (other.GetComponent<Seed>().type == Seed.SeedType.Yvis)
            {
                Selected = Yvis;
                SelectedCheck = YvisCheck;
                SelectedStep = YvisStep;
                IsSeed = true;
                Debug.Log("IsSeed = " + IsSeed + " " + Selected.ToString());
                RecipeStep.enabled = true;
            }
        }
    }

    void NebSetup()
    {
        Nebuctalys[0] = Shadow;
        Nebuctalys[1] = Fertilizer;
        Nebuctalys[2] = Water;
        NebuctalysStep[0] = 1;
        NebuctalysStep[1] = 2;
        NebuctalysStep[2] = 3;
        NebuctalysStep[3] = 10;

    }
    void AzeSetup()
    {
        Azelio[0] = Sun;
        Azelio[1] = Water;
        Azelio[2] = Fertilizer;
        Azelio[3] = Water;
        Azelio[4] = Water;
        AzelioStep[0] = 2;
        AzelioStep[1] = 4;
        AzelioStep[2] = 5;
        AzelioStep[3] = 10;
    }

    void BioSetup()
    {
        Biollante[0] = Sun;
        Biollante[1] = Wait;
        Biollante[2] = Fertilizer;
        Biollante[3] = Fertilizer;
        Biollante[4] = Wait;
        Biollante[5] = Fertilizer;
        BiollanteStep[0] = 2;
        BiollanteStep[1] = 5;
        BiollanteStep[2] = 6;
        BiollanteStep[3] = 10;
    }

    void LysSetup()
    {
        Lysea[0] = Sun;
        Lysea[1] = Wait;
        Lysea[2] = Water;
        Lysea[3] = Shadow;
        Lysea[4] = Fertilizer;
        Lysea[5] = Sun;
        LyseaStep[0] = 2;
        LyseaStep[1] = 4;
        LyseaStep[2] = 6;
        LyseaStep[3] = 10;
    }

    void FlaSetup()
    {
        Flatolia[0] = Sun;
        Flatolia[1] = Water;
        Flatolia[2] = Wait;
        Flatolia[3] = Fertilizer;
        FlatoliaStep[0] = 1;
        FlatoliaStep[1] = 3;
        FlatoliaStep[2] = 4;
        FlatoliaStep[3] = 10;
    }

    void HeaSetup()
    {
        Hearty[0] = Sun;
        Hearty[1] = Water;
        Hearty[2] = Wait;
        Hearty[3] = Fertilizer;
        Hearty[4] = Shadow;
        Hearty[5] = Water;
        Hearty[6] = Wait;
        Hearty[7] = Fertilizer;
        HeartyStep[0] = 3;
        HeartyStep[1] = 5;
        HeartyStep[2] = 8;
        HeartyStep[3] = 10;
    }

    void YviSetup()
    {
        Yvis[0] = Shadow;
        Yvis[1] = Wait;
        Yvis[2] = Water;
        Yvis[3] = Fertilizer;
        YvisStep[0] = 2;
        YvisStep[1] = 3;
        YvisStep[2] = 4;
        YvisStep[3] = 10;

    }

}


