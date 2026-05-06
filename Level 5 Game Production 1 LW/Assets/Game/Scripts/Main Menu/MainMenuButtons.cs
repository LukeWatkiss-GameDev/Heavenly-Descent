using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/*
* This script will handle all of the main menu buttons
*/

public class MainMenuButtons : MonoBehaviour
{
    public Animator gateAnimator;
    public Animator bootAnimator;
    public Vector3 closeToGates_Anim;
    public GameObject mainPanel;
    public Image blackPanel;
    public float gateWaitTime;
    private AudioSource audioSource;
    public AudioClip walkingSFX;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        mainPanel.SetActive(true);
    }
    public void StartGameAnim()
    {
        mainPanel.SetActive(false);
        gateAnimator.SetTrigger("Open gates");
        StartCoroutine(GateAnim());
        
       
    }

    IEnumerator GateAnim()
    {
        // wait for gate open animation to finish
        yield return new WaitForSeconds(gateWaitTime);
        audioSource.PlayOneShot(walkingSFX);
        // move the camera towards the gate
        Camera.main.transform.DOMove(closeToGates_Anim,2f).OnComplete(()=> 
        // swing the boot at the camera
            StartCoroutine(SwingBoot())

        );
       
    }
    IEnumerator SwingBoot()
    {
        // swing the boot at the camera
        bootAnimator.gameObject.SetActive(true);
        bootAnimator.SetTrigger("Swing Boot");
        // wait for the boot animation to reach the player

        yield return new WaitForSeconds(.3f);
        audioSource.PlayOneShot(audioSource.clip);
        //darken screen 
        blackPanel.gameObject.SetActive(true);
        blackPanel.DOFade(1f,.1f);
        yield return new WaitForSeconds(.75f);
        // start the game (change scene)
        StartGame();
    }
    
    void StartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
