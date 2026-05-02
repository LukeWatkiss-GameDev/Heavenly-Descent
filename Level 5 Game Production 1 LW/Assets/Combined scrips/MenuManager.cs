using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// OLD SCRIPT - NOT IN USE 
public class MenuManager : MonoBehaviour
{
    private DragAndShoot dragAndShootScript;
    private BoneBreakManager boneBreakManagerScript;
    private UpgradeManager upgradeManagerScript;
    private ScoreManager scoreManagerScript;
    public TMP_Text totalMoneyText;

    
    void Start()
    {
        dragAndShootScript = GameObject.Find("Throwable Character").GetComponent<DragAndShoot>();
        boneBreakManagerScript = GameObject.Find("Bone Break Manager").GetComponent<BoneBreakManager>();
        upgradeManagerScript = GameObject.Find("Upgrade Manager").GetComponent<UpgradeManager>();
        scoreManagerScript = GameObject.Find("Score Manager").GetComponent<ScoreManager>();
        //CallAllUpgrades();
    }

    void Update()
    {
        totalMoneyText.SetText("Total Money = " + scoreManagerScript.totalMoney);
    }
    
    #region PrototypeButtons
    // these are only for the prototype and will be removed later
    public void RestartLevelButton()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);

    }
    public void ChangeSceneToBoneBreak()
    {
        SceneManager.LoadScene("bone break prototype");
        
    }
    public void ChangeSceneToFactory()
    {
        SceneManager.LoadScene("Factory");
    }

    #endregion

    #region UpgradeButtons

    // Some of this is temperary and will need to be changed
    public int tempValue;
    public void UpgradeThrowStrenght()
    {
        upgradeManagerScript.throwStrength_m += tempValue;
        dragAndShootScript.UpdateMultiplier(); // TEMP??
        boneBreakManagerScript.UpdateUpgradedValues(); // TEMP??
    }
    public void UpgradeBoneStrenght()
    {
        if(upgradeManagerScript.boneStrength_m > 0)
        {
            upgradeManagerScript.boneStrength_m -= tempValue;
            boneBreakManagerScript.UpdateUpgradedValues(); // TEMP??
        }
    }
    public void UpgradeBreakMulitplier()
    {
        upgradeManagerScript.boneBreakMulitplier_m += tempValue;
        boneBreakManagerScript.UpdateUpgradedValues(); // TEMP??
    }

    void CallAllUpgrades()
    {
        UpgradeBoneStrenght();
        UpgradeThrowStrenght();
        UpgradeBreakMulitplier();
    }

    #endregion
}
