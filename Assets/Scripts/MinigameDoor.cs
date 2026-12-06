using UnityEngine;

public class MinigameDoor : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.Translate(0, 0, -2f);
            UnityEngine.SceneManagement.SceneManager.LoadScene("PongGame");
        }
    }
}
