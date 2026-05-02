using UnityEngine;

/*
* The Save Script handles all of the saving to player prefs when the game is closed
*/

public class Save : MonoBehaviour
{
    UpgradeManager upgradeManagerScript;
    ScoreManager scoreManagerScript;

    void Start()
    {
        upgradeManagerScript = GameObject.Find("Upgrade Manager").GetComponent<UpgradeManager>();
        scoreManagerScript = GameObject.Find("Score Manager").GetComponent<ScoreManager>();
    }
    void OnApplicationQuit()
    {
        SaveGame();

    }

    void SaveGame()
    {
        // save upgrades
        PlayerPrefs.SetFloat("_TimeBetweenBreak", upgradeManagerScript.timeBetweenBreak_m);
        PlayerPrefs.SetFloat("_BoneStrength",upgradeManagerScript.boneStrength_m);
        PlayerPrefs.SetFloat("_BreakMultiplier",upgradeManagerScript.boneBreakMulitplier_m);
        PlayerPrefs.SetFloat("_ThrowStrength",upgradeManagerScript.throwStrength_m);
        
        // save cost
        PlayerPrefs.SetFloat("_BoneStrengthCost",upgradeManagerScript.boneStrengthCost);
        PlayerPrefs.SetFloat("_BreakMultiplierCost",upgradeManagerScript.breakMultiplierCost);
        PlayerPrefs.SetFloat("_ThrowStrenghtCost",upgradeManagerScript.throwStrenghtCost);
        
        // save Money and bones broken
        PlayerPrefs.SetFloat("_TotalMoney",scoreManagerScript.totalMoney);
        PlayerPrefs.SetFloat("_TotalBonesBroken",scoreManagerScript.totalBonesBroken);
        Debug.Log("Saved");
    }



    
}
