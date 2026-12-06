using UnityEngine;
using UnityEngine.SceneManagement;

public class MinigameDoor : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.Translate(0, 0, -2f);
            MazeStateManager.instance?.SaveState();
            SceneManager.LoadScene("PongGame");
        }
    }
}
