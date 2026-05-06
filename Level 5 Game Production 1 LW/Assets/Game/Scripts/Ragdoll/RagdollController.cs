using UnityEngine;

public class RagdollController : MonoBehaviour
{
    public RagdollOnOff[] ragdollScripts;
    public bool allRagdollsOn;
    // Start is called before the first frame update
    void Start()
    {
        ragdollScripts = GetComponentsInChildren<RagdollOnOff>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TurnOnRagDoll()
    {
        allRagdollsOn = false;
        foreach (var script in ragdollScripts)
        {
            script.RagdollOn();
        }
        allRagdollsOn = true;
    }
}
