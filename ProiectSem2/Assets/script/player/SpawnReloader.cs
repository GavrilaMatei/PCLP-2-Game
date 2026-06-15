using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class Gamemanager : MonoBehaviour
{
    public playerstats ps;
    public Enemystats es;
    private bool RoundExpUp;
    public TextMeshProUGUI casts;
    public GameObject Casts;
    void Start()
    {
        ps.ApS = 2;
        ps.CritChance = 10;
        ps.CritDamage = 50;
        ps.PiercingPower = 0;
        ps.SplashRadius = 0;
        ps.ProjectileSpeed = 6;
        ps.BulletDamage = 2;
        ps.bonus2on = false;
        ps.bonuson = false;
        ps.infinite = false;
        ps.Skillpoints = 0;
        ps.MoveSpeed = 4;
        RoundExpUp = true;
        es.ExpBonusPerRound = 15;
        ps.wizard = false;
        ps.fireballbonus = false;
        ps.fireballbonus2 = false;
        ps.casts = 0;
        ps.dead = false;
        Casts.SetActive(false);
    }

    private void Update()
    {
        if (es.Round % 3 == 0 && RoundExpUp == true)
        {
            es.ExpBonusPerRound += 2;
            RoundExpUp = false;
        }
        if (es.Round % 3 != 0)
        {
            RoundExpUp = true;
        }
        if (ps.fireballbonus == true)
        {
            Casts.SetActive(true);
            if (ps.casts >= 5)
                casts.text = "0";
            else
                casts.text = ps.casts.ToString();
        }

    }

}
