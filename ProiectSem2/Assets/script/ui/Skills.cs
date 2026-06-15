using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.UI;

public class Skills : MonoBehaviour
{
    public playerstats stats;

    [Header("Pierce lvl1")]
    public bool pierce1;
    public Button piercelv1;
    [Header("Pierce lvl2")]
    public bool pierce2;
    public Button Piercelv2;
    [Header("Pierce lvl3")]
    public bool pierce3;
    public Button Piercelv3;
    [Header("Pierce lvl4")]
    public bool pierce4;
    public Button piercelv4;
    [Header("Pierce lvl5")]
    public bool pierce5;
    public Button piercelv5;
    [Header("Rapid rouge")]
    public bool rouge;
    public Button RRouge;
    [Header("Deadly assasin")]
    public bool assasin;
    public Button Dassasin;


    [Header("fireball lvl1")]
    public bool fireball1;
    public Button fireballlv1;
    [Header("fireball lvl2")]
    public bool fireball2;
    public Button fireballlv2;
    [Header("fireball lvl3")]
    public bool fireball3;
    public Button fireballlv3;
    [Header("fireball lvl4")]
    public bool fireball4;
    public Button fireballlv4;
    public TextMeshProUGUI casts;
    [Header("fireball lvl5")]
    public bool fireball5;
    public Button fireballlv5;
    [Header("Careful Caster")]
    public bool caster;
    public Button casterb;
    [Header("Wizard's knowledge")]
    public bool wizard;
    public Button wizardb;

    private void Start()
    {
        pierce1 = false;
        fireball1 = false;
        Piercelv2.interactable = false;
        Piercelv3.interactable = false;
        piercelv4.interactable = false;
        piercelv5.interactable = false;
        RRouge.interactable = false;
        Dassasin.interactable = false;
        fireballlv2.interactable = false;
        fireballlv3.interactable = false;
        fireballlv4.interactable = false;
        fireballlv5.interactable = false;
        wizardb.interactable = false;
        casterb.interactable = false;
    }

    public void piercelvl1()
    {
        if(pierce1 == false && stats.Skillpoints >= 1)
        {
            stats.Skillpoints -= 1;
            pierce1 = true;
            stats.normal = false;
            stats.Pierce = true;
            stats.PiercingPower = 1;
            piercelv1.interactable = false;
            fireballlv1.interactable = false;
            Piercelv2.interactable = true;
            RRouge.interactable = true;
        }
    }
    public void piercelvl2()
    {
        if(pierce2 == false && pierce1 == true && stats.Skillpoints >= 2)
        {
            stats.Skillpoints -= 2;
            pierce2 = true;
            stats.PiercingPower += 2;
            stats.BulletDamage += 3;
            Piercelv2.interactable = false;
            Piercelv3.interactable = true;
        }
    }
    public void RapidRouge()
    {
        if (rouge == false && pierce1 == true && stats.Skillpoints >= 1)
        {
            stats.Skillpoints -= 1;
            rouge = true;
            stats.MoveSpeed += 1.5f;
            stats.ProjectileSpeed += 6;
            stats.ApS += 0.4f;
            RRouge.interactable = false;
        }
    }
    public void PierceLvl3()
    {
        if (pierce3 == false && pierce2 == true && stats.Skillpoints >= 2)
        {
            stats.Skillpoints -= 2;
            pierce3 = true;
            Piercelv3.interactable = false;
            stats.bonuson = true;
            piercelv4.interactable = true;
            Dassasin.interactable = true;
        }
    }
    public void PierceLvl4()
    {
        if (pierce4 == false && pierce3 == true && stats.Skillpoints >= 3)
        {
            stats.Skillpoints -= 3;
            pierce4 = true;
            piercelv4.interactable = false;
            stats.infinite = true;
            piercelv5.interactable = true;

        }
    }
    public void Deadlyassasin()
    {
        if (assasin == false && pierce3 == true && stats.Skillpoints >= 2)
        {
            stats.Skillpoints -= 2;
            assasin = true;
            Dassasin.interactable = false;
            stats.CritChance += 15;
            stats.CritDamage += 50;

        }
    }
    public void PierceLvl5()
    {
        if (pierce5 == false && pierce4 == true && stats.Skillpoints >= 5)
        {
            stats.Skillpoints -= 5;
            pierce5 = true;
            piercelv5.interactable = false;
            stats.bonus2on = true;
        }
    }



    public void fireballlvl1()
    {
        if (fireball1 == false && stats.Skillpoints >= 1)
        {
            stats.Skillpoints -= 1;
            fireball1 = true;
            stats.normal = false;
            stats.Fireball = true;
            stats.SplashRadius  = 1.5f;
            fireballlv1.interactable = false;
            piercelv1.interactable = false;
            fireballlv2.interactable = true;
            wizardb.interactable = true;
        }
    }
    public void fireballlvl2()
    {
        if (fireball2 == false && fireball1 == true && stats.Skillpoints >= 2)
        {
            stats.Skillpoints -= 2;
            fireball2 = true;
            stats.SplashRadius  += 1;
            fireballlv2.interactable = false;
            fireballlv3.interactable = true;
        }
    }
    public void WizardK()
    {
        if (wizard  == false && fireball1 == true && stats.Skillpoints >= 1)
        {
            stats.Skillpoints -= 1;
            wizard  = true;
            stats.wizard = true;
            wizardb.interactable = false;
        }
    }
    public void fireballLvl3()
    {
        if (fireball3 == false && fireball2 == true && stats.Skillpoints >= 2)
        {
            stats.Skillpoints -= 2;
            fireball3 = true;
            fireballlv3.interactable = false;
            stats.SplashRadius += 0.5f;
            stats.CritDamage += 50;
            fireballlv4.interactable = true;
            casterb.interactable = true;
        }
    }
    public void fireballLvl4()
    {
        if (fireball4 == false && fireball3 == true && stats.Skillpoints >= 3)
        {
            stats.Skillpoints -= 3;
            fireball4 = true;
            fireballlv4.interactable = false;
            stats.fireballbonus = true;
            fireballlv5.interactable = true;
        }
    }
    public void CarefulCaster()
    {
        if (caster  == false && fireball3 == true && stats.Skillpoints >= 2)
        {
            stats.Skillpoints -= 2;
            caster  = true;
            casterb.interactable = false;
            stats.BulletDamage += 8;
            stats.ApS -= 0.5f;

        }
    }
    public void fireballLvl5()
    {
        if (fireball5 == false && fireball4 == true && stats.Skillpoints >= 5)
        {
            stats.Skillpoints -= 5;
            fireball5 = true;
            fireballlv5.interactable = false;
            stats.fireballbonus2 = true;
            stats.CritChance = 0;
            stats.CritDamage += 500;
        }
    }
}
