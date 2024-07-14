using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VRBuilder.XRInteraction.Properties;

public class ReturningButtonParts : MonoBehaviour
{
    [Header("Cooling Fans")]
    public Transform coolingFan1;
    public Transform coolingFan2;
    public Transform coolingFan3;
    public Transform coolingFan4;

    [Header("Other Components")]
    public Transform cpuCooler;
    public Transform graphicsCard1;
    public Transform graphicsCard2;
    public Transform hardDisk1;
    public Transform hardDisk2;
    public Transform motherboard;
    public Transform powerSupply;
    public Transform processor;
    public Transform ramStick1;
    public Transform ramStick2;
    public Transform cables;

    [Header("Snap Zones")]
    public SnapZoneProperty coolingFanSnapZone1;
    public SnapZoneProperty coolingFanSnapZone2;
    public SnapZoneProperty coolingFanSnapZone3;
    public SnapZoneProperty coolingFanSnapZone4;
    public SnapZoneProperty cpuCoolerSnapZone;
    public SnapZoneProperty graphicsCardSnapZone1;
    public SnapZoneProperty graphicsCardSnapZone2;
    public SnapZoneProperty hardDiskSnapZone1;
    public SnapZoneProperty hardDiskSnapZone2;
    public SnapZoneProperty motherboardSnapZone;
    public SnapZoneProperty powerSupplySnapZone;
    public SnapZoneProperty processorSnapZone;
    public SnapZoneProperty ramStickSnapZone1;
    public SnapZoneProperty ramStickSnapZone2;
    public SnapZoneProperty cablesSnapZone;

    public Button resetButton; // Reference to the reset button in the UI

    private Dictionary<Transform, Vector3> originalPositions = new Dictionary<Transform, Vector3>();
    private Dictionary<Transform, Quaternion> originalRotations = new Dictionary<Transform, Quaternion>();
    private Dictionary<Transform, bool> partInstalled = new Dictionary<Transform, bool>();

    private bool buttonPressed = false;

    void Start()
    {
        // Initialize original positions, rotations, and installation status
        InitializePart(coolingFan1);
        InitializePart(coolingFan2);
        InitializePart(coolingFan3);
        InitializePart(coolingFan4);
        InitializePart(cpuCooler);
        InitializePart(graphicsCard1);
        InitializePart(graphicsCard2);
        InitializePart(hardDisk1);
        InitializePart(hardDisk2);
        InitializePart(motherboard);
        InitializePart(powerSupply);
        InitializePart(processor);
        InitializePart(ramStick1);
        InitializePart(ramStick2);
        InitializePart(cables);

        // Add listener to the reset button
        if (resetButton != null)
        {
            resetButton.onClick.AddListener(OnResetButtonClicked);
        }
        else
        {
            Debug.LogError("Reset Button is not assigned to the script!");
        }
    }

    private void InitializePart(Transform part)
    {
        if (part != null)
        {
            originalPositions[part] = part.position;
            originalRotations[part] = part.rotation;
            partInstalled[part] = false; // Initially, all parts are not installed
        }
    }

    public void InstallPart(Transform part)
    {
        if (partInstalled.ContainsKey(part))
        {
            partInstalled[part] = true;
        }
    }

    public void OnResetButtonClicked()
    {
        ResetParts();
    }

    public void ResetParts()
    {
        // Reset non-installed parts to their original positions and rotations
        foreach (var kvp in partInstalled)
        {
            if (!kvp.Value && kvp.Key != null)
            {
                kvp.Key.position = originalPositions[kvp.Key];
                kvp.Key.rotation = originalRotations[kvp.Key];
            }
        }
    }

    private bool IsPartInstalled(SnapZoneProperty snapZone)
    {
        return snapZone != null && snapZone.SnappedObject != null;
    }

    void Update()
    {
        // Update the installation status of parts based on snap zones
        UpdatePartInstallationStatus(coolingFan1, coolingFanSnapZone1);
        UpdatePartInstallationStatus(coolingFan2, coolingFanSnapZone2);
        UpdatePartInstallationStatus(coolingFan3, coolingFanSnapZone3);
        UpdatePartInstallationStatus(coolingFan4, coolingFanSnapZone4);
        UpdatePartInstallationStatus(cpuCooler, cpuCoolerSnapZone);
        UpdatePartInstallationStatus(graphicsCard1, graphicsCardSnapZone1);
        UpdatePartInstallationStatus(graphicsCard2, graphicsCardSnapZone2);
        UpdatePartInstallationStatus(hardDisk1, hardDiskSnapZone1);
        UpdatePartInstallationStatus(hardDisk2, hardDiskSnapZone2);
        UpdatePartInstallationStatus(motherboard, motherboardSnapZone);
        UpdatePartInstallationStatus(powerSupply, powerSupplySnapZone);
        UpdatePartInstallationStatus(processor, processorSnapZone);
        UpdatePartInstallationStatus(ramStick1, ramStickSnapZone1);
        UpdatePartInstallationStatus(ramStick2, ramStickSnapZone2);
        UpdatePartInstallationStatus(cables, cablesSnapZone);
    }

    private void UpdatePartInstallationStatus(Transform part, SnapZoneProperty snapZone)
    {
        if (snapZone != null && partInstalled.ContainsKey(part))
        {
            partInstalled[part] = IsPartInstalled(snapZone);
        }
    }
}
