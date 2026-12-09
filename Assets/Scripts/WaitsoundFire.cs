using UnityEngine;
using UnityEngine.Audio;

public class WaitsoundFire : MonoBehaviour
{
    [SerializeField] AudioSource AudioSource;
    [SerializeField] AudioClip AudioLoop;

    bool isloop = false;

    private void Update()
    {
        if(!AudioSource.isPlaying && !isloop)
        {
            AudioSource.clip = AudioLoop;
            AudioSource.loop = true;
            AudioSource.Play();

            isloop=true;
        }
    }

}
