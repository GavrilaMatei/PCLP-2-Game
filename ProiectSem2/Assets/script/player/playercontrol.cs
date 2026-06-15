using System.Threading;
using UnityEngine;

public class playercontrol : MonoBehaviour
{
    public Camera sceneCamera;
    [SerializeField]
    Rigidbody2D rb;
    [HideInInspector]
    public float lastHvec;
    [HideInInspector]
    public float lastVvec;
    [HideInInspector]
    public Vector2 moveDir;
    public playerstats playerstats;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        InputManagment();
    }
    void FixedUpdate()
    {
        move();
    }
    void InputManagment()
    {
        float movex = Input.GetAxisRaw("Horizontal");
        float movey = Input.GetAxisRaw("Vertical");

        moveDir = new Vector2(movex, movey).normalized;

        if (moveDir.x !=0)
        {
            lastHvec = moveDir.x;

        }
        if (moveDir.y != 0)
        {
            lastVvec = moveDir.y;

        }

    }
    void move()
    {
        rb.linearVelocity = new Vector2(moveDir.x * playerstats.MoveSpeed, moveDir.y * playerstats.MoveSpeed);


    }

}
