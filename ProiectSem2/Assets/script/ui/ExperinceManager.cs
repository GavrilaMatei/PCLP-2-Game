using TMPro;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.UI;

public class ExperinceManager : MonoBehaviour
{
    public playerstats stats;
    public Image ExpBar;
    public GameObject popup;
    public TextMeshProUGUI skillpoints;
    public float temp;
    private void Start()
    {
        stats.Experience = 0;
        stats.ExperienceCap = 100;
        stats.level = 1;
        stats.MoveSpeed = 4;
    }
    public void Update()
    {
        if (stats.Experience >= stats.ExperienceCap)
        {
            levelup();
        }
        ExpBar.fillAmount = stats.Experience / ( 100f + stats.ExperienceCap - 100f);

        if (stats.Skillpoints >= 1)
        {
            popup.SetActive(true);
            skillpoints.text = stats.Skillpoints.ToString() + " skillpoints available";
        }
        else
            popup.SetActive(false);
    }

    void levelup()
    {
        stats.level++;
        stats.Skillpoints++;
        stats.Experience -= stats.ExperienceCap;
        stats.ExperienceCap += stats.ExperienceCap / 7;
        stats.MaxHP += 10;
        temp = stats.HP += stats.MaxHP / 2;
        if (temp <= stats.MaxHP)
        {
            stats.HP += stats.MaxHP / 2;
        }
        else
            stats.HP = stats.MaxHP;
        
    }
}
