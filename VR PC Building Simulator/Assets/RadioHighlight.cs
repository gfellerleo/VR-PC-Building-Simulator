using UnityEngine;

public class RadioHighlight : MonoBehaviour
{
    private new Renderer renderer;
    private Color originalColor;

    void Start()
    {
        renderer = GetComponent<Renderer>();
        originalColor = renderer.material.color;
    }

    public void Highlight()
    {
        renderer.material.color = Color.yellow; // Change to your desired highlight color
    }

    public void Unhighlight()
    {
        renderer.material.color = originalColor;
    }
}
