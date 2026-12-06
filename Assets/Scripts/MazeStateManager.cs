using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using System;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

public class MazeStateManager : MonoBehaviour
{
    public int currentScore = 0;
    public Transform playerCharacter;

    [Header("Controllers")]
    public GameObject fpCam;
    public AudioController AudioController;

    [Header("Fullscreen Shader & Skyboxes")]
    public Material fullScreenEffectsMaterial;
    public Material daySkybox;
    public Material nightSkybox;
    [SerializeField] private string minigameSceneName = "PongGame";

    const string fileName = "/mazestate.dat";
    public static MazeStateManager instance;
    public static event Action<int> OnScoreChanged;

    private static readonly int IsNightID = Shader.PropertyToID("_IsNight");
    private static readonly int FogOnID = Shader.PropertyToID("_FogOn");
    private static readonly int FlashlightOnID = Shader.PropertyToID("_FlashlightOn");

    private MazeData loadedData;

    public bool isDaytime = true;
    public bool isFoggy = false;
    public bool flashlightOn = true;

    public void Awake()
    {
        if (instance == null)
        {
            DontDestroyOnLoad(gameObject);
            instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
            LoadState();
        }
        else if (instance != this)
        {
            // Hand the newly loaded scene's references to the persistent manager
            instance.playerCharacter = playerCharacter;
            instance.fpCam = fpCam;
            instance.AudioController = AudioController;
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            ResetShaderEffects();
        }
    }

   private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
{
    if (scene.name == minigameSceneName)
    {
        ResetShaderEffects();
        return;
    }

    ApplySavedTransform();
    ApplyAllEnvironmentVisuals();
    OnScoreChanged?.Invoke(currentScore);
}

    [Serializable]
    class MazeData
    {
        public int savedScore;
        public bool hasSavedTransform;
        public float posX, posY, posZ;

        public bool hasSavedPanTilt;
        public float panValue;
        public float tiltValue;

        public bool hasSavedEnvironment;
        public bool isDaytime;
        public bool isFoggy;
        public bool flashlightOn;
    }

