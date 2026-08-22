using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SongOnHover : MonoBehaviour
{
    public GameObject extraDisplayInfo;

    private AudioSource AS;
    private bool playingMusic = false;

    public void Start()
    {
        AS = gameObject.GetComponent<AudioSource>();
    }
    public void HoverEnterExample()
    {
        extraDisplayInfo.transform.localPosition = extraDisplayInfo.transform.localPosition + new Vector3(0, -500, 0);
        Debug.Log("Mouse Over");
        PlayAudioPreview();
    }

    public void HoverExitExample()
    {
        extraDisplayInfo.transform.localPosition = extraDisplayInfo.transform.localPosition + new Vector3(0, 500, 0);
        Debug.Log("Mouse Out");
        playingMusic = false;
        AS.Stop();
    }

    public void PlayAudioPreview()
    {
        AS.time = 15f;
        AS.Play();
        StartCoroutine(PlayAudioLimit());
    }

    IEnumerator PlayAudioLimit()
    {
        yield return new WaitForSeconds(10f);
        if (playingMusic)
        {
            AS.Stop();
        }
    }
}
