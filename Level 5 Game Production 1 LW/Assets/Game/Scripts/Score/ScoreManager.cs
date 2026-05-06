using UnityEngine;

/*
* The Score manager keeps track of the total money between even when a new scene is loaded (using the DontDestroy Script)
*/
public class ScoreManager : MonoBehaviour
{
    public float moneyMultiplier;
    public float totalMoney;
    public float moneyEarnedThisLevel;
    public float totalBonesBroken;

    public void CalculateMoneyToAdd(int bonesBroken)
    {
        totalBonesBroken += bonesBroken;
        
        totalMoney += bonesBroken * moneyMultiplier;
        moneyEarnedThisLevel = bonesBroken * moneyMultiplier;
    }

    void Start()
    {
        LoadScore();
    }

    public void LoadScore()
    {
        totalMoney = PlayerPrefs.GetFloat("_TotalMoney",0);
        totalBonesBroken = PlayerPrefs.GetFloat("_TotalBonesBroken",0);
        Debug.Log("Loaded score");
    }

}
