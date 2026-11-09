using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    [SerializeField] private Transform canvas;
    [SerializeField] private GameObject goalPromptPrefab;

    [SerializeField] private GameObject goalPrompt = null;

    private bool goalPromptShown = false;

    void Awake()
    {
        canvas = GameObject.Find("Canvas").transform;
    }

    void OnEnable()
    {
        ResetManager.OnReset += ResetGoal;
    }

    void OnDisable()
    {
        ResetManager.OnReset -= ResetGoal;
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player" && goalPromptShown == false && GameObject.FindGameObjectsWithTag("CaughtPrompt").Length == 0) {
            Debug.Log("Player Goal!");
            goalPrompt = Instantiate(goalPromptPrefab, canvas);

            goalPromptShown = true;
        }
    }

    void ResetGoal()
    {
        if (goalPromptShown)
        {   
            Destroy(goalPrompt);
            goalPromptShown = false;
            goalPrompt = null;
        }
    }
}
