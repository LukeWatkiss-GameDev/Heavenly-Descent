using UnityEngine;

/*
* The LockMouse scirpt confines the mouse to the game window when in playing
*/

public class LockMouse : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
    }

}
