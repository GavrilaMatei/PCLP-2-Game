using System;
using System.Xml.Serialization;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
public class HealthBarManager : MonoBehaviour 
{
    public playerstats stats;
    public TextMeshProUGUI healthpopup;
    public string HP;
    public string MaxHP;

    private void Update()
    {
        HP = stats.HP.ToString();
        MaxHP = stats.MaxHP.ToString();
        healthpopup.text = HP + "/" + MaxHP;
    }
}
