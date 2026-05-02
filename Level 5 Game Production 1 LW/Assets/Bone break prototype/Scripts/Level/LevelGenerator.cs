using System.Collections.Generic;
using UnityEngine;

/*
* The LevelGenerator script handles all of the level generation
*/

public class LevelGenerator : MonoBehaviour
{
    UpgradeManager upgradeManagerScript;

    [Header("Prefabs")]
    public GameObject startingStepsPrefab;
    public GameObject[] stepPrefabs;
    public Color stairsColour;
    
    [Header("Other")]
    private List<GameObject> spawnedSteps = new List<GameObject>();
    private Transform nextSpawnPos;

    public float distanceToSpawnSteps;// minimum distance from the last steps to spawn new steps
    public int spawnedStepsBeforeDelete;
    public GameObject playerHips;

    void Awake()
    {
        upgradeManagerScript = GameObject.Find("Upgrade Manager").GetComponent<UpgradeManager>();
        stairsColour = upgradeManagerScript.currentColour;
        GameObject stepsStart = Instantiate(startingStepsPrefab,new Vector3(-4,0,0),Quaternion.identity);

        stepsStart.GetComponent<StairsColour>().materialColour = stairsColour;
        nextSpawnPos = stepsStart.transform.Find("Spawn Pos");

    }

    void Start()
    {
        

        for (int i = 0; i < 3; i++)
        {
            SpawnNextSteps();
        }

        
    }


    void Update()
    {
        stairsColour = upgradeManagerScript.currentColour;

        // Checks if the player is a certain distance from the last step, if so spawn another
        if(Vector3.Distance(playerHips.transform.position,nextSpawnPos.position) < distanceToSpawnSteps) 
        {
            SpawnNextSteps();
        }
        // Starts to delete steps when the amount of spawned steps = spawnedStepsBeforeDelete
        if(spawnedSteps.Count >= spawnedStepsBeforeDelete)
        {
            DeletePrevSteps();
        }
    }

    void SpawnNextSteps()
    {
        // spawns a new step prefab and adds it to a list
        // also grabs the next spawn position from the spawned prefab
        GameObject clone = Instantiate(stepPrefabs[Random.Range(0,stepPrefabs.Length)],nextSpawnPos.position,Quaternion.identity);

        clone.GetComponent<StairsColour>().materialColour = stairsColour;
        nextSpawnPos = clone.transform.Find("Spawn Pos");
        spawnedSteps.Add(clone);
    }

    // delete old steps to save on performace
    void DeletePrevSteps()
    {
        Destroy(spawnedSteps[0]);
        spawnedSteps.Remove(spawnedSteps[0]);
        
    }
}
