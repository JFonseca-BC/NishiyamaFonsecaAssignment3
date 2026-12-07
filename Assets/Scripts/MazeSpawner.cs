using UnityEngine;

public class MazeSpawner : MonoBehaviour
{
    public GameObject mazePrefab;
    public GameObject enemyPrefab;

    private Vector3 mazePosition = new Vector3(0f, 0f, 14f);
    private Vector3 enemyPosition = new Vector3(1f, 0f, 35f);

    float respawnTimer = 0;
    
    [SerializeField] private AudioController audioController;

    void Awake()
    {
        Instantiate(mazePrefab, mazePosition, Quaternion.identity);
        Instantiate(enemyPrefab, enemyPosition, Quaternion.identity);
    }

    void Update()
    {
        GameObject enemy = GameObject.FindWithTag("Enemy");
        if (enemy == null)
        {
            respawnTimer += Time.deltaTime;
            Debug.Log(respawnTimer);
            if (respawnTimer >= 5f)
            {
                RespawnEnemy();
                respawnTimer = 0;
            }
        }
    }

    void RespawnEnemy()
    {
        Instantiate(enemyPrefab, enemyPosition, Quaternion.identity);
        audioController.PlayEnemyRespawnSFX();
    }
}
