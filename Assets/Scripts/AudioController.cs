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

    private int DayTrack = 0;
    private int NightTrack = 1;

    
    public void Awake()
    {
        currentTrack = DayTrack;
        walkingSFX.loop = true;

        if (aCtrl == null)
        {
            setLevelMusic(currentTrack);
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


    private void stopMusic()
    {
        if (levelMusic.isPlaying)
        {
            levelMusic.Stop();
        }
    }
    private void playMusic()
    {
        if (!levelMusic.isPlaying)
        {
            levelMusic.Play();
        }
    }
    private void setLevelMusic(int trackIndex)
    {
        if (trackIndex >= 0 && trackIndex < musicTracks.Length)
        {
            levelMusic = musicTracks[trackIndex].GetComponent<AudioSource>();
            levelMusic.loop = true;
        }
        else
        {
            Debug.LogWarning("Invalid track index: " + trackIndex);
        }
    }
    public void SwitchMusic()
    {
        // TODO: Add fade in out
        stopMusic();
        if (currentTrack == DayTrack)
        {
            currentTrack = NightTrack;
        }
        else
        {
            currentTrack = DayTrack;
        }
        setLevelMusic(currentTrack);
        playMusic();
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
