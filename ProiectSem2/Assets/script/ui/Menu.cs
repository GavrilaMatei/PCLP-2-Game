using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject menu;
    public GameObject popup;
    public GameObject overlay;
    public GameObject Player;
    public playerstats stats;

    private void Start()
    {
        menu.SetActive(false);
        stats.PauseMenuOpen = false;
    }

    private void Update()
    {
        Backtogame();
        Openpausemenu();
    }
    public void Backtogame()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && stats.PauseMenuOpen == true)
        {
            popup.SetActive(true);
            overlay.SetActive(false);
            menu.SetActive(false);
            stats.PauseMenuOpen = false;
            Player.SetActive(true);
            Time.timeScale = 1;
        }
    }

    public void Openpausemenu()
    {
        if (Input.GetKeyDown(KeyCode.P) && stats.SkillMenuOpen == false)
        {
            popup.SetActive(false);
            overlay.SetActive(true);
            menu.SetActive(true);
            Player.SetActive(false);
            stats.PauseMenuOpen = true;
            Time.timeScale = 0;
        }
    }

    public void backtomenu()
    {
        SceneManager.LoadScene("Mainmenu");
        Time.timeScale = 1;
    }
}
