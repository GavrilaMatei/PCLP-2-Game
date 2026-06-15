using Unity.VisualScripting;
using UnityEngine;

public class PierceingKnife : MonoBehaviour
{
    public Rigidbody2D rb;
    public playerstats playerstats;
    public float Ppower;
    public float RandomNum;
    public float bonusdmg;

    private void Start()
    {
        Ppower = playerstats.PiercingPower;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        RandomNum = Random.Range(100, 0);

        switch (collision.gameObject.tag)
        {
            case "wall":
                {
                    Destroy(gameObject);
                    break;
                }
            case "enemy":
                {
                    if (playerstats.bonus2on == false)
                    {
                        if (RandomNum <= playerstats.CritChance)
                        {
                            collision.gameObject.GetComponent<enemyhp>().takedmg(playerstats.BulletDamage + playerstats.BulletDamage * playerstats.CritDamage / 100 + bonusdmg + bonusdmg * playerstats.CritDamage / 100);
                            Ppower--;
                        }
                        else
                        {
                            collision.gameObject.GetComponent<enemyhp>().takedmg(playerstats.BulletDamage + bonusdmg);
                            Ppower--;
                        }
                    }
                    else
                    {
                        if (RandomNum <= playerstats.CritChance)
                        {
                            collision.gameObject.GetComponent<enemyhp>().takedmg(playerstats.BulletDamage + playerstats.BulletDamage * playerstats.CritDamage / 100 * playerstats.CritChance / 100 * 300 + bonusdmg + bonusdmg * playerstats.CritDamage / 100 * playerstats.CritChance / 100 * 300);
                            Ppower--;
                        }
                        else
                        {
                            collision.gameObject.GetComponent<enemyhp>().takedmg(playerstats.BulletDamage + bonusdmg);
                            Ppower--;
                        }
                    }
                    if (Ppower == -1 && playerstats.infinite == false)
                    {
                        Destroy(gameObject);
                    }
                    if(playerstats.bonuson == true)
                    {
                        bonusdmg++;
                    }
                    if (playerstats.bonus2on == true)
                    {
                        bonusdmg++;
                    }
                    break;
                }

        }
    }
}
