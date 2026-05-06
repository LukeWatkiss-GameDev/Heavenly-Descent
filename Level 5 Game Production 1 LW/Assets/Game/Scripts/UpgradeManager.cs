using UnityEngine;

/*
* The Upgrade Manager holds all of the values related to upgrades to be used by other scripts 
* These values are loaded on start from player prefs
*/

public class UpgradeManager : MonoBehaviour
{
    [Header("Upgrade Default values")]
    public float timeBetweenBreak_default;
    public float boneStrength_default; // velocity, On impact, needed to break a bone
    public float boneBreakMulitplier_default;
    public float throwStrength_default;

    [Header("Upgrade values")]
    public float timeBetweenBreak_m;
    public float boneStrength_m; // velocity, On impact, needed to break a bone
    public float boneBreakMulitplier_m;
    public float throwStrength_m;

    [Header("Default costs for upgrades")]
    public float boneStrengthCost_default;
    public float breakMultiplierCost_default;
    public float throwStrenghtCost_default;

    [Header("Cost for next Upgrade")]

    public float boneStrengthCost;
    public float breakMultiplierCost;
    public float throwStrenghtCost;

    [Header("Shop Items")]
    public Color currentColour;
    public Material currentCharacterMaterial;
    public Mesh currentCharacterMesh;

    void Start()
    {
        LoadUpgrades();
    }

    public void LoadUpgrades()
    {
        timeBetweenBreak_m = PlayerPrefs.GetFloat("_TimeBetweenBreak",timeBetweenBreak_default);
        boneStrength_m = PlayerPrefs.GetFloat("_BoneStrength",boneStrength_default);
        boneBreakMulitplier_m = PlayerPrefs.GetFloat("_BreakMultiplier",boneBreakMulitplier_default);
        throwStrength_m = PlayerPrefs.GetFloat("_ThrowStrength",throwStrength_default);

        boneStrengthCost = PlayerPrefs.GetFloat("_BoneStrengthCost",boneStrengthCost_default);
        breakMultiplierCost = PlayerPrefs.GetFloat("_BreakMultiplierCost",breakMultiplierCost_default);
        throwStrenghtCost = PlayerPrefs.GetFloat("_ThrowStrenghtCost",throwStrenghtCost_default);

        Debug.Log("loaded Upgrades");
    }

}
