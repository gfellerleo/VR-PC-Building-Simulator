using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitToMenuButton : MonoBehaviour
{


    // Method called when the "Quit to Menu" button is clicked
    public void QuitToMenu()
    {

        // Load the StartMenu scene
        SceneManager.LoadScene("StartMenu");
    }
}
