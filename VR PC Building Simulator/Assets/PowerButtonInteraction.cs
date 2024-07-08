using UnityEngine;
using VRBuilder.BasicInteraction.Properties;
using VRBuilder.XRInteraction.Properties; // Adjust namespace as per your setup

public class PowerButtonInteraction : MonoBehaviour
{
    public PCStatusChecker pcStatusChecker; // Reference to your PCStatusChecker script
    private TouchableProperty touchableProperty;

    void Start()
    {
        // Get the TouchableProperty component attached to this object
        touchableProperty = GetComponent<TouchableProperty>();

        // Ensure touchableProperty is not null (just in case)
        if (touchableProperty != null)
        {
            // Add listener for when this object is touched
            touchableProperty.TouchStarted.AddListener(OnTouchStarted);
        }
        else
        {
            Debug.LogError("TouchableProperty component not found on " + gameObject.name);
        }
    }

    void OnTouchStarted(TouchablePropertyEventArgs args)
    {
        // When the button is touched, call CheckPCStatus() from PCStatusChecker script
        pcStatusChecker.CheckPCStatus();
    }

    void OnDestroy()
    {
        // Clean up event listeners
        if (touchableProperty != null)
        {
            touchableProperty.TouchStarted.RemoveListener(OnTouchStarted);
        }
    }
}
