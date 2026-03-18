using UnityEngine;
using UnityEngine.SceneManagement; 

public class MainMenu : MonoBehaviour
{
    // Loads first scene (Level1)
    public void Play()
    {
        SceneManager.LoadScene(1); 
    }

    // It exits the game (It doesnt work in web version)
    public void QuitGame()
    {
        Debug.Log("Quiting game");
        Application.Quit();
    }
}