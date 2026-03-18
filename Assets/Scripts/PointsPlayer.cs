using UnityEngine;

public class PointsPlayer : MonoBehaviour
{
    // Player always starts with 0 points
    public int points = 0;

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the object the player walked through is an ice
        if (collision.gameObject.CompareTag("Ice"))
        {
            points++;
        }
    }
}