using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class BoneBreakManager : MonoBehaviour
{
    AchievementManager achievementManagerScript;
    private ScoreManager scoreManagerScript;
    private DragAndShoot dragAndShootScript;
    public int bonesBroken;
    public TMP_Text bonesBrokenText;
    public BoneBreakCalculator[] breakCalculatorScripts;

    [Header("Bone Variables")]
    public Rigidbody characterHips;
    public bool levelEnded = false;
    public bool checkStarted = false;
    [Header("Camera Shake Settings")]
    public bool CameraShakeOn = false;
    public float cameraShakeCooldown;
    public float cameraShakeDuration;
    
    private AudioSource audioSource;



    void Start()
    {
        GetReferences();
    }


    void Update()
    {
        bonesBrokenText.SetText("Bones broken : " + bonesBroken);
        //check if the player has thrown the character if so start the coroutine
        if(!checkStarted && dragAndShootScript.isShoot) 
        {
            StartCoroutine(CheckIfLevelShouldEnd());
            checkStarted = true;
        }
        
    }

    IEnumerator CheckIfLevelShouldEnd()
    {
        yield return new WaitForSeconds(1f); // this is here to avoid the level ending as soon as the player is thrown

        while(!levelEnded)
        {
            // Check to see if the character has stoped moving
            if(characterHips.velocity.sqrMagnitude <= 0.1f && !levelEnded) 
            {
                // level has ended
                Debug.Log("Level ended");
                levelEnded = true;
                scoreManagerScript.CalculateMoneyToAdd(bonesBroken);
                

            }
            yield return new WaitForEndOfFrame();
        }

        CheckForAchievements();
    }

    public IEnumerator CameraShake(float shakeStrength)
    {
        // this is called when the player hits the floor
        // this checks if the camera is already shaking so it doesn't apply the shake twice
        
        yield return null;
        if(CameraShakeOn) 
        {
            yield break;
        }
        else if(!CameraShakeOn)
        {
            CameraShakeOn = true;
            ShakeCamera(shakeStrength);
        }
        // wait for a set amount of seconds before allowing the camera to shake again
        yield return new WaitForSeconds(cameraShakeCooldown);
        CameraShakeOn = false; 
    }

    void ShakeCamera(float shakeStrength)
    {
        // apply a shake to the main camera
        Camera.main.DOShakePosition(cameraShakeDuration,shakeStrength);
    }

    public void PlayBreakSFX()
    {
        audioSource.pitch = Random.Range(1f,1.5f);
        audioSource.PlayOneShot(audioSource.clip);
    }
    
    public void UpdateUpgradedValues()
    {
        foreach (var item in breakCalculatorScripts)
        {
            item.SetUpgradeVariables();
        }    
    }

    void GetReferences()
    {
        audioSource = GetComponent<AudioSource>();
        achievementManagerScript = GameObject.Find("Achievement Manager").GetComponent<AchievementManager>();
        dragAndShootScript = GameObject.Find("Throwable Character").GetComponentInParent<DragAndShoot>();
        breakCalculatorScripts = GameObject.Find("Throwable Character").GetComponentsInChildren<BoneBreakCalculator>();
        scoreManagerScript = GameObject.Find("Score Manager").GetComponent<ScoreManager>();
        bonesBrokenText = GameObject.Find("Bones broken text").GetComponent<TMP_Text>();
    }

    void CheckForAchievements()
    {

        if(levelEnded && scoreManagerScript.totalBonesBroken >= 100)
        {
            achievementManagerScript.UnlockAchievement("100 breaks");
        }

        if(bonesBroken == 206)
        {
            achievementManagerScript.UnlockAchievement("206 breaks");
        }

        if(bonesBroken > 206)
        {
            achievementManagerScript.UnlockAchievement("> 206 breaks");
        }
    }
}
