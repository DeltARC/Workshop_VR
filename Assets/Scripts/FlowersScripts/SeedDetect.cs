using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SeedDetect : MonoBehaviour
{

    public bool Isplant = false;

    public ReactingPot ReactingPot;

    public GameObject Pot;

    [SerializeField] private AudioSource seedBuriedAudio;

    public GameObject Seed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnCollisionEnter(Collision other)
    {
        //Debug.Log(other.gameObject);

        if(other.gameObject.GetComponent<Seed>() && ReactingPot.IsFilledByDirt == true && Isplant == false)
        {
            //Début de la partie rajoutée par Stan pour corriger le bug
            XRGrabInteractable grab = other.gameObject.GetComponent<XRGrabInteractable>();

            if (grab != null && grab.isSelected)
            {
                grab.interactionManager.SelectExit(grab.firstInteractorSelecting, grab);
            }
            //Fin de la partie rajoutée

            Debug.Log(other.gameObject.GetComponent<Seed>().type);

            Seed = other.gameObject;

            other.transform.parent = gameObject.transform;
            other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
            other.gameObject.GetComponent<Rigidbody>().useGravity = false;
            other.gameObject.GetComponent<XRGrabInteractable>().enabled = false;
            other.gameObject.GetComponent<Transform>().position = gameObject.transform.position + new Vector3(0,0.205f,0);
            other.gameObject.GetComponent<Transform>().rotation = new Quaternion(0,90,0,0);
            other.gameObject.GetComponent<BoxCollider>().isTrigger = true;

            seedBuriedAudio.Play();

            Isplant = true;
        }
        
    }
}
