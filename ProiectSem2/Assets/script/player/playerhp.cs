using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class playerhp : MonoBehaviour
{
    public Image HealthBar;
    public playerstats playerstats;
    public Enemystats ES;
    public GameObject player;
    public GameObject Death;
    public GameObject overlay;
    float Regentimer;
    [Header("I-Frames")]
    float Itimer;
    bool isinvincible;
    

    void Start()
    {
        playerstats.MaxHP = 100f;
        playerstats.HP = playerstats.MaxHP;
        Regentimer = playerstats.HPRegenTime;
        Death.SetActive(false);
        overlay.SetActive(false);
    }

    void Update()
    {
        if(Regentimer > 0)
        {
            Regentimer -= Time.deltaTime;
        }
        else
        {
            heal();
            Regentimer = playerstats.HPRegenTime;
        }


        if (Itimer > 0)
        {
            Itimer -= Time.deltaTime;
        }

        else if (isinvincible)
        {
            isinvincible = false;
        }

        HealthBar.fillAmount = playerstats.HP / playerstats.MaxHP;
    }

    public void takedamageplayer(float damagetaken)
    {
        if (!isinvincible)
        {
            playerstats.HP -= damagetaken;
            Itimer = playerstats.IframeDuration;
            isinvincible = true;

            if (playerstats.HP <= 0)
            {
                kill();
            }
        }   
    }
    public void kill()
    {
        player.SetActive(false);
        Death.SetActive(true);
        overlay.SetActive(true);
        playerstats.dead = true;
    }
    public void heal()
    {
        playerstats.HP += playerstats.HPRegen;

        if (playerstats.HP > playerstats.MaxHP)
        {
            playerstats.HP = playerstats.MaxHP;
        }
    }

    private void OnCollisionStay2D(Collision2D col)
    {
        if (col.gameObject.tag == "enemy")
        {
            takedamageplayer(ES.EnemyDMG);
        }
    }
}
