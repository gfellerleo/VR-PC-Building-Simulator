using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using TMPro;
using UnityEngine.XR.Management;
using VRBuilder.XRInteraction;

public class SimpleHeightCalibration : MonoBehaviour
{
    public Button calibrateButton; // Button to trigger calibration
    public TMP_Text heightDisplayText; // Text to display the player's height
    public Transform xrRig; // The XR Rig or XR Origin
    private float playerHeight;
    private XRInputSubsystem xrInputSubsystem;

    void Start()
    {
        calibrateButton.onClick.AddListener(CalibrateHeight);
        xrInputSubsystem = XRGeneralSettings.Instance.Manager.activeLoader.GetLoadedSubsystem<XRInputSubsystem>();
    }

    void CalibrateHeight()
    {
        // Recenter the XR device
        xrInputSubsystem.TryRecenter();

        // Get the headset's local position in the XR space
        InputDevice headDevice = InputDevices.GetDeviceAtXRNode(XRNode.Head);
        Vector3 headsetPosition;
        if (headDevice.TryGetFeatureValue(CommonUsages.devicePosition, out headsetPosition))
        {
            playerHeight = headsetPosition.y;

            // Adjust the XR Rig's position
            Vector3 rigPosition = xrRig.position;
            rigPosition.y = playerHeight;
            xrRig.position = rigPosition;

            // Update the UI text with the player's height
            heightDisplayText.text = "Player Height: " + playerHeight.ToString("F2") + " meters";

            // Notify TeleportationAreaVRBuilder script of the updated height
            TeleportationAreaVRBuilder[] teleportAreas = FindObjectsOfType<TeleportationAreaVRBuilder>();
            foreach (TeleportationAreaVRBuilder teleportArea in teleportAreas)
            {
                teleportArea.SetPlayerHeight(playerHeight);
            }
        }
        else
        {
            Debug.LogWarning("Could not get headset position.");
        }
    }
}
