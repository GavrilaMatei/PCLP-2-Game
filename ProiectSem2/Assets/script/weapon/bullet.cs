using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;

public class bullet : MonoBehaviour
{
    public Rigidbody2D rb;
    public playerstats playerstats;
    public float RandomNum;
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
                    if (RandomNum <= playerstats.CritChance)
                    {
                        collision.gameObject.GetComponent<enemyhp>().takedmg(playerstats.BulletDamage + playerstats.BulletDamage * playerstats.CritDamage / 100);
                    }
                    else
                    {
                        collision.gameObject.GetComponent<enemyhp>().takedmg(playerstats.BulletDamage);
                    }
                    Destroy(gameObject);
                    break;
                }

        }
    }
}
