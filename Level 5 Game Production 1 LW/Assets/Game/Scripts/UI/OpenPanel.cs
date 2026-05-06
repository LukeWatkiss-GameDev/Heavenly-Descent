using DG.Tweening;
using UnityEngine;

/*
* The Open Panel script scales the transform that the script is attached to from its current value to 1
*/

public class OpenPanel : MonoBehaviour
{
    public bool pauseMenu;
    public bool shopMenu;
    public float growAmount = 1f;
    void OnEnable()
    {
        if(!pauseMenu)
        {
            transform.localScale = Vector3.zero;
            transform.DOScale(growAmount,.5f);

        }
        else if(pauseMenu)
        {
            transform.localScale = Vector3.zero;
            transform.DOScale(growAmount,.5f).SetUpdate(true);
        }
    }

    public void ShrinkOBJ()
    {
        // small change for the shop menu only as the background darken is on the main panel object
        if(shopMenu || pauseMenu)
        {
            transform.DOScale(0f,.5f).OnComplete(()=> transform.parent.gameObject.SetActive(false));
        }
        else
        {

        transform.DOScale(0f,.5f).OnComplete(()=> gameObject.SetActive(false));
        }

        
    }
}
