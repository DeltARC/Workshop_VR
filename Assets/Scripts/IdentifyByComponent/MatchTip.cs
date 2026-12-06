using System.Collections;
using UnityEngine;

public class MatchTip : MonoBehaviour
{

[SerializeField] private GameObject FireVFX;
[SerializeField] private GameObject AliveTip;
[SerializeField] private GameObject DeadTip;
[SerializeField] private AudioClip[] IgniteSounds;
[SerializeField] private AudioSource audioSource;
private bool isUsed = false;
private Coroutine stopVfxCoroutine;

private void OnTriggerEnter(Collider other)
    {
        MatchBox matchBox = other.GetComponentInParent<MatchBox>();

        if (matchBox && !isUsed)
        {
            isUsed = true;
            FireVFX.SetActive(true);
            audioSource.PlayOneShot(IgniteSounds[Random.Range(0, IgniteSounds.Length)]);
            if (stopVfxCoroutine != null)
                StopCoroutine(stopVfxCoroutine);

            stopVfxCoroutine = StartCoroutine(StopVFXAfterDelay());
        }

    }

private IEnumerator StopVFXAfterDelay()
    {
        yield return new WaitForSeconds(5f);
        FireVFX.SetActive(false);
        stopVfxCoroutine = null;
        AliveTip.SetActive(false);
        DeadTip.SetActive(true);
    }
}