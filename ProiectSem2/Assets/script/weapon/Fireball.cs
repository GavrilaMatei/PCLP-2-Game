using UnityEngine;
using UnityEngine.Rendering;

public class Fireball : MonoBehaviour
{
    public Rigidbody2D rb;
    public playerstats playerstats;
    public float RandomNum;

    private void Update()
    {
        if (playerstats.casts > 5)
        {
            playerstats.casts = 1;
        }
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
                    if (playerstats.SplashRadius > 0)
                    {
                        if (playerstats.fireballbonus == true && playerstats.casts >= 5 && playerstats.fireballbonus2 == true)
                        {
                            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, playerstats.SplashRadius + 3);
                            foreach (Collider2D hitCollider in hitColliders)
                            {
                                    hitCollider.GetComponent<enemyhp>()?.takedmg(playerstats.BulletDamage + playerstats.BulletDamage * playerstats.CritDamage / 100);
                            }
                            playerstats.casts = 0;
                        }
                        if (playerstats.fireballbonus == true && playerstats.casts >= 5 && playerstats.fireballbonus2 == false)
                        {
                            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, playerstats.SplashRadius + 3);
                            foreach (Collider2D hitCollider in hitColliders)
                            {
                                if (RandomNum <= playerstats.CritChance)
                                {
                                    hitCollider.GetComponent<enemyhp>()?.takedmg(playerstats.BulletDamage + playerstats.BulletDamage * playerstats.CritDamage / 100);
                                }
                                else
                                {
                                    hitCollider.GetComponent<enemyhp>()?.takedmg(playerstats.BulletDamage);
                                }
                            }
                            playerstats.casts = 0;
                        }
                        else
                        {
                            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, playerstats.SplashRadius);
                            foreach (Collider2D hitCollider in hitColliders)
                            {
                                if (RandomNum <= playerstats.CritChance)
                                {
                                    hitCollider.GetComponent<enemyhp>()?.takedmg(playerstats.BulletDamage + playerstats.BulletDamage * playerstats.CritDamage / 100);
                                }
                                else
                                {
                                    hitCollider.GetComponent<enemyhp>()?.takedmg(playerstats.BulletDamage);
                                }
                            }
                        }
                    }
                    else
                    {
                        collision.GetComponent<enemyhp>()?.takedmg(playerstats.BulletDamage);
                    }
                    Destroy(gameObject);
                    break;
                }
        }
        
    }
}