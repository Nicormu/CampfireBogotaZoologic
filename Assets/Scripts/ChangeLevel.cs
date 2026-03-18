using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeLevel : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Verification to only player to change scene
        if (collision.gameObject.CompareTag("Player"))
        {
            // Get actual scene
            int actualScene = SceneManager.GetActiveScene().buildIndex;
            
            // Load next scene
            SceneManager.LoadScene(actualScene + 1);
        }
    }
}