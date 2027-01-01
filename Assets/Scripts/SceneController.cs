using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Manages scene transitions (StartMenu -> startCutscene, ship <-> outside teleporter,
// and respawn to ship).

public class SceneController : MonoBehaviour
{
    string currentScene;
    public GameObject spawnpoint;
    private Transform player;
    private GameObject[] toHide;

    string shipObjs = "Ship Obj Parent";
    string outsideObjs = "Outside Obj Parent";

    public void Start()
    {
        currentScene = SceneManager.GetActiveScene().name;

        // ensure correct objects are displayed for the current scene
        if (currentScene == "newShipEnv")
        {

            ShowObjects(true, shipObjs);
            ShowObjects(false, outsideObjs);

        }
        else if (currentScene == "OutsideEnv")
        {

            ShowObjects(false, shipObjs);
            ShowObjects(true, outsideObjs);
           
        }
    }

    /// <summary>
    /// Triggered by the Start Menu button: loads the opening cutscene scene,
    /// which plays the narrative introduction before entering the ship.
    /// </summary>
    public void onStartButton()
    {
        SceneManager.LoadScene("startCutscene");
    }

    // when player enters teleporter 
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {

            // grab component to temporarily disable to allow teleportation
            CharacterController cc = other.GetComponent<CharacterController>();
            cc.enabled = false;

            player = other.transform;
            player.position = spawnpoint.transform.position;

            cc.enabled = true; // re-enable for correct movement 

            if (currentScene == "newShipEnv")
            {
                SceneManager.LoadScene(3);
            }
            else if(currentScene == "OutsideEnv")
            {
                SceneManager.LoadScene(2);
            }

        }
    }

    // change scene to ship environemnt - used for respawn in PlayerDeath script
    public void LoadShip()
    {
        SceneManager.LoadScene(2);
        ShowObjects(true, shipObjs);
        ShowObjects(false, outsideObjs);
    }

    // hide/unhide objects in scene
    private void ShowObjects(bool setTo, string tag) 
    {
        // deactivate child objects so parent is always active and can be found
        toHide = GameObject.FindGameObjectsWithTag(tag);
        foreach (GameObject obj in toHide)
        {
            foreach (Transform child in obj.transform)
            {
                if (child != null)
                {
                    child.gameObject.SetActive(setTo);
                }
            }
        }
    }

}
