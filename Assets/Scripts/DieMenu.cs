using UnityEngine;
using UnityEngine.SceneManagement; 

public class DieMenu : MonoBehaviour
{
    // Reload actual scene
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }

    // Game turns back into scene 0 (main menu)
    public void QuitGame()
    {
        SceneManager.LoadScene(0); 
    }
}
