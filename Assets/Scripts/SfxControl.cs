using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SfxControl : MonoBehaviour
{
    static AudioSource audioSource;
    public static AudioClip audioClip1, audioClip2;
    void Start()
    {
        audioSource= GetComponent<AudioSource>();
        audioClip1= Resources.Load<AudioClip>("Grow");
        audioClip2 = Resources.Load<AudioClip>("Touch");
    }

    public static void SfxFried()
    {
        audioSource.PlayOneShot(audioClip2);
    }
    public static void SFxGetItem()
    {
        audioSource.PlayOneShot(audioClip1);
    }
}
