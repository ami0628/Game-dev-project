using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class SceneController : MonoBehaviour
{
    string currentScene;
    public GameObject spawnpoint;
    private Transform player;
    private GameObject[] toHide;
    public void Start()
    {
        currentScene = SceneManager.GetActiveScene().name;
    }
    public void onStartButton()
    {
        SceneManager.LoadScene(2);
    }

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

            if (currentScene == "ShipEnv")
            {
                LoadOutside();
            }
            else if(currentScene == "OutsideEnv")
            {
                LoadShip();
            }

        }
    }
    
    // change scene to outside environment
    public void LoadOutside()
    {
        SceneManager.LoadScene(3);
        HideObjects(false);

    }

    // change scene to ship environemnt
    public void LoadShip()
    {
        SceneManager.LoadScene(2);
        HideObjects(true);
    }

    // hide/unhide O2 tanks in scene
    private void HideObjects(bool setTo) 
    {
        // deactivate child objects to parent is always active and can be found
        toHide = GameObject.FindGameObjectsWithTag("Parents");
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
