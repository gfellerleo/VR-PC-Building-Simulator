using UnityEngine;
using UnityEngine.XR;
using UnityEngine.UI;
using TMPro;

public class VRHeightCalibration : MonoBehaviour
{
    [SerializeField] private float worldScale = 0.7f; // Adjust this to match your world scale
    [SerializeField] private TMP_Text calibrationText; // Reference to the TextMeshPro text field
    [SerializeField] private Button calibrationButton; // Reference to the Unity UI button

    private bool isCalibrated = false;

    private void Start()
    {
        // Hook up the button click event
        calibrationButton.onClick.AddListener(CalibrateHeight);
    }

    private void CalibrateHeight()
    {
        if (!isCalibrated)
        {
            // Get the XRNode State for the Head
            InputDevice device = InputDevices.GetDeviceAtXRNode(XRNode.Head);
            Vector3 headsetPosition;
            if (device.TryGetFeatureValue(CommonUsages.devicePosition, out headsetPosition))
            {
                // Adjust the height based on the headset's position
                float calibratedHeight = headsetPosition.y * worldScale;

                // Apply the calibrated height to the player or camera rig
                // For example, if your player/camera rig is a child of this GameObject:
                transform.position = new Vector3(transform.position.x, calibratedHeight, transform.position.z);

                // Update UI text
                calibrationText.text = "Height calibrated";

                // Mark as calibrated
                isCalibrated = true;
            }
            else
            {
                Debug.LogWarning("Failed to get headset position.");
            }
        }
    }

    private void OnDestroy()
    {
        // Clean up event listeners
        calibrationButton.onClick.RemoveListener(CalibrateHeight);
    }
}
