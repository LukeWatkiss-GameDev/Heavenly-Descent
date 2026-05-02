using TMPro;
using UnityEngine;
using UnityEngine.UI;

/*
* The AchivementDisplay script handles the acheivement popup when an achievement is earned
*/

public class AchievementDisplay : MonoBehaviour
{
    public GameObject achievementUIPrefab;
    public Transform achievementUIParent;

    public void DisplayAchievement(Achievement achievement)
    {
        GameObject achievementUI = Instantiate(achievementUIPrefab,achievementUIParent);
        achievementUI.transform.Find("Title").GetComponent<TMP_Text>().SetText(achievement.title);
        achievementUI.transform.Find("Description").GetComponent<TMP_Text>().SetText(achievement.description);
        achievementUI.transform.Find("Image").GetComponent<Image>().sprite = achievement.achievementImage;

        Destroy(achievementUI,4f);
    }
}
