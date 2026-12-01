using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SeedDetect : MonoBehaviour
{

    public bool Isplant = false;

    public GameObject Pot;

    public ReactingPot ReactingPot;

    public GameObject Seed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnCollisionEnter(Collision other)
    {
        //Debug.Log(other.gameObject);

        if(other.gameObject.GetComponent<Seed>() && ReactingPot.IsFilledByDirt == true && Isplant == false)
        {
            Debug.Log(other.gameObject.GetComponent<Seed>().type);

            Seed = other.gameObject;

            other.transform.parent = gameObject.transform;
            other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
            other.gameObject.GetComponent<Rigidbody>().useGravity = false;
            other.gameObject.GetComponent<XRGrabInteractable>().enabled = false;
            other.gameObject.GetComponent<Transform>().position = gameObject.transform.position + new Vector3(0,0.205f,0);
<<<<<<< Updated upstream
            other.gameObject.GetComponent<Transform>().rotation = new Quaternion(-90,0,0,0);
=======
            other.gameObject.GetComponent<Transform>().rotation = new Quaternion(0,90,0,0);
            //other.gameObject.GetComponent<SphereCollider>().enabled = false;
>>>>>>> Stashed changes
            

            Isplant = true;
        }
        
    }
}
