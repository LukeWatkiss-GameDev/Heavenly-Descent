using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


/*
* The Menu Manager handles all things to do with UI elements such as buttons and text 
* also applies upgrade when one is purchased
*/
public class UIManager : MonoBehaviour
{
    AchievementManager achievementManagerScript;
    private DragAndShoot dragAndShootScript;
    private UpgradeManager upgradeManagerScript;
    private BoneBreakManager boneBreakManagerScript;
    private ScoreManager scoreManagerScript;
    public AudioSource shopAudioSource;

    [Header("Upgrades")]
    public float boneStrengthUpAmount;
    public float minBoneStrength;
    public float breakMultiplierUpAmount;
    public float maxMultiplier;
    public float throwStrengthUpAmount;
    public float maxThrowStrength;
    public GameObject[] upgradeButtons;
    public GameObject upgradePanel;
    public Color maxUpgradesColour;
    public bool elementsDown = false;

    [Header("Text")]
    public TMP_Text bonesBrokenText;
    public GameObject bonesBrokenPanel;
    public TMP_Text totalMoneyText;
    public TMP_Text totalMoneyText_shop;

    [Header("Upgrade Text - Upgrade amount")]
    public TMP_Text boneStrenghtAmount_text;
    public TMP_Text breakMultiplierAmount_text;
    public TMP_Text throwStrengthAmount_text;

    [Header("Upgrade Text - Cost")]
    public TMP_Text boneStrengthCost_text;
    public TMP_Text breakMultiplierCost_text;
    public TMP_Text throwStrengthCost_text;

    [Header("End of level")]
    public GameObject endOfLevelPanel;
    public TMP_Text bonesBrokenText_end;
    public TMP_Text moneyEarned_end;
    public TMP_Text totalMoney_end;

    [Header("Pause Menu")]

    public GameObject pausePanel;
    public bool isPaused;

    [Header("Shop Menu")]
    public GameObject shopPanel;
    public bool shopOpen;

