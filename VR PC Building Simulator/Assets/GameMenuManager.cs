using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.InputSystem;

public class GameMenuManager : MonoBehaviour
{
    public Transform head;
    public float SpawnDistance = 2;
    public GameObject menu;

    private bool menuActive = false;
    private bool buttonWasPressed = false; // Track if the button was pressed in the previous frame
    private UnityEngine.XR.InputDevice rightController;

    void Start()
    {
        menu.SetActive(false);  // Ensure menu starts as inactive
        List<UnityEngine.XR.InputDevice> devices = new List<UnityEngine.XR.InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller, devices);

        if (devices.Count > 0)
        {
            rightController = devices[0];
        }
    }

    void Update()
    {
        if (rightController.isValid)
        {
            bool buttonPressed;
            if (rightController.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out buttonPressed))
            {
                if (buttonPressed && !buttonWasPressed)  // Button pressed for the first time in this frame
                {
                    // Toggle menu active state
                    menuActive = !menuActive;
                    menu.SetActive(menuActive);

                    if (menuActive)
                    {
                        // Position the menu
                        menu.transform.position = head.position + new Vector3(head.forward.x, 0, head.forward.z).normalized * SpawnDistance;
                        // Update menu orientation if it's active
                        menu.transform.LookAt(new Vector3(head.position.x, menu.transform.position.y, head.position.z));
                        menu.transform.forward *= -1;
                    }
                }

                buttonWasPressed = buttonPressed;
            }
        }
        else
        {
            // Reinitialize the right controller if it's not valid
            List<UnityEngine.XR.InputDevice> devices = new List<UnityEngine.XR.InputDevice>();
            InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller, devices);

            if (devices.Count > 0)
            {
                rightController = devices[0];
            }
        }
    }
}
