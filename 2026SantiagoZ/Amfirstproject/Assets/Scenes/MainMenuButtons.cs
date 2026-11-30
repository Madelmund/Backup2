using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenuButtons : MonoBehaviour
{
    [Header("Menu Setup")]
    public GameObject mainMenuPanel;
    
    
    public void ExitGame()
    {

        //Grants access to application runtime
        //Forces a stop the the application
        Application.Quit();
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
