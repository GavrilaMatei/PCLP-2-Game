using UnityEngine;
using UnityEngine.SceneManagement;

public class Mainmenubutton : MonoBehaviour
{
    public void startgame()
    {
        SceneManager.LoadScene("Game");
    }
    public void quitgame()
    {
        Application.Quit();
    }
}
