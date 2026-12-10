using UnityEngine;

public class WalkSound : MonoBehaviour
{
    // Main camera pour deplacement reel / XR pour déplacement avec le joystick
    [Header("Références")]
    [SerializeField] private AudioSource walkAudio;
    [SerializeField] private AudioClip[] walkSounds;
    [SerializeField] private Transform player;

    [Header("Réglages")]
    [SerializeField] private float stepDistance = 0.7f;
    [SerializeField] private float minSpeed = 0.1f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.9f, 1.1f);

    private Vector3 lastPosition;
    private float distanceAccumulated;
    private int lastClipIndex = -1;

    private void Start()
    {
        lastPosition = player.position;
    }

    private void Update()
    {
        Vector3 current = player.position;

        Vector3 delta = current - lastPosition;
        delta.y = 0f;
        lastPosition = current;

        float speed = delta.magnitude / Time.deltaTime;

        if (speed < minSpeed) return;

        distanceAccumulated += delta.magnitude;

        if (distanceAccumulated >= stepDistance)
        {
            distanceAccumulated = 0f;
            PlayRandomSound();
        }
    }

    private void PlayRandomSound()
    {
        if (walkSounds.Length == 0) return;

        int index;
        do
        {
            index = Random.Range(0, walkSounds.Length);
        } while (walkSounds.Length > 1 && index == lastClipIndex);
        lastClipIndex = index;

        walkAudio.pitch = Random.Range(pitchRange.x, pitchRange.y);
        walkAudio.PlayOneShot(walkSounds[index]);
    }
}