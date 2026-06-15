using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "playerstats", menuName = "Scriptable Objects/playerstats")]
public class playerstats : ScriptableObject
{
    [Header ("Player Stats")]
    public float MoveSpeed;
    public float HP;
    public float MaxHP;
    public float IframeDuration;
    public float HPRegen;
    public float HPRegenTime;
    public bool dead;
    public bool SkillMenuOpen;
    public bool PauseMenuOpen;

    [Header("Weapon Stats")]
    public float BulletDamage;
    public float AttackSpeed;
    public float ApS;
    public float ProjectileSpeed;
    public bool normal;
    public bool Fireball;
    public bool Pierce;


    [Header("Crit")]
    public float CritDamage;
    public float CritChance;

    [Header("Experience")]
    public int Experience;
    public float level;
    public int ExperienceCap;
    public float Skillpoints;
    public float expmod;


    [Header("Rouge skills")]
    public bool bonuson;
    public bool infinite;
    public bool bonus2on;
    public int PiercingPower;

    [Header("Fireball skils")]
    public float SplashRadius;
    public bool wizard;
    public bool fireballbonus;
    public bool fireballbonus2;
    public float casts;

    [Header("General Tree")]

    public float DamageCost;
    public float Critchancecost;
    public float CritDmgCost;
    public float Hpcost;
}