    void Start()
    {
        GetReferences();
        CheckForMaxUpgrades();
        UpdateUpgradeValues();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape) && !shopOpen)
        {
            if(!isPaused)
            {
                pausePanel.SetActive(true);
                isPaused = true;
                Time.timeScale = 0f;
            }
        }


        MoveButtonsDown();
        totalMoneyText.SetText("$ " + scoreManagerScript.totalMoney.ToString());
        totalMoneyText_shop.SetText("Total Money: $ " + scoreManagerScript.totalMoney.ToString());

        // Check if the upgrade value is not the max/min that it can be
        if(upgradeManagerScript.boneStrength_m > minBoneStrength)
        {
            //check if the player has enough money for the upgrade 
            //if set the button to interactable else set the button to non interactable
            if(scoreManagerScript.totalMoney < upgradeManagerScript.boneStrengthCost)
            {
                ChangeInteractable(0,false);
            }
            else if(scoreManagerScript.totalMoney >= upgradeManagerScript.boneStrengthCost)
            {
                ChangeInteractable(0,true);
            }

        }
        
        if(upgradeManagerScript.boneBreakMulitplier_m < maxMultiplier)
        {
            if(scoreManagerScript.totalMoney < upgradeManagerScript.breakMultiplierCost)
            {
                ChangeInteractable(1,false);
            }
            else if(scoreManagerScript.totalMoney >= upgradeManagerScript.breakMultiplierCost)
            {
                ChangeInteractable(1,true);
            }
        }

        if(upgradeManagerScript.throwStrength_m < maxThrowStrength)
        {
            if(scoreManagerScript.totalMoney < upgradeManagerScript.throwStrenghtCost)
            {
                ChangeInteractable(2,false);
            }
            else if(scoreManagerScript.totalMoney >= upgradeManagerScript.throwStrenghtCost)
            {
                ChangeInteractable(2,true);
            }
        }

        if(boneBreakManagerScript.levelEnded)
        {
            SetEndOfLevelText();
            endOfLevelPanel.SetActive(true);
        }

    }

    void ChangeInteractable(int index, bool interactable)
    {
        upgradeButtons[index].GetComponentInChildren<Button>().interactable = interactable;
    }

    #region Upgrade Buttons
    public void UpgradeBoneStrenght() // bone strength upgrade fuction
    {
        
        if(scoreManagerScript.totalMoney >= upgradeManagerScript.boneStrengthCost)
        {
            scoreManagerScript.totalMoney -= upgradeManagerScript.boneStrengthCost;
            upgradeManagerScript.boneStrength_m += boneStrengthUpAmount;
            upgradeManagerScript.boneStrengthCost = Mathf.FloorToInt(upgradeManagerScript.boneStrengthCost * 1.5f);
            // play purchased audio
            shopAudioSource.PlayOneShot(shopAudioSource.clip);

            // if the upgrade value is the same as the min value set the button text and colour to MAX
            if(upgradeManagerScript.boneStrength_m <= minBoneStrength)
            {
                Debug.Log("Max bone strength upgrades");
                achievementManagerScript.UnlockAchievement("Min bone Strength");
                MaxUpgradesColour(0);

            }
        }
        UpdateUpgradeValues();
    }

    public void UpgradeBreakMulitplier() // break mulitplier upgrade fuction
    {
        
        if(scoreManagerScript.totalMoney >= upgradeManagerScript.breakMultiplierCost)
        {
            scoreManagerScript.totalMoney -= upgradeManagerScript.breakMultiplierCost;
            upgradeManagerScript.boneBreakMulitplier_m += breakMultiplierUpAmount;
            upgradeManagerScript.breakMultiplierCost = Mathf.FloorToInt(upgradeManagerScript.breakMultiplierCost * 1.25f);
            // play purchased audio
            shopAudioSource.PlayOneShot(shopAudioSource.clip);

            // if the upgrade value is the same as the max value set the button text and colour to MAX
            if(upgradeManagerScript.boneBreakMulitplier_m >= maxMultiplier)
            {
                Debug.Log("Max mulitplier upgrades");
                achievementManagerScript.UnlockAchievement("Max break multiplier");
                MaxUpgradesColour(1);

            }
        }
        UpdateUpgradeValues();
    }

    public void UpgradeThrowStrenght() // throw strenght upgrade fuction
    {
        

        if(scoreManagerScript.totalMoney >= upgradeManagerScript.throwStrenghtCost)
        {
            scoreManagerScript.totalMoney -= upgradeManagerScript.throwStrenghtCost;
            upgradeManagerScript.throwStrength_m += throwStrengthUpAmount;
            upgradeManagerScript.throwStrenghtCost = Mathf.FloorToInt(upgradeManagerScript.throwStrenghtCost * 1.25f);
            // play purchased audio
            shopAudioSource.PlayOneShot(shopAudioSource.clip);
            
            // if the upgrade value is the same as the max value set the button text and colour to MAX
            if(upgradeManagerScript.throwStrength_m >= maxThrowStrength)
            {
                Debug.Log("Max throw strength upgrades");
                achievementManagerScript.UnlockAchievement("Max throw strenght");
                MaxUpgradesColour(2);
            }
        }
        UpdateUpgradeValues();
    }

    void MoveButtonsDown()
    {
        // if the level has started and the elements are not down call slide down on each button
        if(boneBreakManagerScript.checkStarted && !elementsDown)
        {
            elementsDown = true;
            upgradePanel.GetComponent<SlideUpgrades>().SlideDown();
            bonesBrokenPanel.GetComponent<SlideUpgrades>().SlideDownBonesBroken();
        }

    }

    void MaxUpgradesColour(int index)
    {
        //change the colour to the max upgrade colour
        var currentColour = upgradeButtons[index].GetComponentInChildren<Button>().colors;
        currentColour.disabledColor = maxUpgradesColour;
        upgradeButtons[index].GetComponentInChildren<Button>().colors = currentColour;

        upgradeButtons[index].GetComponentInChildren<Button>().interactable = false;
    }

    void CheckForMaxUpgrades()
    {
        // Check if any of the upgrades are at the max upgrade value
        // stops the ability to upgrade past max after reload
        if(upgradeManagerScript.boneStrength_m <= minBoneStrength)
        {
            Debug.Log("Max bone strength upgrades");

            MaxUpgradesColour(0);
        }

        if(upgradeManagerScript.boneBreakMulitplier_m >= maxMultiplier)
        {
            Debug.Log("Max mulitplier upgrades");

            MaxUpgradesColour(1);

        }

        if(upgradeManagerScript.throwStrength_m >= maxThrowStrength)
        {
            Debug.Log("Max throw strength upgrades");
            MaxUpgradesColour(2);
        }
    }

    #endregion
    public void UpdateUpgradeValues()
    {
        boneStrenghtAmount_text.SetText(upgradeManagerScript.boneStrength_m.ToString());
        breakMultiplierAmount_text.SetText(upgradeManagerScript.boneBreakMulitplier_m.ToString());
        throwStrengthAmount_text.SetText(upgradeManagerScript.throwStrength_m.ToString());

        // if the upgrade value is the same as the min value set the button text and colour to MAX
        if(upgradeManagerScript.boneStrength_m <= minBoneStrength)
        {
            boneStrengthCost_text.SetText("MAX");
        }
        else
        {
            boneStrengthCost_text.SetText("$ " + upgradeManagerScript.boneStrengthCost.ToString());
        }
        // if the upgrade value is the same as the max value set the button text and colour to MAX
        if(upgradeManagerScript.boneBreakMulitplier_m >= maxMultiplier)
        {
            breakMultiplierCost_text.SetText("MAX");
        }
        else
        {
            breakMultiplierCost_text.SetText("$ " + upgradeManagerScript.breakMultiplierCost.ToString());
        }
        // if the upgrade value is the same as the max value set the button text and colour to MAX
        if(upgradeManagerScript.throwStrength_m >= maxThrowStrength)
        {
            throwStrengthCost_text.SetText("MAX");
        }
        else
        {
            throwStrengthCost_text.SetText("$ " + upgradeManagerScript.throwStrenghtCost.ToString());

        }

        boneBreakManagerScript.UpdateUpgradedValues();
        dragAndShootScript.UpdateMultiplier();
        
    }

    void SetEndOfLevelText()
    {
        bonesBrokenText_end.SetText("Bones Broken : " + boneBreakManagerScript.bonesBroken);
        moneyEarned_end.SetText("Money Earned : $ " + scoreManagerScript.moneyEarnedThisLevel);
        totalMoney_end.SetText("Total Money : $ " + scoreManagerScript.totalMoney);
    }

    #region Other buttons                                                                                                                                                                                     
    public void RestartLevelButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex -1);
    }
    public void ContinueLevel()
    {
        isPaused = false;
        Time.timeScale = 1f;
    }
    public void OpenShop()
    {
        shopOpen = true;
        shopPanel.SetActive(true);
    }
    public void ExitShop()
    {
        shopOpen = false;
    }
    #endregion
    private void GetReferences()
    {
        shopAudioSource = GameObject.Find("Shop Manager").GetComponent<AudioSource>();
        achievementManagerScript = GameObject.Find("Achievement Manager").GetComponent<AchievementManager>();
        dragAndShootScript = GameObject.Find("Throwable Character").GetComponent<DragAndShoot>();
        boneBreakManagerScript = GameObject.Find("Bone Break Manager").GetComponent<BoneBreakManager>();
        scoreManagerScript = GameObject.Find("Score Manager").GetComponent<ScoreManager>();
        upgradeManagerScript = GameObject.Find("Upgrade Manager").GetComponent<UpgradeManager>();
        
    }
}
