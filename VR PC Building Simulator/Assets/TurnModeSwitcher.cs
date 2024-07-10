using UnityEngine;
using TMPro;
using VRBuilder.XRInteraction; // Adjust namespace if necessary

public class TurnModeSwitcher : MonoBehaviour
{
    // Reference to the TMP Dropdown UI component in the inspector
    [SerializeField] private TMP_Dropdown turnModeDropdown;

    // Reference to the LocomotionSchemeManager
    private LocomotionSchemeManager locomotionManager;

    private void Start()
    {
        // Find the LocomotionSchemeManager in the scene
        locomotionManager = FindObjectOfType<LocomotionSchemeManager>();

        if (locomotionManager == null)
        {
            Debug.LogError("LocomotionSchemeManager not found in the scene.");
            return;
        }

        // Initialize TMP Dropdown UI
        if (turnModeDropdown != null)
        {
            // Set default value to Snap Turn (index 0)
            turnModeDropdown.SetValueWithoutNotify(0); // Set value without invoking callback

            // Add listener to the dropdown's value change event
            turnModeDropdown.onValueChanged.AddListener(OnDropdownValueChanged);
        }
        else
        {
            Debug.LogWarning("TMP Dropdown reference not set in the inspector.");
        }

        // Set initial turn mode to Snap Turn
        locomotionManager.TurnStyle = LocomotionSchemeManager.TurnStyleType.Snap;
    }

    private void OnDropdownValueChanged(int index)
    {
        // Example logic based on dropdown value
        switch (index)
        {
            case 0: // Snap Turn
                locomotionManager.TurnStyle = LocomotionSchemeManager.TurnStyleType.Snap;
                break;
            case 1: // Continuous Turn
                locomotionManager.TurnStyle = LocomotionSchemeManager.TurnStyleType.Continuous;
                break;
            default:
                Debug.LogWarning($"Unexpected dropdown value: {index}");
                break;
        }
    }

    private void OnDestroy()
    {
        // Clean up event listener
        if (turnModeDropdown != null)
        {
            turnModeDropdown.onValueChanged.RemoveListener(OnDropdownValueChanged);
        }
    }
}
