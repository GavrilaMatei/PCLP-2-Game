using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class SkillTreeManager : MonoBehaviour
{
    public GameObject SkillTree;
    public GameObject popup;
    public GameObject overlay;
    public GameObject tip;
    public GameObject Player;
    public playerstats stats;
    public TextMeshProUGUI skillpoints;
    public GameObject menu;
    public void Start()
    {
        SkillTree.SetActive(false);
    }
    public void Update()
    {
        OpenSkillMenu();
        Backtogame();
        skillpoints.text ="Skillpoints available : " + stats.Skillpoints.ToString();
    }
    public void Backtogame()
    {
        if(Input.GetKeyDown(KeyCode.Escape) && stats.SkillMenuOpen == true)
        {
            popup.SetActive(true);
            overlay.SetActive(false);
            stats.SkillMenuOpen = false;
            SkillTree.SetActive(false);
            Player.SetActive(true);
            Time.timeScale = 1;
            tip.SetActive(false);

        }
    }

    public void OpenSkillMenu()
    {
        if(Input.GetKeyDown(KeyCode.K) && stats.PauseMenuOpen ==false)
        {
            menu.SetActive(false);
            popup.SetActive(false);
            overlay.SetActive(true);
            SkillTree.SetActive(true);
            Player.SetActive(false);
            stats.SkillMenuOpen = true;
            Time.timeScale = 0;
        }
    }
}
