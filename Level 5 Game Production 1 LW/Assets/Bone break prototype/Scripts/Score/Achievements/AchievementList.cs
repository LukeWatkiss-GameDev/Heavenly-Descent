using UnityEngine;

/*
* The AchievementList script holds a list of acheivements inside of a scriptable object
*/

[CreateAssetMenu(fileName = "Achievement", menuName = "ScriptableObjects/AchievementOBJ")]
public class AchievementList : ScriptableObject
{
    public Achievement[] achievements;
}

[System.Serializable]
public class Achievement
{
    public string achievementID;
    public string title;
    public string description;
    public Sprite achievementImage;
}