    public void LoadState()
    {
        string path = Application.persistentDataPath + fileName;
        if (!File.Exists(path)) return;

        try
        {
            BinaryFormatter bf = new BinaryFormatter();
            using (FileStream fs = File.Open(path, FileMode.Open, FileAccess.Read))
            {
                loadedData = (MazeData)bf.Deserialize(fs);
                currentScore = loadedData.savedScore;

                if (loadedData.hasSavedEnvironment)
                {
                    isDaytime = loadedData.isDaytime;
                    isFoggy = loadedData.isFoggy;
                    flashlightOn = loadedData.flashlightOn;
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not load maze state. " + e.Message);
        }
    }

    public void ApplySavedTransform()
    {
        if (loadedData == null || !loadedData.hasSavedTransform || playerCharacter == null)
            return;

        playerCharacter.position = new Vector3(loadedData.posX, loadedData.posY, loadedData.posZ);

        if (loadedData.hasSavedPanTilt)
        {
            // Match body yaw immediately so CharacterAiming does not visibly slerp from 0 on load
            playerCharacter.rotation = Quaternion.Euler(0f, loadedData.panValue, 0f);

            if (fpCam != null && fpCam.TryGetComponent(out CinemachinePanTilt panTilt))
            {
                panTilt.PanAxis.Value = loadedData.panValue;
                panTilt.TiltAxis.Value = loadedData.tiltValue;
            }
        }

        Physics.SyncTransforms();
    }

    public void SaveState()
    {
        MazeData data = loadedData ?? new MazeData();
        data.savedScore = currentScore;

        if (playerCharacter != null)
        {
            data.hasSavedTransform = true;
            Vector3 pos = playerCharacter.position;
            data.posX = pos.x;
            data.posY = pos.y;
            data.posZ = pos.z;
        }

        if (fpCam != null && fpCam.TryGetComponent(out CinemachinePanTilt panTilt))
        {
            data.hasSavedPanTilt = true;
            data.panValue = panTilt.PanAxis.Value;
            data.tiltValue = panTilt.TiltAxis.Value;
        }

        data.hasSavedEnvironment = true;
        data.isDaytime = isDaytime;
        data.isFoggy = isFoggy;
        data.flashlightOn = flashlightOn;

        loadedData = data;

        BinaryFormatter bf = new BinaryFormatter();
        using (FileStream fs = File.Open(Application.persistentDataPath + fileName, FileMode.Create))
        {
            bf.Serialize(fs, data);
        }
    }

    private void OnApplicationQuit()
    {
        if (instance == this)
        {
            SaveState();
            ResetShaderEffects();
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && instance == this)
        {
            SaveState();
        }
    }

    public int GetCurrentScore()
    {
        return currentScore;
    }

    public void SetCurrentScore(int num)
    {
        currentScore = num;
        SaveState();
        OnScoreChanged?.Invoke(currentScore);
    }

    public void ScoreIncrement()
    {
        SetCurrentScore(currentScore + 1);
    }

    public void ResetScore()
    {
        SetCurrentScore(0);
    }

    public void SwitchDayNight()
    {
        isDaytime = !isDaytime;
        ApplyDayNightVisuals();

        if (AudioController != null)
        {
            AudioController.SetTimeOfDayMusic(isDaytime);
        }

        SaveState();
    }

    public void ToggleFog()
    {
        isFoggy = !isFoggy;
        ApplyFogVisuals();

        if (AudioController != null)
        {
            AudioController.SetFogAudio(isFoggy);
        }

        SaveState();
    }

    private void ApplyAllEnvironmentVisuals()
    {
        ApplyDayNightVisuals();
        ApplyFogVisuals();
        ApplyFlashlightVisuals();

        if (AudioController != null)
        {
            AudioController.SetTimeOfDayMusic(isDaytime);
            AudioController.SetFogAudio(isFoggy);
        }
    }

    public void ToggleFlashlight()
    {
        flashlightOn = !flashlightOn;
        ApplyFlashlightVisuals();
        SaveState();
    }

    private void ApplyDayNightVisuals()
    {
        if (fullScreenEffectsMaterial != null)
        {
            fullScreenEffectsMaterial.SetFloat(IsNightID, isDaytime ? 0f : 1f);
        }

        Material targetSkybox = isDaytime ? daySkybox : nightSkybox;
        if (targetSkybox != null)
        {
            RenderSettings.skybox = targetSkybox;
            DynamicGI.UpdateEnvironment();
        }
    }

    private void ApplyFogVisuals()
    {
        if (fullScreenEffectsMaterial != null)
        {
            fullScreenEffectsMaterial.SetFloat(FogOnID, isFoggy ? 1f : 0f);
        }
    }

    private void ApplyFlashlightVisuals()
    {
        if (fullScreenEffectsMaterial != null)
        {
            fullScreenEffectsMaterial.SetFloat(FlashlightOnID, flashlightOn ? 1f : 0f);
        }
    }

    private void ResetShaderEffects()
    {
        if (fullScreenEffectsMaterial == null) return;

        fullScreenEffectsMaterial.SetFloat(IsNightID, 0f);
        fullScreenEffectsMaterial.SetFloat(FogOnID, 0f);
        fullScreenEffectsMaterial.SetFloat(FlashlightOnID, 0f);
    }

    [ContextMenu("Log Save File Path")]
    public void LogSaveFilePath()
    {
        Debug.Log("Save file path: " + Application.persistentDataPath + fileName);
    }

    [ContextMenu("Delete Save File")]
    public void DeleteSaveFile()
    {
        string path = Application.persistentDataPath + fileName;
        if (File.Exists(path))
        {
            File.Delete(path);
            loadedData = null;
            Debug.Log("Deleted save file: " + path);
        }
        else
        {
            Debug.Log("No save file found at: " + path);
        }
    }
}
