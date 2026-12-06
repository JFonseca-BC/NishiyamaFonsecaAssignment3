using UnityEngine;

public class AudioController : MonoBehaviour
{
    public static AudioController aCtrl;

    [Header("Audio Sources")]
    public GameObject[] musicTracks;
    public AudioSource ballBounceSFX;
    public AudioSource collisionSFX;
    public AudioSource walkingSFX;
    public AudioSource enemyDeathSFX;
    public AudioSource enemyRespawnSFX;
    public float fadeDuration = 1.0f;

    [Header("Proximity Volume Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private float minDistance = 2f;      // Distance for loudest music
    [SerializeField] private float maxDistance = 30f;     // Distance for quietest music
    [SerializeField] private float minMusicVolume = 0.15f;
    [SerializeField] private float maxMusicVolume = 1.0f;
    [SerializeField] private float fogVolumeMultiplier = 0.5f;

    [Header("Footstep Settings")]
    [SerializeField] private float walkPitch = 1.0f;
    [SerializeField] private float sprintPitch = 1.5f;

    private AudioSource levelMusic;
    private Transform enemy;
    private int currentTrack = -1;
    private bool isFoggy = false;
    private bool isMusicMuted = false;

    private const int DayTrack = 0;
    private const int NightTrack = 1;

    public void Awake()
    {
        aCtrl = this;

        // Ensure no music tracks overlap if "Play On Awake" was left checked in the Inspector
        if (musicTracks != null)
        {
            foreach (GameObject trackObj in musicTracks)
            {
                if (trackObj != null && trackObj.TryGetComponent(out AudioSource source))
                {
                    source.Stop();
                    source.loop = true;
                }
            }
        }

        if (walkingSFX != null)
        {
            walkingSFX.loop = true;
            walkingSFX.Stop();
        }

        SetTimeOfDayMusic(true);
    }

    private void OnDestroy()
    {
        if (aCtrl == this)
        {
            aCtrl = null;
        }
    }

    private void Update()
    {
        UpdateMusicVolume();
    }

    public void RegisterEnemy(Transform enemyTransform, Transform playerTransform = null)
    {
        enemy = enemyTransform;

        if (player == null && playerTransform != null)
        {
            player = playerTransform;
        }

        UpdateMusicVolume();
    }

    public void SetFogAudio(bool foggy)
    {
        isFoggy = foggy;
        UpdateMusicVolume();
    }

    private void UpdateMusicVolume()
    {
        if (levelMusic == null) return;

        float baseVolume = minMusicVolume;

        if (player != null && enemy != null)
        {
            float distance = Vector3.Distance(player.position, enemy.position);
            // 1.0 when at or closer than minDistance, 0.0 when at or farther than maxDistance
            float proximity = 1f - Mathf.InverseLerp(minDistance, maxDistance, distance);
            baseVolume = Mathf.Lerp(minMusicVolume, maxMusicVolume, proximity);
        }

        levelMusic.volume = isFoggy ? baseVolume * fogVolumeMultiplier : baseVolume;
    }

    public void PlayBallBounceSFX()
    {
        ballBounceSFX?.Play();
    }

    public void PlayCollisionSFX()
    {
        collisionSFX?.Play();
    }

    public void PlayEnemyDeathSFX()
    {
        enemyDeathSFX?.Play();
    }

    public void PlayEnemyRespawnSFX()
    {
        enemyRespawnSFX?.Play();
    }

    public void UpdateWalkingSFX(bool isMoving, bool isSprinting)
    {
        if (walkingSFX == null) return;

        walkingSFX.pitch = isSprinting ? sprintPitch : walkPitch;

        if (isMoving)
        {
            if (!walkingSFX.isPlaying)
            {
                walkingSFX.Play();
            }
        }
        else
        {
            if (walkingSFX.isPlaying)
            {
                walkingSFX.Stop();
            }
        }
    }

    public void ToggleWalkingSFX()
    {
        if (walkingSFX == null) return;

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
        if (levelMusic != null && levelMusic.isPlaying)
        {
            levelMusic.Stop();
        }
    }

    private void playMusic()
    {
        if (levelMusic != null && !levelMusic.isPlaying)
        {
            levelMusic.Play();
        }
    }

    private void setLevelMusic(int trackIndex)
    {
        if (musicTracks != null && trackIndex >= 0 && trackIndex < musicTracks.Length && musicTracks[trackIndex] != null)
        {
            levelMusic = musicTracks[trackIndex].GetComponent<AudioSource>();
            levelMusic.loop = true;
        }
        else
        {
            Debug.LogWarning("Invalid track index: " + trackIndex);
        }
    }

    public void SetTimeOfDayMusic(bool isDaytime)
    {
        int targetTrack = isDaytime ? DayTrack : NightTrack;

        if (currentTrack == targetTrack && levelMusic != null)
        {
            UpdateMusicVolume();
            if (!isMusicMuted && !levelMusic.isPlaying)
            {
                playMusic();
            }
            return;
        }

        stopMusic();
        currentTrack = targetTrack;
        setLevelMusic(currentTrack);
        UpdateMusicVolume();

        if (!isMusicMuted)
        {
            playMusic();
        }
    }

    public void SwitchMusic()
    {
        SetTimeOfDayMusic(currentTrack != DayTrack);
    }

    public void ToggleLevelMusic()
    {
        if (levelMusic == null) return;

        if (levelMusic.isPlaying)
        {
            isMusicMuted = true;
            levelMusic.Pause();
        }
        else
        {
            isMusicMuted = false;
            levelMusic.Play();
        }
    }
}
