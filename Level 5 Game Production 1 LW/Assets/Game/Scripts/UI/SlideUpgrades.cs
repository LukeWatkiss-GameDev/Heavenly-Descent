using UnityEngine;
using DG.Tweening;

/*
* The Slide Upgrades Script moves the current gameobject that the script is attached to up and down when called
*/

public class SlideUpgrades : MonoBehaviour
{
    public void slideUp()
    {
        transform.DOLocalMoveY(-376,.5f);
    }

    public void SlideDown()
    {
        transform.DOLocalMoveY(-700,1f);
    }

    public void SlideDownBonesBroken()
    {
        transform.DOLocalMoveY(473,1f);
    }
}
