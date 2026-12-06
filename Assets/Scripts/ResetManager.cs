using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class ResetManager : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;

    private InputAction restartAction;

    public static event Action OnReset;

    void Awake()
    {
        var playerMap = inputActions.FindActionMap("Player");
        restartAction = playerMap.FindAction("Restart");
    }

    void OnEnable()
    {
        restartAction?.Enable();
    }

    void OnDisable()
    {
        restartAction?.Disable();
    }

    void Update()
    {
        if (restartAction.WasPressedThisFrame())
        {
            Debug.Log("RESET PRESSED!");

            OnReset?.Invoke();
        }
    }

    public void CallReset()
    {
        OnReset?.Invoke();
    }
}