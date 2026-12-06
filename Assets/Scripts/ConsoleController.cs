using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class ConsoleController : MonoBehaviour
{
    public GameObject consoleCanvas;
    public TMP_InputField inputField;
    public Transform logContent;
    public GameObject logTextPrefab;

    public GameManager gameManager;
    public Renderer backgroundRenderer;

    private InputActions inputActions;

    // Default background color
    private Color defaultColor = new Color(0.215f, 0.215f, 0.215f);

    private void Awake()
    {
        inputActions = new InputActions();
    }

    // Enables the actions to open and close the console
    private void OnEnable()
    {
        inputActions.Player.OpenConsole.performed += DoOpenConsole;
        inputActions.Player.OpenConsole.Enable();

        inputActions.Player.CloseConsole.performed += DoCloseConsole;
        inputActions.Player.CloseConsole.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.OpenConsole.Disable();
        inputActions.Player.CloseConsole.Disable();

        backgroundRenderer.material.color = defaultColor;
    }

    private void DoOpenConsole(InputAction.CallbackContext obj)
    {
        if (!inputField.isFocused)
        {
            consoleCanvas.SetActive(true);
        }
    }

    private void DoCloseConsole(InputAction.CallbackContext obj)
    {
        consoleCanvas.SetActive(false);
    }

    public void RunCommand()
    {
        string cmd = inputField.text;

        if (cmd == "") return;

        if (cmd.ToLower() == "bigball")
        {
            bool isBig = gameManager.ToggleBigBall();
            if (isBig)
            {
                AddLog("> BigBall mode activated!");
            }
            else
            {
                AddLog("> BigBall mode deactivated");
            }
        }
        else if (cmd.ToLower().Contains("color"))
        {
            switch (cmd.ToLower())
            {
                case "color:red":
                    backgroundRenderer.material.color = Color.red;
                    AddLog("> Making the background red");
                    break;
                case "color:yellow":
                    backgroundRenderer.material.color = Color.yellow;
                    AddLog("> Making the background yellow");
                    break;
                case "color:green":
                    backgroundRenderer.material.color = Color.green;
                    AddLog("> Making the background green");
                    break;
                case "color:blue":
                    backgroundRenderer.material.color = Color.blue;
                    AddLog("> Making the background blue");
                    break;
                case "color:reset":
                    AddLog("> Resetting the background");
                    backgroundRenderer.material.color = defaultColor;
                    break;
                default:
                    break;
            }
        }
        else
        {
            AddLog("> Command not recognized.");
        }

        inputField.text = "";
    }

    private void AddLog(string message)
    {
        GameObject newLog = Instantiate(logTextPrefab, logContent);
        newLog.SetActive(true);
        newLog.GetComponent<TMP_Text>().SetText(message);
    }
}
