using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.UI;

public class Roundisplay : MonoBehaviour
{
    public Enemystats stats;
    public TextMeshProUGUI Round;
    void Update()
    {
        Round.text = stats.Round.ToString();
    }
}