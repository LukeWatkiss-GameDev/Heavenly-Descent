using UnityEngine;

/*
* The CameraFollow Script forces the camera to follow the character when they are thrown
*/

public class CameraFollow : MonoBehaviour
{
    public GameObject Player;
    public bool camFollow;
    public float smoothTime;
    Vector3 velocity = Vector3.zero;
    void FixedUpdate()
    {

        // wait for the cam follow bool to be true then move the camera towards the player smoothly
        // this bool is controlled in the DragAndShoot Script
        if(camFollow)
        {
            Vector3 cameraPos = new Vector3(transform.position.x, transform.position.y, -10);
            Vector3 playerPos = new Vector3(Player.transform.position.x,Player.transform.position.y, -10);


            transform.position = Vector3.SmoothDamp(cameraPos,playerPos, ref velocity,smoothTime);
        }
    }
}
