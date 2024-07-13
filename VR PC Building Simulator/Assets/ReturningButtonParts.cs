using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReturningButtonParts : MonoBehaviour
{
    public Transform PCComponents; // Referenz zum Parent-Objekt, das alle Teile enthält
    private Vector3[] originalPositions; // Array zum Speichern der ursprünglichen Positionen der Teile
    private bool[] partInstalled; // Array zum Speichern, ob ein Teil bereits verbaut wurde

    void Start()
    {
        // Initialisiere Arrays
        int numParts = PCComponents.childCount;
        originalPositions = new Vector3[numParts];
        partInstalled = new bool[numParts];

        // Speichere die ursprünglichen Positionen und markiere alle Teile als nicht verbaut
        for (int i = 0; i < numParts; i++)
        {
            originalPositions[i] = PCComponents.GetChild(i).position;
            partInstalled[i] = false; // Zu Beginn sind alle Teile nicht verbaut
        }
    }

    public void InstallPart(Transform part)
    {
        // Markiere das gegebene Teil als verbaut
        for (int i = 0; i < PCComponents.childCount; i++)
        {
            if (PCComponents.GetChild(i) == part)
            {
                partInstalled[i] = true;
                break;
            }
        }
    }

    public void ResetParts()
    {
        // Setze nur die nicht verbauten Teile zurück zu ihren ursprünglichen Positionen
        for (int i = 0; i < PCComponents.childCount; i++)
        {
            if (!partInstalled[i])
            {
                PCComponents.GetChild(i).position = originalPositions[i];
            }
        }
    }
}
