using UnityEngine;

public class aim : MonoBehaviour
{
    public Vector3 mousepos;
    public Camera sceneCamera;
    // Update is called once per frame
    void Update()
    {    
            mousepos = sceneCamera.ScreenToWorldPoint(Input.mousePosition);

            Vector3 aimdirection = mousepos - transform.position;
            float aimAngle = Mathf.Atan2(aimdirection.y, aimdirection.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0, 0, aimAngle);
    }
}
