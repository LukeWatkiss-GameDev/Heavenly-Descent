using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OreMiner : MonoBehaviour
{
    public GameObject orePrefab;
    public Transform oreSpawnLocation;
    public float timeToMine;
    float timeSinceLastMine;
    int oreStoredInMiner;
    bool isEntranceBlocked;

    void Start()
    {
        StartCoroutine(SpawnOre());
    }

    void Update()
    {
        
    }
    //temp
    IEnumerator SpawnOre()
    {
        while(true)
        {

            GameObject clone = Instantiate(orePrefab,oreSpawnLocation.position,Quaternion.identity);
            yield return new WaitForSeconds(timeToMine);

        }
    }
}
