using System;
using UnityEngine;

public class Menu : MonoBehaviour
{
    public DepositBox depositBoxScript;
    bool smelter1Unlocked;
    public Animator smelter1Anim;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UnlockSmelter()
    {
        if(depositBoxScript.smeltedGreenOre >= 10 && !smelter1Unlocked)
        {
            depositBoxScript.smeltedGreenOre -= 10;
            smelter1Unlocked = true;
            smelter1Anim.SetBool("Splitter active",true);
        }
    }
}
