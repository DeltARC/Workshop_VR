using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    [SerializeField] private AudioClip buttonPressedSound;
    private AudioSource audioSource;
    [SerializeField] private GameObject ControlUI;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayButton()
    {
        //play sound
        audioSource.clip = buttonPressedSound;
        audioSource.Play();

        ControlUI.SetActive(false);

    }
}
