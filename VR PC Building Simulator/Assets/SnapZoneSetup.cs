using UnityEngine;
using VRBuilder.XRInteraction.Properties;

public class SnapZoneSetupGlobal : MonoBehaviour
{
    void Start()
    {
        SnapZoneProperty[] snapZones = FindObjectsOfType<SnapZoneProperty>();

        foreach (SnapZoneProperty snapZone in snapZones)
        {
            // Ensure the snap zone game object is active
            snapZone.gameObject.SetActive(true);

            // Check if the snap zone has a highlight component
            Renderer highlightRenderer = snapZone.GetComponent<Renderer>();
            if (highlightRenderer != null)
            {
                // Ensure the highlight renderer is enabled
                highlightRenderer.enabled = true;
            }
            else
            {
                // If there's no renderer, try to find one deeper in the hierarchy
                highlightRenderer = snapZone.GetComponentInChildren<Renderer>();
                if (highlightRenderer != null)
                {
                    highlightRenderer.enabled = true;
                }
                else
                {
                    Debug.LogWarning("No highlight renderer found on snap zone: " + snapZone.name);
                }
            }
        }
    }
}
