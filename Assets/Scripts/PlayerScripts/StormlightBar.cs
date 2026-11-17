using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class StormlightBar : MonoBehaviour
{
    public Slider stormlightBar;
    public Surgebinding storm;

    private void Start()
    {
        storm = GameObject.FindGameObjectWithTag("Player").GetComponent<Surgebinding>();
        stormlightBar = GetComponentInChildren<Slider>();
        stormlightBar.maxValue = storm.StormlightMax;
        stormlightBar.minValue = storm.StormlightMin;
        stormlightBar.value = storm.StormlightMax;

        storm.StormlightCurrent = storm.StormlightMax;
    }

    private void Update()
    {
        stormlightBar.value = storm.StormlightCurrent;
    }
    public void TakeStormlight(float stormlight)
    {
        if (storm.StormlightCurrent > storm.StormlightMin)
        {
            stormlightBar.value -= stormlight;
            storm.StormlightCurrent -= stormlight;
        }
    }

    public void playerKillStart()
    {
        Debug.Log("gvfbsdvbhi");
        //anim.SetBool("isDead", true);
        //FindFirstObjectByType<PlayerMovement>().canMove = false;
        //FindFirstObjectByType<PlayerMovement>().speed = 0;
    }
    public void playerKillEnd()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
        //anim.SetBool("isDead", true);
    }

    public void GiveStormlight(float stormlight)
    {
        if (storm.StormlightCurrent < storm.StormlightMax)
        {
            stormlightBar.value += stormlight;
            storm.StormlightCurrent += stormlight;
        }
    }
}
