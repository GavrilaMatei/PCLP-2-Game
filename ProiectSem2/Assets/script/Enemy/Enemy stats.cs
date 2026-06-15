using UnityEngine;

[CreateAssetMenu(fileName = "Enemystats", menuName = "Scriptable Objects/Enemystats")]
public class Enemystats : ScriptableObject
{
    [Header("Enemy Stats")]
    public float MaxHp;
    public float EnemyDMG;
    public float MoveSpeed;
    public int ExpBonusPerRound;

    [Header("Round Managment")]
    public float MaxEnemiesForRound;
    public float RoundPauseTimer;
    public int Round;
    public float EnemyCount;
}
