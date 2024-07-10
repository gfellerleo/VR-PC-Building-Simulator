using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.XR;
using VRBuilder.XRInteraction.Properties;

public class PCStatusChecker : MonoBehaviour
{
    public SnapZoneProperty motherboardSnapZone;
    public SnapZoneProperty processorSnapZone;
    public SnapZoneProperty ramSnapZone;
    public SnapZoneProperty coolingUnitSnapZone;
    public SnapZoneProperty powerSupplySnapZone;
    public SnapZoneProperty hardDiskSnapZone;
    public SnapZoneProperty graphicsCardSnapZone;
    public SnapZoneProperty cableSnapZone; 

    public GameObject monitorScreen; // The plane representing the monitor screen
    public VideoClip biosVideoClip; // The preloaded BIOS video clip

    private VideoPlayer videoPlayer;
    private Material monitorMaterial;

    private bool buttonWasPressed = false;
    private UnityEngine.XR.InputDevice leftController;

    void Start()
    {
        videoPlayer = monitorScreen.AddComponent<VideoPlayer>();
        videoPlayer.playOnAwake = false;
        videoPlayer.renderMode = VideoRenderMode.MaterialOverride;

        // Create a new material for the monitor screen
        monitorMaterial = new Material(Shader.Find("Unlit/Texture"));
        monitorMaterial.mainTexture = videoPlayer.targetTexture;

        // Assign the material to the monitor screen
        monitorScreen.GetComponent<Renderer>().material = monitorMaterial;

        // Disable the video player initially
        videoPlayer.enabled = false;

        // Initialize the left controller
        List<UnityEngine.XR.InputDevice> devices = new List<UnityEngine.XR.InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller, devices);

        if (devices.Count > 0)
        {
            leftController = devices[0];
        }
    }

    void Update()
    {
        if (leftController.isValid)
        {
            bool buttonPressed;
            if (leftController.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out buttonPressed))
            {
                if (buttonPressed && !buttonWasPressed)  // Button pressed for the first time in this frame
                {
                    CheckPCStatus();
                }

                buttonWasPressed = buttonPressed;
            }
        }
        else
        {
            // Reinitialize the left controller if it's not valid
            List<UnityEngine.XR.InputDevice> devices = new List<UnityEngine.XR.InputDevice>();
            InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller, devices);

            if (devices.Count > 0)
            {
                leftController = devices[0];
            }
        }
    }

    public void CheckPCStatus()
    {
        if (IsPartInserted(motherboardSnapZone) &&
            IsPartInserted(processorSnapZone) &&
            IsPartInserted(ramSnapZone) &&
            IsPartInserted(coolingUnitSnapZone) &&
            IsPartInserted(powerSupplySnapZone) &&
            IsPartInserted(hardDiskSnapZone) &&
            IsPartInserted(graphicsCardSnapZone) &&
            IsPartInserted(cableSnapZone)) // Check for the cable snap zone
        {
            ShowBIOS();
        }
    }

    private bool IsPartInserted(SnapZoneProperty snapZone)
    {
        return snapZone != null && snapZone.SnappedObject != null;
    }

    private void ShowBIOS()
    {
        // Enable the video player and play the BIOS video clip
        videoPlayer.enabled = true;
        videoPlayer.clip = biosVideoClip;
        videoPlayer.Play();
    }
}
