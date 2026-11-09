using UnityEngine;

public class MazeSpawner : MonoBehaviour
{

public GameObject mazePrefab;
public GameObject enemyPrefab;

private Vector3 mazePosition = new Vector3(0f, 0f, 14f);
private Vector3 enemyPosition = new Vector3(1f, 0f, 35f);

    void Awake()
    {
        Instantiate(mazePrefab, mazePosition, Quaternion.identity);
        Instantiate(enemyPrefab, enemyPosition, Quaternion.identity);
    }
}
