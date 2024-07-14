using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    [SerializeField] private Button sandboxButton;
    [SerializeField] private Button tutorialButton;

    private void Start()
    {
        // Hook up button click events
        sandboxButton.onClick.AddListener(StartSandboxProcess);
        tutorialButton.onClick.AddListener(StartTutorialProcess);
    }

    private void StartSandboxProcess()
    {
        LoadScene("MainHubSandbox");
    }

    private void StartTutorialProcess()
    {
        LoadScene("MainHubTutorial");
    }

    private void LoadScene(string sceneName)
    {
        // Load the specified scene
        SceneManager.LoadScene(sceneName);
    }
}
