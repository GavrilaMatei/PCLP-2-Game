using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class enemyspawner : MonoBehaviour
{
    public Enemystats stats;
    [SerializeField]
    private GameObject _enemyPrefab;
    [SerializeField]
    private float Spawntimer;
    private float Timeuntilspawn;
    [Header("RoundManager")]
    [SerializeField]
    public float EnemyCountAlive;
    [SerializeField]
    public float RoundTimer;
    public float PlusHP;
    public float Plusdmg;
    bool EnemyCap;
    bool Roundpause;

    void Start()
    {
        Timeuntilspawn = Spawntimer;
        stats.Round = 1;
        RoundTimer = 0;
        RoundTimer = stats.RoundPauseTimer;
        stats.MaxEnemiesForRound = 6;
        stats.EnemyCount = 0;
        PlusHP = 2;
        stats.MaxHp = 10;
        stats.ExpBonusPerRound = 15;
        stats.EnemyDMG = 3;
        Plusdmg = 2;
    }

    // Update is called once per frame
    void Update()
    {
        EnemyCountAlive = GameObject.FindGameObjectsWithTag("enemy").Length;
        RoundEnd();

        if (EnemyCap == false && Roundpause == false && stats.EnemyCount < stats.MaxEnemiesForRound)
        {
            if (Timeuntilspawn > 0)
            {
                Timeuntilspawn -= Time.deltaTime;
            }
            else
            {
                spawnenemy();
                Timeuntilspawn = Spawntimer;
            }
        }
    }
    void spawnenemy()
    {
        Instantiate(_enemyPrefab, transform.position, Quaternion.identity);
        stats.EnemyCount++;
        if (stats.EnemyCount >= stats.MaxEnemiesForRound)
        {
            EnemyCap = true;
        }
    }
    public void RoundEnd()
    {
        if (EnemyCountAlive == 0 && EnemyCap == true)
        {
            RoundTimer = stats.RoundPauseTimer;
            EnemyCap = false;
            Roundpause = true;
        }
        if (EnemyCountAlive == 0 && Roundpause == true)
        {
            RoundTimer -= Time.deltaTime;
        }
        if (RoundTimer <= 0 && Roundpause == true)
        {
            Roundpause = false;
            stats.Round++;
            stats.MaxEnemiesForRound += 4;
            stats.EnemyCount = 0;
            if(stats.Round % 3 == 0)
            {
                PlusHP += stats.Round/2;
                stats.EnemyDMG += Plusdmg;
            }
            stats.MaxHp += PlusHP;
        }
    }
}
