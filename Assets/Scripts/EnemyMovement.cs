using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private Transform canvas;
    [SerializeField] private GameObject catchPromptPrefab;
    [SerializeField] private Transform player;

    Animator animator;
    NavMeshAgent agent;

    [SerializeField] private GameObject caughtPrompt = null;

    bool playerFound = false;
    bool playerGoal = false;

    Vector3 spawnPoint = new Vector3(1f, 0f, 35f);

    void Awake()
    {
        canvas = GameObject.Find("Canvas").transform;
        player = GameObject.Find("Player").transform;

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
            Debug.Log("LOOKING FOR PLAYER");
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
    }

    void ResetEnemy()
    {
        agent.velocity = Vector3.zero; 
        agent.ResetPath();
        
        transform.position = spawnPoint;

        if (playerFound == true)
        {   
            Destroy(caughtPrompt);
            caughtPrompt = null;
            playerFound = false;
        }

        playerGoal = false;   
    }
}
