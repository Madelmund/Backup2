using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //pause the game on start
        //Time.timeScale =  0;
        GetComponent<Canvas>().enabled = false;
        Time.timeScale = 1.0f;
    }
    void Update()
    {
        //check to see if the escape key was pressed this frame on the keyboard
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Debug.Log("Pause the Game!");
            PauseGame();
        }
    }

    // Update is called once per frame
    public void Resume()
    {
        //this function, when clicked, will resume the game
        Time.timeScale = 1.0f;
        GetComponent<Canvas>().enabled = false;
    } 
    public void PauseGame()
    {
        //this fumction, when called, should pause the game
        Time.timeScale = 0;
        GetComponent<Canvas>().enabled = true;
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        //how do i load the main menu?
        //first: ensure main menu exists as a level (scene)
        //Second: actually load the level
        SceneManager.LoadScene("MainMenu");
    }
}
