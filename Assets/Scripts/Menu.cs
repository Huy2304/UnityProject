using UnityEngine;
using UnityEngine.SceneManagement;
public class Menu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
        Debug.Log("Da click");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Da click quit");
    }
}
