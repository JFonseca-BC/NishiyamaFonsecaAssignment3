using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    [SerializeField] private Transform canvas;
    [SerializeField] private GameObject goalPromptPrefab;

    private bool goalPromptShown = false;

    private void Awake()
    {
        canvas = GameObject.Find("Canvas").transform;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player" && goalPromptShown == false) {
            Debug.Log("Player Goal!");
            Instantiate(goalPromptPrefab, canvas);

            goalPromptShown = true;
        }
    }
}
