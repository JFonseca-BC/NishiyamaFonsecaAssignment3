using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    //create private internal references
    private InputActions inputActions;
    private InputAction movement;

    public TMP_InputField consoleInput;
    public bool isPlayer1 = true;
    public bool isAI = false;
    public float moveSpeed = 1.5f;
    public float aiSpeed = 1.5f; // Computer should be slower than the player.
    public float yBoundary = 4f; // Prevents paddles from going off screen.

    public Transform ballTransform;

    private void Awake()
    {
        inputActions = new InputActions(); //create new InputActions
    }

    //called when script enabled
    private void OnEnable()
    {
        if (isPlayer1)
        {
            movement = inputActions.Player.Player1Movement; // get reference to player 1 movement action
        }
        else
        {
            movement = inputActions.Player.Player2Movement; // get reference to player 2 movement action
        }
        movement.Enable(); //enable movement action
    }

    //called when script disabled
    private void OnDisable()
    {
        movement?.Disable(); //disable movement action
    }

    private void Update()
    {
        float moveY = 0f;

        if (!isPlayer1 && isAI)
        {
            if (ballTransform != null)
            {
                float deltaY = ballTransform.position.y - transform.position.y;
                
                //deadzone to prevent jittering and pixel perfect tracking
                if (Mathf.Abs(deltaY) > 0.3f)
                {
                    // Move the paddle towards the ball's Y using speed coefficient
                    moveY = Mathf.Sign(deltaY) * aiSpeed * Time.deltaTime;
                }
            }
        }
        else
        {
            // check if the console text input is active!
            if (consoleInput == null || !consoleInput.isFocused)
            {
                Vector2 v2 = movement.ReadValue<Vector2>(); //extract 2d input data
                moveY = v2.y * moveSpeed * Time.deltaTime; //calculate movement in y direction
            }
        }

        // Apply movement within screen boundaries
        Vector3 pos = transform.position;
        // Mathf.Clamp takes a value and gives it upper and lower bounds. If the value is outside the bounds
        pos.y = Mathf.Clamp(pos.y + moveY, -yBoundary, yBoundary);
        transform.position = pos;
    }

    public void ResetPaddle()
    {
        Vector3 pos = transform.position;
        pos.y = 0f; // Reset the paddle's Y position to 0
        transform.position = pos;
    }
}