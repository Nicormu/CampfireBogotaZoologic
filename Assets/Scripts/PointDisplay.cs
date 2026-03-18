using UnityEngine;
using TMPro;

// This code goes inside the text inside Highscore named "PointTexts"
// Dont forget to put the player
public class PointDisplay : MonoBehaviour
{
    // Player
    public PointsPlayer player; 
    // Text to modify 
    private TextMeshProUGUI textMesh;

    void Start()
    {
        // Finds the Text component on this object
        textMesh = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        // Check if ther is player object
        if (player != null)
        {
            // Updates the text to show the points * 100
            textMesh.text = (player.points * 100).ToString();
        }
    }
}