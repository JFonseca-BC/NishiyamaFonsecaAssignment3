using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class CharacterLocomotion : MonoBehaviour
{
    [Header("Input Asset")]
    [SerializeField] InputActionAsset inputActions;

    [Header("Locomotion Settings")]
    [SerializeField] float inputDampTime = 0.05f;

    [Header("Camera Settings")]
    [SerializeField] GameObject cameraObject;
    CinemachinePanTilt panTilt;

    [Header("Controllers")]
    [SerializeField] AudioController audioController;
    [SerializeField] MazeStateManager mazeStateManager;

    
    [SerializeField] GameObject ballPrefab;

    Collider playerCollider;
    LayerMask wallMask;
    Animator animator;
    InputAction moveAction;
    InputAction sprintAction;
    InputAction phaseAction;
    InputAction ResetScoreAction;
    InputAction ToggleMusicAction;
    InputAction ToggleFogAction;
    InputAction FlashlightAction;
    InputAction TimeOfDayAction;
    InputAction ThrowBallAction;

    Vector2 input;
    Vector3 spawnPoint = new Vector3(1f, 0f, -8f);
    bool isRunning = false;
    bool canPhase = false;

    void Awake()
    {
        playerCollider = GetComponent<Collider>();
        wallMask = LayerMask.GetMask("Walls");
        
        animator = GetComponent<Animator>();

        // Cache the actions from the "Player" map
        var playerMap = inputActions.FindActionMap("Player");
        moveAction = playerMap.FindAction("Movement");
        sprintAction = playerMap.FindAction("Sprint");
        phaseAction = playerMap.FindAction("TogglePhase");

        ResetScoreAction = playerMap.FindAction("ResetScore");
        ToggleMusicAction = playerMap.FindAction("ToggleMusic");
        ToggleFogAction = playerMap.FindAction("ToggleFog");
        FlashlightAction = playerMap.FindAction("ToggleFlashlight");
        TimeOfDayAction = playerMap.FindAction("SwitchTimeOfDay");
        ThrowBallAction = playerMap.FindAction("ThrowBall");

        panTilt = cameraObject?.GetComponent<CinemachinePanTilt>();
    }

    void OnEnable()
    {
        // Enable the actions when the GameObject is active
        moveAction?.Enable();
        sprintAction?.Enable();
        phaseAction?.Enable();
        ResetScoreAction?.Enable();
        ToggleMusicAction?.Enable();
        ToggleFogAction?.Enable();
        FlashlightAction?.Enable();
        TimeOfDayAction?.Enable();
        ThrowBallAction?.Enable();
        ResetManager.OnReset += ResetPlayer;
    }

    void OnDisable()
    {
        // Disable the actions when the GameObject is inactive
        moveAction?.Disable();
        sprintAction?.Disable();
        phaseAction?.Disable();
        ResetScoreAction?.Disable();
        ToggleMusicAction?.Disable();
        ToggleFogAction?.Disable();
        FlashlightAction?.Disable();
        TimeOfDayAction?.Disable();
        ThrowBallAction?.Disable();
        ResetManager.OnReset -= ResetPlayer;

        audioController?.UpdateWalkingSFX(false, false);
    }

    void Update()
    {
        // Read 2D Vector directly from WASD binding
        input = moveAction.ReadValue<Vector2>();

        // Pass directional inputs to Animator with damping
        animator.SetFloat("InputX", input.x, inputDampTime, Time.deltaTime);
        animator.SetFloat("InputY", input.y, inputDampTime, Time.deltaTime);

        // Toggle running when Sprint (Left Shift) is pressed
        if (sprintAction.WasPressedThisFrame())
        {
            isRunning = !isRunning;

            // Lower aiming animation when running. Aimlayer is on layer 1
            animator.SetLayerWeight(1, isRunning ? 0f : 1f);
            animator.SetBool("IsRunning", isRunning);
        }

        // Play footsteps when moving via WASD or auto-sprinting
        bool isMoving = isRunning || input.sqrMagnitude > 0.01f;
        audioController?.UpdateWalkingSFX(isMoving, isRunning);

        if (phaseAction.WasPressedThisFrame())
        {
            if (playerCollider != null)
            {
                canPhase = !canPhase;
                if (canPhase)
                {
                    playerCollider.excludeLayers = wallMask;
                }
                else
                {
                    playerCollider.excludeLayers = ~wallMask;
                }
            }
        }

        MazeStateManager stateManager = MazeStateManager.instance != null
            ? MazeStateManager.instance
            : mazeStateManager;

        if (ResetScoreAction.WasPressedThisFrame())
        {
            stateManager?.ResetScore();
        }

        if (ToggleMusicAction.WasPressedThisFrame())
        {
            audioController?.ToggleLevelMusic();
        }

        if (ToggleFogAction.WasPressedThisFrame())
        {
            stateManager?.ToggleFog();
        }

        if (FlashlightAction.WasPressedThisFrame())
        {
            stateManager?.ToggleFlashlight();
        }

        if (TimeOfDayAction.WasPressedThisFrame())
        {
            stateManager?.SwitchDayNight();
        }

        if (ThrowBallAction.WasPressedThisFrame())
        {
            Debug.Log("BALL THROWN");
            ThrowBall();
        }
    }


    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == "Wall")
        {
            Debug.Log("HIT WALL");
            audioController.PlayCollisionSFX();
        }
    }

    void ResetPlayer()
    {
        isRunning = false;
        animator.SetBool("IsRunning", false);
        animator.SetLayerWeight(1, 1f);
        audioController?.UpdateWalkingSFX(false, false);
        transform.position = spawnPoint;
        transform.rotation = Quaternion.identity;

        if (panTilt != null)
        {
            panTilt.PanAxis.Value = 0f;
            panTilt.TiltAxis.Value = 0f;
        }
    }

    void ThrowBall()
    {
        Vector3 spawnPos = transform.position + (transform.up * 2f) + (transform.forward * 1.2f);

        Rigidbody ball = Instantiate(ballPrefab, spawnPos, Quaternion.identity).GetComponent<Rigidbody>();
        ball.AddForce(transform.forward * 5f, ForceMode.Impulse);
    }
}