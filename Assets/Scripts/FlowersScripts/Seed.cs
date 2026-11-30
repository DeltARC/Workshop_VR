using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Seed : MonoBehaviour
{
    public enum SeedType { Nebuctalys, Azelio, Biollante , Lysea , Lilly , Hearty , Yvis};
    public SeedType type;

    [SerializeField] public GameObject[] Step;
    
}
