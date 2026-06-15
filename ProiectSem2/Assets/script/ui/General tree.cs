using TMPro;
using UnityEngine;

public class Generaltree : MonoBehaviour
{
    public playerstats stats;
    public TextMeshProUGUI costB;
    public TextMeshProUGUI costCC;
    public TextMeshProUGUI costCD;
    public TextMeshProUGUI costH;
    public TextMeshProUGUI bulletdmg;
    public TextMeshProUGUI Critc;
    public TextMeshProUGUI Critd;
    public TextMeshProUGUI Hpb;
    public TextMeshProUGUI bonushp;
    public TextMeshProUGUI Dmglv;
    public float bonusdmg;
    public float bonusHP;
    public float bonusCC;
    public float bonusCD;
    public float Dmglvl;
    public float HPlvl;
    public float CClvl;
    public float CDlvl;
    private void Start()
    {
        bonusdmg = 1;
        bonusHP = 2;
        bonusCC = 5;
        bonusCD = 10;
        stats.DamageCost = 1;
        stats.CritDmgCost = 2;
        stats.Critchancecost = 2;
        stats.Hpcost = 1;
        Dmglvl = 0;
    }
    private void Update()
    {
        Dmglv.text = "Damage increase (LvL " + Dmglvl.ToString() + ")";
        bulletdmg.text = "+ " + bonusdmg.ToString() + " Bullet damage";

        Hpb.text = "HP increase (LvL " + HPlvl.ToString() + ")";
        bonushp.text = "+ " + bonusHP.ToString() + " Max HP";

        Critc.text = "Crit chance increase (LvL " + CClvl.ToString() + ")";

        Critd.text = "Crit damage increase (LvL " + CDlvl.ToString() + ")";

        if (stats.DamageCost>=2)
            costB.text = "Costs " + stats.DamageCost.ToString() + " skillpoints";
        else
            costB.text = "Costs " + stats.DamageCost.ToString() + " skillpoint";
        if(stats.Hpcost >= 2)
            costH.text = "Costs " + stats.Hpcost.ToString() + " skillpoints";
        else
            costH.text = "Costs " + stats.Hpcost.ToString() + " skillpoint";
        if(stats.Critchancecost >= 2)
            costCC.text = "Costs " + stats.Critchancecost.ToString() + " skillpoints";
        else
            costCC.text = "Costs " + stats.Critchancecost.ToString() + " skillpoint";
        if(stats.DamageCost >= 2)
            costCD.text = "Costs " + stats.CritDmgCost.ToString() + " skillpoints";
        else
            costCD.text = "Costs " + stats.CritDmgCost.ToString() + " skillpoint";
    }

    public void Damageup()
    {
        if (stats.Skillpoints >= stats.DamageCost)
        {
            stats.Skillpoints -= stats.DamageCost;
            if (Dmglvl % 2 == 0)
            {
                stats.DamageCost++;
            }
            if (Dmglvl % 4 == 0)
            {
                bonusdmg++;
            }
            stats.BulletDamage += bonusdmg;
            Dmglvl++;
        }
    }
    public void HPup()
    {
        if (stats.Skillpoints >= stats.Hpcost)
        {
            stats.Skillpoints -= stats.Hpcost;
            if (HPlvl % 2 == 0)
            {
                stats.Hpcost++;
            }
            if (HPlvl % 4 == 0)
            {
                bonusHP+=2;
            }
            stats.MaxHP += bonusHP;
            HPlvl++;
        }
    }
    public void CCup()
    {
        if (stats.Skillpoints >= stats.Critchancecost && CClvl < 5)
        {
            stats.Skillpoints -= stats.Critchancecost;
            stats.Critchancecost++;
            stats.CritChance += bonusCC;
            CClvl++;
        }
    }
    public void CDup()
    {
        if (stats.Skillpoints >= stats.CritDmgCost && CDlvl < 5)
        {
            stats.Skillpoints -= stats.CritDmgCost;
            stats.CritDmgCost++;
            stats.CritDamage += bonusCD;
            CDlvl++;
        }
    }
}
