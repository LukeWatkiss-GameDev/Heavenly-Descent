using UnityEngine;

public class DepositBox : MonoBehaviour
{
    public int smeltedGreenOre;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Smelted Green Ore"))
        {
            smeltedGreenOre++;
            Destroy(other.gameObject);
        }
    }
}
