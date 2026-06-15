using UnityEngine;

public class Enemymove : MonoBehaviour
{
    Transform player;
    public Enemystats ES;

    void Start()
    {
        player = FindFirstObjectByType<playercontrol>().transform;   
    }   
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, ES.MoveSpeed * Time.deltaTime);
    }
}
