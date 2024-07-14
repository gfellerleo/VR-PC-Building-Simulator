using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VRBuilder.XRInteraction.Properties;

public class ChecklistManager : MonoBehaviour
{
    public SnapZoneProperty motherboardSnapZone;
    public SnapZoneProperty processorSnapZone;
    public SnapZoneProperty ramSnapZone;
    public SnapZoneProperty coolingUnitSnapZone;
    public SnapZoneProperty caseFanSnapZone;
    public SnapZoneProperty powerSupplySnapZone;
    public SnapZoneProperty hardDiskSnapZone;
    public SnapZoneProperty graphicsCardSnapZone;
    public SnapZoneProperty cableSnapZone;

    // UI Toggle fields for checkboxes
    public Toggle motherboardToggle;
    public Toggle cpuToggle;
    public Toggle ramToggle;
    public Toggle coolingUnitToggle;
    public Toggle caseFanToggle;
    public Toggle powerSupplyToggle;
    public Toggle hardDiskToggle;
    public Toggle graphicsCardToggle;
    public Toggle cableToggle;

    private Dictionary<SnapZoneProperty, Toggle> snapZoneToToggleMap;
    private Color neonGreenColor = new Color(57f / 255f, 255f / 255f, 20f / 255f, 1f); // Bright neon green with full opacity

    private void Start()
    {
        InitializeMappings();
    }

    private void InitializeMappings()
    {
        snapZoneToToggleMap = new Dictionary<SnapZoneProperty, Toggle>
        {
            { motherboardSnapZone, motherboardToggle },
            { processorSnapZone, cpuToggle },
            { ramSnapZone, ramToggle },
            { coolingUnitSnapZone, coolingUnitToggle },
            { caseFanSnapZone, caseFanToggle },
            { powerSupplySnapZone, powerSupplyToggle },
            { hardDiskSnapZone, hardDiskToggle },
            { graphicsCardSnapZone, graphicsCardToggle },
            { cableSnapZone, cableToggle }
        };

        // Check if any references are not assigned and log a warning
        foreach (var pair in snapZoneToToggleMap)
        {
            if (pair.Key == null)
            {
                Debug.LogWarning($"SnapZoneProperty for {pair.Value.name} is not assigned!");
            }
            if (pair.Value == null)
            {
                Debug.LogWarning($"Toggle for {pair.Key?.gameObject.name} is not assigned!");
            }
        }
    }

    private void Update()
    {
        UpdateChecklistStatus();
    }

    private void UpdateChecklistStatus()
    {
        foreach (var pair in snapZoneToToggleMap)
        {
            SnapZoneProperty snapZone = pair.Key;
            Toggle checklistToggle = pair.Value;

            if (snapZone != null && checklistToggle != null)
            {
                bool isChecked = snapZone.SnappedObject != null;
                checklistToggle.isOn = isChecked;

                // Change the checkmark color to neon green if checked, otherwise set to white
                Image checkmarkImage = checklistToggle.graphic as Image;
                if (checkmarkImage != null)
                {
                    checkmarkImage.color = isChecked ? neonGreenColor : Color.white;
                }
            }
        }
    }
}
