using System.Collections.Generic;
using UnityEngine;

/*
* The StairsColour script gets and sets the colour of the starts 
*/

public class StairsColour : MonoBehaviour
{
    LevelGenerator levelGeneratorScript;
    public List<Material> materials = new List<Material>();
    public Color materialColour;
    // Start is called before the first frame update
    void Start()
    {
        levelGeneratorScript = GameObject.Find("Level Generator").GetComponent<LevelGenerator>();
        ApplyColour();
    }


    // Update is called once per frame
    void Update()
    {
        if(levelGeneratorScript.stairsColour != materialColour)
        {
            materialColour = levelGeneratorScript.stairsColour;
            ApplyColour();
        }
    }

    void ApplyColour()
    {
        foreach (Transform child in transform)
        {
            if(child.CompareTag("Floor"))
            {
                materials.Add(child.GetComponent<MeshRenderer>().material);
            }
        }

        foreach (var item in materials)
        {
            item.SetColor("_BaseColor",materialColour);
        }
    }
}
