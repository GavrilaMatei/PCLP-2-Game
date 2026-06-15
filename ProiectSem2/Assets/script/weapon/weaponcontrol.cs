using NUnit.Framework.Constraints;
using UnityEngine;

public class weaponcontrol : MonoBehaviour
{
    public GameObject bullet;
    public GameObject Pierce;
    public GameObject Fireball;
    public Transform firepoint;
    public bool Canfire;
    private float timer;
    public playerstats playerstats;

    private void Start()
    {
        playerstats.normal = true;
        playerstats.Pierce = false;
        playerstats.Fireball = false;

    }
    public void Update()
    {
        playerstats.AttackSpeed = 1 / playerstats.ApS;
        input();       
    }
    public void input()
    {
        if (!Canfire)
        {
            timer += Time.deltaTime;
            if (timer > playerstats.AttackSpeed)
            {
                Canfire = true;
                timer = 0;
            }
        }

        if ( Input.GetMouseButton(0) && Canfire)
        {
            Fire();
        }
    }
    public void Fire()
    {
        if (playerstats.normal == true)
        {
            Canfire = false;
            GameObject projectile = Instantiate(bullet, firepoint.position, firepoint.rotation);
            projectile.GetComponent<Rigidbody2D>().AddForce(firepoint.up * playerstats.ProjectileSpeed, ForceMode2D.Impulse);
        }
        if (playerstats.Pierce == true)
        {
            Canfire = false;
            GameObject projectile = Instantiate(Pierce, firepoint.position, firepoint.rotation);
            projectile.GetComponent<Rigidbody2D>().AddForce(firepoint.up * playerstats.ProjectileSpeed, ForceMode2D.Impulse);
        }
        if (playerstats.Fireball == true)
        {
            Canfire = false;
            GameObject projectile = Instantiate(Fireball, firepoint.position, firepoint.rotation);
            projectile.GetComponent<Rigidbody2D>().AddForce(firepoint.up * playerstats.ProjectileSpeed, ForceMode2D.Impulse);
            playerstats.casts++;
        }
    }
}
