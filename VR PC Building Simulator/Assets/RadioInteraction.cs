using UnityEngine;

public class SimpleRadioInteractable : MonoBehaviour
{
    public AudioSource audioSource; // Assign the radio's AudioSource in the Inspector
    private bool isPlaying = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerHand")) // Assuming the player's hands are tagged as "PlayerHand"
        {
            ToggleRadio();
        }
    }

    private void ToggleRadio()
    {
        if (isPlaying)
        {
            audioSource.Stop();
        }
        else
        {
            audioSource.Play();
        }
        isPlaying = !isPlaying;
    }
}

