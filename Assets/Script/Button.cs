using UnityEngine;
using UnityEngine.SceneManagement;

public class Button : MonoBehaviour
{
    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void quitApp()
    {
        Application.Quit();
        Debug.Log("Application has quit.");
    }
}
