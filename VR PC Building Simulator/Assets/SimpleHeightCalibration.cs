using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.UI;
using TMPro;
using UnityEngine.XR.Management;

public class UserHeightCalibration : MonoBehaviour
{
    [SerializeField] private Button calibrateButton;
    [SerializeField] private TextMeshProUGUI heightText;

    private bool isCalibrating = false;
    private float initialHeadsetYPosition;
    private XRLoader xrLoader;
    private float worldScale = 0.7f; // Assuming the world is scaled to 0.7

    void Start()
    {
        // Hook up the button click event
        calibrateButton.onClick.AddListener(OnCalibrateButtonClick);

        // Get the XR loader (assuming XR Plugin Management is used)
        xrLoader = XRGeneralSettings.Instance.Manager.activeLoader;
    }

    void Update()
    {
        if (isCalibrating)
        {
            CalibrateHeight();
        }
    }

    private void OnCalibrateButtonClick()
    {
        if (!isCalibrating)
        {
            StartCalibration();
        }
        else
        {
            CancelCalibration();
        }
    }

    private void StartCalibration()
    {
        isCalibrating = true;
        initialHeadsetYPosition = Camera.main.transform.position.y;
        heightText.text = "Calibrating...";
    }

    private void CalibrateHeight()
    {
        // Calculate the height difference since start calibration
        float currentHeadsetYPosition = Camera.main.transform.position.y;
        float heightDifference = (currentHeadsetYPosition - initialHeadsetYPosition) * worldScale;

        // Update the UI text to show the calibrated height
        heightText.text = $"Calibrated Height: {heightDifference:F2} meters";

        // Perform the XR-specific calibration (adjust as per your XR SDK)
        PerformXRHeightCalibration(heightDifference);
    }

    private void CancelCalibration()
    {
        isCalibrating = false;
        heightText.text = "Height Calibration Canceled";
    }

    private void PerformXRHeightCalibration(float heightDifference)
    {
        if (xrLoader != null)
        {
            XRInputSubsystem inputSubsystem = xrLoader.GetLoadedSubsystem<XRInputSubsystem>();
            if (inputSubsystem != null)
            {
                // Adjust the tracking origin by the height difference
                inputSubsystem.TrySetTrackingOriginMode(TrackingOriginModeFlags.Device);
            }
            else
            {
                Debug.LogWarning("XR Input Subsystem is not available.");
            }
        }
        else
        {
            Debug.LogWarning("XR Loader is not available.");
        }
    }
}
