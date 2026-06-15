using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class enemyhp : MonoBehaviour
{
    public playerstats stats;
    public Enemystats ES;
    public float hpe;
    [SerializeField]
    private int randomnum;
    void Start()
    {
        hpe=ES.MaxHp;    
    }
    public void takedmg(float dmgamount)
    {
        
        hpe -= dmgamount;

        if(hpe <= 0)
        {
            randomnum = Random.Range(ES.ExpBonusPerRound, ES.ExpBonusPerRound + ES.ExpBonusPerRound / 3);
            Destroy(gameObject);
            if (stats.wizard == true)
            {
                ExperienceGain(randomnum + randomnum / 4);
            }
            else
            {
                ExperienceGain(randomnum);
            }
        }
    }
    public void ExperienceGain(int amount)
    {
        stats.Experience += amount;
    }
}
