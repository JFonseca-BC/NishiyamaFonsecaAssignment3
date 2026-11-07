using UnityEngine;

public class MazeSpawner : MonoBehaviour
{

public GameObject mazePrefab;

private Vector3 spawnPosition = new Vector3(0f, 0f, 14f);

    void Awake()
    {
        Instantiate(mazePrefab, spawnPosition, Quaternion.identity);
    }
}
