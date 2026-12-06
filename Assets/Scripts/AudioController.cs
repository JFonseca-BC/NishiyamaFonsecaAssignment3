using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AudioController : MonoBehaviour
{
    public static AudioController aCtrl;
    public GameObject[] musicTracks;
    public AudioSource ballBounceSFX;
    public AudioSource collisionSFX;
    public AudioSource walkingSFX;
    public float fadeDuration = 1.0f; // Duration of the fade in seconds
   
    private AudioSource levelMusic;
    private int currentTrack;
    private Coroutine fadeRoutine;

    private int DayTrack = 0;
    private int NightTrack = 1;

    
    public void Awake()
    {
        currentTrack = DayTrack;
        walkingSFX.loop = true;

        if (aCtrl == null)
        {
            levelMusic = musicTracks[currentTrack].GetComponent<AudioSource>();
            levelMusic.loop = true;
            aCtrl = this;
        }
    }
    public void PlayBallBounceSFX()
    {
        ballBounceSFX.Play();
    }
    public void PlayCollisionSFX()
    {
        collisionSFX.Play();
    }
    public void ToggleWalkingSFX()
    {
        if (walkingSFX.isPlaying)
        {
            walkingSFX.Pause();
        }
        else
        {
            walkingSFX.Play();
        }
    }


    public void SwitchMusic()
    {
        // TODO: Sswitch day and night track depending on current track, fade in and out
    }
    public void ToggleLevelMusic()
    {
        if (levelMusic.isPlaying)
        {
            levelMusic.Pause();
        }
        else
        {
            levelMusic.Play();
        }
    }
}
