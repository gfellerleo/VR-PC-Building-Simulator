using UnityEngine;
using UnityEngine.UI;

public class ResetButtonHandler : MonoBehaviour
{
    public ReturningButtonParts partManager; // Reference to your ReturningButtonParts script

    private void Start()
    {
        Button resetButton = GetComponent<Button>();
        if (resetButton != null)
        {
            resetButton.onClick.AddListener(OnResetButtonClick);
        }
        else
        {
            Debug.LogError("ResetButtonHandler script requires a Button component on the same GameObject.");
        }
    }

    private void OnResetButtonClick()
    {
        if (partManager != null)
        {
            partManager.ResetParts(); // Call the ResetParts method from ReturningButtonParts
        }
        else
        {
            Debug.LogError("PartManager reference not set in ResetButtonHandler.");
        }
    }
}
