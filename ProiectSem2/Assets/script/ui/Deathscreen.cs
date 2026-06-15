using UnityEngine;
using UnityEngine.SceneManagement;

public class Deathscreen : MonoBehaviour
{
    public playerstats ps;
    void Update()
    {
        if (Input.anyKeyDown && ps.dead == true)
        {
            SceneManager.LoadScene("Mainmenu");
        }
    }
}
