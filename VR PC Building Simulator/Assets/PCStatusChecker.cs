using UnityEngine;
using UnityEngine.Video;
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
    
    public GameObject monitorScreen; // The plane representing the monitor screen
    public VideoClip biosVideoClip; // The preloaded BIOS video clip

    private VideoPlayer videoPlayer;
    private Material monitorMaterial;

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
    }

    public void CheckPCStatus()
    {
        if (IsPartInserted(motherboardSnapZone) &&
            IsPartInserted(processorSnapZone) &&
            IsPartInserted(ramSnapZone) &&
            IsPartInserted(coolingUnitSnapZone) &&
            IsPartInserted(powerSupplySnapZone) &&
            IsPartInserted(hardDiskSnapZone) &&
            IsPartInserted(graphicsCardSnapZone))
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
