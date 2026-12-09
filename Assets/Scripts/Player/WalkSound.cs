using UnityEngine;

public class WalkSound : MonoBehaviour
{
    // prendre la position du joueur, la soustraire a sa position actuel si elle change bruit de pas.

    [SerializeField] private AudioSource walkAudio;
    public AudioClip[] walkSound;
    [SerializeField] private GameObject player;
    private float playerX;
    private float playerY;

    private void Start()
    {
        transform.localPosition = new Vector3(0, 0, 0);
    }

    private void PlayRandomSound(AudioSource source, AudioClip[] sounds)
    {
        if (sounds.Length == 0) return;

        //AudioClip clip = sounds[Random.Range(0, sounds.Length)];

        //source.PlayOneShot(clip);
    }

    private void FixedUpdate()
    {
        // il faut trouver la position de player, Dire que si il bouge a la seconde joue 
        playerX = player.transform.position.x;
        playerY = player.transform.position.y;

        if (player)
        {
            //walkAudio.enabled = true;
            //PlayRandomSound(walkAudio, walkSound);
        }
        else
        {
            //walkAudio.enabled = false;
        }
    }
}
