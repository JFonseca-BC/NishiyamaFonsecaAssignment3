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

    Collider playerCollider;
    LayerMask wallMask;
    Animator animator;
    InputAction moveAction;
    InputAction sprintAction;
    InputAction phaseAction;
    InputAction restartAction;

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
        restartAction = playerMap.FindAction("Restart");

        panTilt = cameraObject?.GetComponent<CinemachinePanTilt>();
    }

    void OnEnable()
    {
        // Enable the actions when the GameObject is active
        moveAction?.Enable();
        sprintAction?.Enable();
        phaseAction?.Enable();
        restartAction?.Enable();
    }

    void OnDisable()
    {
        // Disable the actions when the GameObject is inactive
        moveAction?.Disable();
        sprintAction?.Disable();
        phaseAction?.Disable();
        restartAction?.Disable();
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

        if (restartAction.WasPressedThisFrame())
        {
            transform.position = spawnPoint;
            transform.rotation = Quaternion.identity;

            if (panTilt != null)
            {
                panTilt.PanAxis.Value = 0f;
                panTilt.TiltAxis.Value = 0f;
            }
        }
    }
}