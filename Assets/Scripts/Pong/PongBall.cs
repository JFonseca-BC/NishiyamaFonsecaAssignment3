using UnityEngine;

public class PongBall : MonoBehaviour
{
    public float speed = 1.5f;
    public float bigBallSpeed = 0.84f;
    public float bigScaleMultiplier = 2f;
   
   // Variables needed for bigball scaling
   private float currentSpeed;
   private Vector3 baseScale;

    private Vector3 direction;
    private GameManager gameManager;
    private Collider ballCollider;

    private void Awake()
    {
        baseScale = transform.localScale;
        currentSpeed = speed;
    }

    public void Initialize(GameManager manager, bool isBigBall)
    {
        gameManager = manager;
        ballCollider = GetComponent<Collider>();

        SetBigBall (isBigBall);
        
        // Pick a random starting angle between -45 and 45 degrees, then convert to radians
        float angle = Random.Range(-45f, 45f) * Mathf.Deg2Rad;

        // Launch towards Player 1 by default
        float dirX = -1f;
        direction = new Vector3(dirX * Mathf.Cos(angle), Mathf.Sin(angle), 0f).normalized;
    }

    public void SetBigBall(bool isBig)
    {
        if (isBig)
        {
            transform.localScale = new Vector3(
                baseScale.x * bigScaleMultiplier,
                baseScale.y * bigScaleMultiplier,
                baseScale.z
            );
            currentSpeed = bigBallSpeed;
        }
        else
        {
            transform.localScale = baseScale;
            currentSpeed = speed;
        }
    }

    private void Update()
    {
        if (gameManager == null) return;

        transform.position += direction * currentSpeed * Time.deltaTime;

        // Get all the boundaries from GameManager
        Bounds boundary = gameManager.boundaryCollider.bounds;
        Bounds p1Bounds = gameManager.paddle1Collider.bounds;
        Bounds p2Bounds = gameManager.paddle2Collider.bounds;
        
        // Get the ball's radius to interact with the boundaries correctly
        float radius = ballCollider != null ? ballCollider.bounds.extents.x : 0.25f;

        // Bouncing isn't perfect, just boundary checks and negating direction.

        // Top and bottom boundaries should bounce
        // This checks if the ball's top is above the boundary
        if (transform.position.y + radius >= boundary.max.y && direction.y > 0f)
        {
            direction.y = -direction.y;
        }
        // This checks if the ball's bottom is below the boundary
        else if (transform.position.y - radius <= boundary.min.y && direction.y < 0f)
        {
            direction.y = -direction.y;
        }

        // Should bounce off the paddles
        // Bounce off Player 1's paddle
        if (ballCollider.bounds.Intersects(p1Bounds) && direction.x < 0f)
        {
            direction.x = -direction.x;
        }
        // Bounce off Player 2's paddle
        else if (ballCollider.bounds.Intersects(p2Bounds) && direction.x > 0f)
        {
            direction.x = -direction.x;
        }

        // Left and right boundaries don't bounce, they trigger OnScore()
        // Score on Player 1, hits left edge
        if (transform.position.x - radius <= boundary.min.x)
        {
            gameManager.OnScore(2); // Player 2 scores
        }
        // Score on Player 2, hits right edge
        else if (transform.position.x + radius >= boundary.max.x)
        {
            gameManager.OnScore(1); // Player 1 scores
        }
    }
}
