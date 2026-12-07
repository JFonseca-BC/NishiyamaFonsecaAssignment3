using UnityEngine;

public class BallCollision : MonoBehaviour
{
    [SerializeField] AudioController audioController;
    [SerializeField] MazeStateManager mazeStateManager;

    [SerializeField] float despawnTimer = 0;

    void Awake()
    {
        audioController = GameObject.Find("AudioController").GetComponent<AudioController>();
        mazeStateManager = GameObject.Find("GameController").GetComponent<MazeStateManager>();
    }

    void Update()
    {
        despawnTimer += Time.deltaTime;
        if(despawnTimer >= 10f)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        audioController.PlayBallBounceSFX();
        if (collision.collider.tag == "Enemy")
        {
            mazeStateManager.ScoreIncrement();
            Destroy(gameObject);
        }
    }
}
