using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public TextMeshProUGUI text;
    [SerializeField] private string labelPrefix = "Current Score: ";

    private void Awake()
    {
        if (text == null)
        {
            text = GetComponent<TextMeshProUGUI>();
        }
    }

    private void OnEnable()
    {
        MazeStateManager.OnScoreChanged += UpdateScoreText;

        if (MazeStateManager.instance != null)
        {
            UpdateScoreText(MazeStateManager.instance.GetCurrentScore());
        }
    }

    private void Start()
    {
        int currentScore = MazeStateManager.instance != null
            ? MazeStateManager.instance.GetCurrentScore()
            : 0;

        UpdateScoreText(currentScore);
    }

    private void OnDisable()
    {
        MazeStateManager.OnScoreChanged -= UpdateScoreText;
    }

    private void UpdateScoreText(int score)
    {
        if (text != null)
        {
            text.text = labelPrefix + score;
        }
    }
}
