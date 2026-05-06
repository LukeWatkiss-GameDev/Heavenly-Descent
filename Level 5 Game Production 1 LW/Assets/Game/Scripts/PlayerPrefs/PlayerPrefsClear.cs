using UnityEngine;

/*
* The PlayerPrefsClear script clears all of the player prefs and loads new ones
*/

public class PlayerPrefsClear : MonoBehaviour
{
    // Start is called before the first frame update
    UpgradeManager upgradeManagerScript;
    ScoreManager scoreManagerScript;

    public bool clearPrefs;
    void Start()
    {
        upgradeManagerScript = GameObject.Find("Upgrade Manager").GetComponent<UpgradeManager>();
        scoreManagerScript = GameObject.Find("Score Manager").GetComponent<ScoreManager>();
        if(clearPrefs)
        {
            PlayerPrefs.DeleteAll();
        }
    }

    public void ClearPlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
        upgradeManagerScript.LoadUpgrades();
        scoreManagerScript.LoadScore();

    }

}
