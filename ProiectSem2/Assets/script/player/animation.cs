using UnityEngine;

public class animation : MonoBehaviour
{
    Animator am;
    playercontrol pm;
    SpriteRenderer sr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        am = GetComponent<Animator>();
        pm = GetComponent<playercontrol>();
        sr = GetComponent<SpriteRenderer>();

    }

    // Update is called once per frame
    void Update()
    {
        if (pm.moveDir.x != 0 || pm.moveDir.y != 0)
        {
            am.SetBool("move", true);

            Spritedircheck();
        }
        else
        {
            am.SetBool("move", false);
        }
    }
    void Spritedircheck()
    {
        if(pm.lastHvec<0)
        {
            sr.flipX = true;
        }
        else
        {
            sr.flipX = false;
        }
    }
}
