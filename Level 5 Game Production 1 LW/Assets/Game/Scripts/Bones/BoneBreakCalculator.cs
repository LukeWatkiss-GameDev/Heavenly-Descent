using UnityEngine;

public class BoneBreakCalculator : MonoBehaviour
{

    private BoneBreakManager boneBreakManagerScript;
    private UpgradeManager upgradeManagerScript;
    private DragAndShoot dragAndShootScript;
    private Rigidbody rb;
    public ParticleSystem boneParticleSystem;
    

    // cool down between breaks to manage amount of bones broken - This can be changed later with upgrades maybe
    public float timeBetweenBreaks;
    public float lastBreakTime;
    public float boneStrength; // velocity, On impact, needed to break a bone
    public float boneBreakMulitplier;
    
    void Start()
    {
        GrabReferences();
        SetUpgradeVariables();
    }

    void Update()
    {
        lastBreakTime += Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if(dragAndShootScript.isShoot && lastBreakTime > timeBetweenBreaks)
        {
            if(other.CompareTag("Floor"))
            {
                if(rb.velocity.magnitude > boneStrength)
                {
                    // amount of bones broken depends on the velocity of the impact
                    boneBreakManagerScript.bonesBroken += Mathf.FloorToInt(rb.velocity.magnitude / Random.Range(1,3) * boneBreakMulitplier); 
                    lastBreakTime = 0;
                    // activate the particle system and sound effect
                    boneParticleSystem.Play();
                    boneBreakManagerScript.PlayBreakSFX();
                }

                // only apply camera shake if the level has not ended
                if(!boneBreakManagerScript.levelEnded)
                {
                    // pass through a strenght for the camera shake based on the velocity of the impact
                    StartCoroutine(boneBreakManagerScript.CameraShake(Mathf.FloorToInt(rb.velocity.magnitude) / 30f));

                }
            }
            
        }
    }


    void GrabReferences()
    {
        rb = GetComponent<Rigidbody>();
        boneBreakManagerScript = GameObject.Find("Bone Break Manager").GetComponent<BoneBreakManager>();
        upgradeManagerScript = GameObject.Find("Upgrade Manager").GetComponent<UpgradeManager>();
        dragAndShootScript = GetComponentInParent<DragAndShoot>();
    }


    public void SetUpgradeVariables()
    {
        boneStrength = upgradeManagerScript.boneStrength_m;
        timeBetweenBreaks = upgradeManagerScript.timeBetweenBreak_m;
        boneBreakMulitplier = upgradeManagerScript.boneBreakMulitplier_m;
    }
}
