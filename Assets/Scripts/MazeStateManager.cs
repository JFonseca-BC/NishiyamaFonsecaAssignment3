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

    const string fileName = "/mazestate.dat";
    public static MazeStateManager instance;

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
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplySavedTransform();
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
        // TODO: Implement day/night logic
        AudioController.SwitchMusic();
    }

    public void ToggleFog()
    {
        isFoggy = !isFoggy;
        // TODO: Implement fog logic
        // TODO: Implement fog music volume adjustment
    }

    public void ToggleFlashlight()
    {
        flashlightOn = !flashlightOn;
        // TODO: Implement flashlight logic
    }
}
