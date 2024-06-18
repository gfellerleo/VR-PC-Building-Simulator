using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace YourNamespace
{
    public class ToggleHighlightOnGrab : MonoBehaviour
    {
        public Outline outlineScript; // Reference to the Outline component
        private XRGrabInteractable grabInteractable; // Reference to XRGrabInteractable component
        private bool isGrabbed = false; // Flag to track if the object is currently grabbed

        private void Awake()
        {
            grabInteractable = GetComponent<XRGrabInteractable>();

            // Ensure the outline script is assigned
            if (outlineScript == null)
            {
                Debug.LogError("Outline script is not assigned in ToggleHighlightOnGrab script!");
                enabled = false; // Disable the script if outline script is not assigned
            }
        }

        private void Start()
        {
            // Subscribe to grab interactable events
            grabInteractable.selectEntered.AddListener(OnSelectEntered);
            grabInteractable.selectExited.AddListener(OnSelectExited);
        }

        private void OnDestroy()
        {
            // Unsubscribe from events to avoid memory leaks
            grabInteractable.selectEntered.RemoveListener(OnSelectEntered);
            grabInteractable.selectExited.RemoveListener(OnSelectExited);
        }

        private void OnSelectEntered(SelectEnterEventArgs args)
        {
            // When the object is grabbed, enable outline only if it's not already grabbed
            if (!isGrabbed && outlineScript != null)
            {
                outlineScript.enabled = true;
                isGrabbed = true;
            }
        }

        private void OnSelectExited(SelectExitEventArgs args)
        {
            // When the object is released, disable outline permanently
            if (outlineScript != null)
            {
                outlineScript.enabled = false;
                isGrabbed = false; // Reset the grabbed state
            }
        }
    }
}
