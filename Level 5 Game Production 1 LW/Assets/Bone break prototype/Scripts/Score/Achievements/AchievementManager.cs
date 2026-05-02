using System.Collections.Generic;
using UnityEngine;

public class AchievementManager : MonoBehaviour
{
    public AchievementDisplay achievementDisplay;
    public AchievementList achievementList;

    private void Start()
    {
        achievementList = Resources.Load<AchievementList>("AchievementList");
        LoadAchievements();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F))
        {
            UnlockAchievement("F");
        }
    }

    public void UnlockAchievement(string ID)
    {
        foreach (var achievement in achievementList.achievements)
        {
            if(achievement.achievementID == ID)
            {
                if(PlayerPrefs.GetInt(achievement.achievementID,0) == 1)
                {
                    //achivement already unlocked
                    Debug.Log("Achievement " + ID + " already Unlocked");
                }
                else
                {
                    achievementDisplay.DisplayAchievement(achievement);
                    SaveAchievement(ID);
                    Debug.Log("Achievement " + ID + " Unlocked");

                }
            }
        }
    }

    private void SaveAchievement(string ID)
    {
        PlayerPrefs.SetInt(ID,1);
    }

    private void LoadAchievements()
    {
        foreach (var achievement in achievementList.achievements)
        {
            if(PlayerPrefs.GetInt(achievement.achievementID,0) == 1)
            {
                //achivement already unlocked
            }
        }
    }

}
