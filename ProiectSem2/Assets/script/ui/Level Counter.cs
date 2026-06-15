using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.UI;

public class levelcounter : MonoBehaviour
{
    public playerstats stats;
    public TextMeshProUGUI level;
    void Update()
    {
        levelcount();
    }

    public void levelcount()
    {
        if (stats.level >= 10)
        {
            level.text = "LV " + stats.level.ToString();
        }
        else
        {
            level.text = "LV 0" + stats.level.ToString();
        }
    }
}
