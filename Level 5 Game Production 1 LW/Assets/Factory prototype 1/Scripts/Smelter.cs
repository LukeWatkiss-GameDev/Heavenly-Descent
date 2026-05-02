using UnityEngine;

public class Smelter : MonoBehaviour
{
    [Header("Raw Ore")]
    public int oreInSmelter;
    public float timeToSmelt;
    public float lastSmeltTime;

    [Header("Smelted Ore")]
    public GameObject smeltedOrePrefab;
    public Transform dropPosition;
    public int smeltedOre;
    public float timeToDrop;
    public float lastDropTime;



    void Start()
    {
        
    }

    void Update()
    {
        lastSmeltTime += Time.deltaTime;
        lastDropTime += Time.deltaTime;
        if(oreInSmelter > 0)
        {
            SmeltOre();
        }

        if(smeltedOre > 0)
        {
            DropSmeltedOre();
        }
    }

    void SmeltOre()
    {
        if(lastSmeltTime > timeToSmelt)
        {
            oreInSmelter--;
            smeltedOre++;
            lastSmeltTime = 0;
        }
    }

    void DropSmeltedOre()
    {
        
        if(lastDropTime > timeToDrop)
        {
            smeltedOre--;
            GameObject clone = Instantiate(smeltedOrePrefab,dropPosition.position,Quaternion.identity);
            lastDropTime = 0;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        oreInSmelter++;
        Destroy(other.gameObject);
    }
}
