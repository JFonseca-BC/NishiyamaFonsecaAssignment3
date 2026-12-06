using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    // All the canvas objects for different UIs
    public GameObject startOptionsCanvas;
    public GameObject scoreOptionsCanvas;
    public GameObject countdownCanvas;
    public GameObject gameScoreCanvas;
    public GameObject gameEndScreenCanvas;

    // All the buttons in all the canvases
    public MyButton vsAIBtn;
    public MyButton vsPlayerBtn;
    public MyButton bestOf5Btn;
    public MyButton bestOf9Btn;
    public MyButton replayBtn;

    // All the text objects in all the canvases
    public TMP_Text countdownText;
    public TMP_Text p1ScoreText;
    public TMP_Text p2ScoreText;
    public TMP_Text winnerAnnouncementText;

    // All the game objects needed for the game
    public PlayerController paddle1;
    public PlayerController paddle2;
    public Collider paddle1Collider;
    public Collider paddle2Collider;
    public Collider boundaryCollider;
    public GameObject pongBallPrefab;

    private bool isVsAI = false;
    private bool isBigBallMode = false;
    private int winningScore = 3;
    private int p1Score = 0;
    private int p2Score = 0;
    private Vector3 ballSpawnPosition = new Vector3(0f, 0f, -0.005f);
    private GameObject currentBall;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Set up all the button callbacks using MyButton's callback event
        vsAIBtn.callback += OnModeSelected;
        vsPlayerBtn.callback += OnModeSelected;
        bestOf5Btn.callback += OnScoreOptionSelected;
        bestOf9Btn.callback += OnScoreOptionSelected;
        replayBtn.callback += OnPlayAgainSelected;

        // Get the boundary using the boundary cube's collider
        float halfBoundaryHeight = boundaryCollider.bounds.extents.y;
        
        // Get the paddle's size the same way and set the boundary by subtracting
        float halfPaddleHeight = paddle1Collider.bounds.extents.y;
        paddle1.yBoundary = halfBoundaryHeight - halfPaddleHeight;
        paddle2.yBoundary = halfBoundaryHeight - halfPaddleHeight;

        ShowStartOptions();
    }

    // I'll use setActive true and false to manage which canvases are on screen
    private void ShowStartOptions()
    {
        startOptionsCanvas.SetActive(true);
        scoreOptionsCanvas.SetActive(false);
        countdownCanvas.SetActive(false);
        gameScoreCanvas.SetActive(false);
        gameEndScreenCanvas.SetActive(false);

        // Make sure paddle movement is disabled but still visible on the screen
        // use the built in enabled property from MonoBehaviour to disable the PlayerController script
        paddle1.enabled = false;
        paddle2.enabled = false;

        // Make sure the positions are zeroed out
        paddle1.ResetPaddle();
        paddle2.ResetPaddle();
    }

    // OnModeSelected is called when a startOptions button is pressed
    private void OnModeSelected(string buttonText)
    {
        isVsAI = buttonText.Contains("Computer");

        startOptionsCanvas.SetActive(false);
        scoreOptionsCanvas.SetActive(true);
    }

    // OnScoreOptionSelected is called when a scoreOptions button is pressed
    private void OnScoreOptionSelected(string buttonText)
    {
        if (buttonText.Contains("5"))
        {
            winningScore = 3;
        }
        else if (buttonText.Contains("9"))
        {
            winningScore = 5;
        }

        scoreOptionsCanvas.SetActive(false);
        // The countdown is a coroutine
        // This is a function that can be paused and resumed over multiple frames
        // This is useful because the contdown has to wait for a second between each number
        StartCoroutine(CountdownCoroutine());
    }

    // IEnumerator is a special return type that will let us yield and return each second
    // It comes from the System.Collections namespace
    private IEnumerator CountdownCoroutine()
    {
        countdownCanvas.SetActive(true);
        
        for (int i = 3; i > 0; i--)
        {
            countdownText.SetText(i.ToString());
            yield return new WaitForSeconds(1f);
        }

        countdownCanvas.SetActive(false);
        StartMatch();
    }

    // StartMatch handles score reset and configuring the paddles
    private void StartMatch()
    {
        p1Score = 0;
        p2Score = 0;
        p1ScoreText.SetText(p1Score.ToString());
        p2ScoreText.SetText(p2Score.ToString());
        gameScoreCanvas.SetActive(true);

        // Player 1 can never be AI and will always be player 1
        paddle1.isPlayer1 = true;
        paddle1.isAI = false;
        paddle1.enabled = true;

        // Player 2 can never be player 1 and will sometimes be AI
        paddle2.isPlayer1 = false;
        paddle2.isAI = isVsAI;
        paddle2.enabled = true;

        SpawnBall();
    }

    // SpawnBall is called at the beginning of a match and after each score
    private void SpawnBall()
    {
        // Quaternion.identity is a special value that means "no rotation"
        currentBall = Instantiate(pongBallPrefab, ballSpawnPosition, Quaternion.identity);
        PongBall ballScript = currentBall.GetComponent<PongBall>();
        // Calls the initialize function in PongBall and passes in the GameManager reference so that the ball can call back to the GameManager when it scores
        ballScript.Initialize(this, isBigBallMode);

        paddle2.ballTransform = currentBall.transform;
    }

    public bool ToggleBigBall()
    {
        // Simple negation toggle
        isBigBallMode = !isBigBallMode;

        if (currentBall != null)
        {
            PongBall ballScript = currentBall.GetComponent<PongBall>();
            if (ballScript != null)
            {
                ballScript.SetBigBall(isBigBallMode);
            }
        }

        return isBigBallMode;
    }

    // Handler function for scoring
    public void OnScore(int scoringPlayer)
    {
        if (scoringPlayer == 1)
        {
            p1Score++;
            p1ScoreText.SetText(p1Score.ToString());
        }
        else if (scoringPlayer == 2)
        {
            p2Score++;
            p2ScoreText.SetText(p2Score.ToString());
        }

        Destroy(currentBall);

        // Check for winning condition
        if (p1Score >= winningScore || p2Score >= winningScore)
        {
            EndGame();
        }
        else
        {
            SpawnBall();
        }
    }

    // Ends the game when win condition is met
    private void EndGame()
    {
        // Disable paddle movement
        paddle1.enabled = false;
        paddle2.enabled = false;

        if (p1Score >= winningScore)
        {
            winnerAnnouncementText.SetText("Player 1 wins!");
        }
        else if (p2Score >= winningScore)
        {
            if (isVsAI)
            {
                winnerAnnouncementText.SetText("Computer wins!");
            }
            else
            {
                winnerAnnouncementText.SetText("Player 2 wins!");
            }
        }

        gameEndScreenCanvas.SetActive(true);
    }

    private void OnPlayAgainSelected(string buttonText)
    {
        if (currentBall != null)
        {
            Destroy(currentBall);
        }

        ShowStartOptions();
    }
}
