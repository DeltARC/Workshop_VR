using UnityEngine;
using System.Collections;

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
        StartCoroutine(PlayAndClose());
    }

    private IEnumerator PlayAndClose()
    {
        audioSource.clip = buttonPressedSound;
        audioSource.Play();

        yield return new WaitForSeconds(buttonPressedSound.length);

        ControlUI.SetActive(false);
    }
}
