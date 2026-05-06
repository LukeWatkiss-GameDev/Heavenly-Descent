using System.Collections;
using UnityEngine;

public class DragAndShoot : MonoBehaviour
{
    // references
    private UIManager uIManagerScript;
    private AchievementManager achievementManagerScript;
    private UpgradeManager upgradeManagerScript;
    public RagdollController ragdollControllerScript;
    //
    public CameraFollow camFollowScript;
    private Vector3 mouseDownPos;
    private Vector3 mouseReleasePos;

    public Rigidbody rb;
    public float forceMultiplier;
    public float maxForce;
    public Animator bootAnim;
    private AudioSource audioSource;

    [HideInInspector] public bool isShoot;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        achievementManagerScript = GameObject.Find("Achievement Manager").GetComponent<AchievementManager>();
        upgradeManagerScript = GameObject.Find("Upgrade Manager").GetComponent<UpgradeManager>();
        uIManagerScript = GameObject.Find("Menu manager").GetComponent<UIManager>();
    }
    void Start()
    {
        bootAnim = GameObject.FindWithTag("Boot").GetComponent<Animator>();
        UpdateMultiplier();
    }

    void OnMouseDown()
    {
        mouseDownPos = Input.mousePosition;
    }

    void OnMouseUp()
    {
        mouseReleasePos = Input.mousePosition;
        // clamp the difference between these 2 values to stop the ability to drag the mouse off the screen for extra force
        // only allow throwing the character if the shop is closed
        if(!uIManagerScript.shopOpen)
        {
            StartCoroutine(StartShoot(Vector3.ClampMagnitude(mouseDownPos - mouseReleasePos,maxForce) * -1) );

        }
    }

    IEnumerator StartShoot(Vector3 force)
    {
        // start the boot animation then wait for the boot to collider with the player
        bootAnim.SetTrigger("Swing");
        yield return new WaitForSeconds(.2f);
        // play boot kick audio
        audioSource.Play();
        if(!isShoot)
        {
            // Enable the characters ragdoll
            if(!ragdollControllerScript.allRagdollsOn)
            {
                ragdollControllerScript.TurnOnRagDoll();
            }
            if(force.x < 0)
            {
                achievementManagerScript.UnlockAchievement("Wrong way");
                force.x = 50;
            }
            rb.AddForce(force * forceMultiplier);
            isShoot = true;
            // tell the camera to start following the player
            camFollowScript.camFollow = true; 
        }
    }
    

    public void UpdateMultiplier()
    { 
        forceMultiplier = upgradeManagerScript.throwStrength_m;
    }

}
