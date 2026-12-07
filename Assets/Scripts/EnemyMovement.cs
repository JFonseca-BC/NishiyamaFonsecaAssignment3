using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private Transform canvas;
    [SerializeField] private GameObject catchPromptPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private AudioController audioController;


    Animator animator;
    NavMeshAgent agent;

    [SerializeField] private GameObject caughtPrompt = null;

    bool playerFound = false;
    bool playerGoal = false;
    int enemyHP = 3;

    Vector3 spawnPoint = new Vector3(1f, 0f, 35f);

    void Awake()
    {
        canvas = GameObject.Find("Canvas").transform;
        player = GameObject.Find("Player").transform;
        audioController = GameObject.Find("AudioController").GetComponent<AudioController>();

        animator = GetComponent<Animator>();
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
    }

    void Start()
    {
        if (AudioController.aCtrl != null)
        {
            AudioController.aCtrl.RegisterEnemy(transform, player);
        }
    }

    void OnEnable()
    {
        ResetManager.OnReset += ResetEnemy;
    }

    void OnDisable()
    {
        ResetManager.OnReset -= ResetEnemy;
    }

    void Update()
    {
        if (playerGoal == false && GameObject.FindGameObjectsWithTag("GoalPrompt").Length > 0)
        {
            playerGoal = true;
            agent.velocity = Vector3.zero; 
            agent.ResetPath();
        }

        if (playerFound == false && playerGoal == false) {
            agent.SetDestination(player.position);
        }

        if (agent.velocity.sqrMagnitude < 0.05f)
        {
            animator.SetBool("Walking", false);
        }
        else
        {
            animator.SetBool("Walking", true);
        }
    }

    void OnCollisionEnter(Collision collision) {
        if (collision.collider.tag == "Player" && playerFound == false) {
            agent.velocity = Vector3.zero; 
            agent.ResetPath();

            playerFound = true;

            caughtPrompt = Instantiate(catchPromptPrefab, canvas);
        }

        if (collision.collider.tag == "Ball") {
            enemyHP -= 1;
            if (enemyHP <= 0)
            {
                agent.velocity = Vector3.zero; 
                agent.ResetPath();
                audioController.PlayEnemyDeathSFX();
                Destroy(gameObject);
            }
        }
    }

    void ResetEnemy()
    {
        gameObject.SetActive(true);
        enemyHP = 3;
        agent.velocity = Vector3.zero; 
        agent.ResetPath();
        agent.Warp(spawnPoint);

        if (playerFound == true)
        {   
            Destroy(caughtPrompt);
            caughtPrompt = null;
            playerFound = false;
        }

        playerGoal = false;   
    }
}
