using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TelePresent.AudioSyncPro;


public class ASP_PlayOnAwake : MonoBehaviour
{
    public AudioSourcePlus ASP;
    private void Awake()
    {
        StartCoroutine(StartSongOnDelay());
    }

    IEnumerator StartSongOnDelay()
    {
        yield return new WaitForSeconds(.5f);
        ASP.PlayAudio();
    }
}
