using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


// added to player GameObject
public class PlayerO2 : MonoBehaviour
{
    // components to control O2 UI
    private GameObject oxygenBar;
    private HealthBar oxygenScript;

    // capacities of O2 
    public float currentCapacity;
    public float totalCapacity;
    public float miniIncrease;

    // script reference
    private PlayerDeath playerScript;

    // timer to accurately decrement oxygen each second
    private float timer;

    private GameObject tank;
    private bool playerNearby;
    public TextMeshProUGUI pickupText;

    void Start()
    {

        oxygenBar = GameObject.FindGameObjectWithTag("Oxygen Bar");
        playerScript = GetComponent<PlayerDeath>();
        oxygenScript = oxygenBar.GetComponent<HealthBar>();


        // setting default oxygen capacity
        // capacity represents seconds of usage
        totalCapacity = currentCapacity = timer = 30;
        currentCapacity = totalCapacity;
        miniIncrease = 15;

        // initialise UI bar - starts full
        oxygenScript.SetMaxHealth(totalCapacity);

        playerNearby = false;


    }

    void Update()
    {

        if (playerScript.currentScene == "OutsideEnv")
        {
            // sets O2 flag to false so playerScript runs method to respawn player
            if (currentCapacity == 0)
            {

                playerScript.hasOxygen = false;

            }


            // decrease oxygen level every second
            timer += Time.deltaTime;
            if (timer > 1f)
            {
                currentCapacity--;
                oxygenScript.SetHealth(currentCapacity, totalCapacity);
                timer = 0;
            }

        }

        if (InventoryManager.IsOpen) return;

        if (playerNearby && InventoryManager.Pressed("Interact")) 
        {
            Pickup();
        }
    }

    // refill oxygen when player picks up an O2 tank
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("O2") || other.CompareTag("Mini O2"))
        {
            tank = other.gameObject;
            playerNearby = true;
            if (pickupText != null)
                pickupText.text = "";
            InventoryManager.ShowDialogue(
                "OXYGEN SUPPLY",
                "Oxygen will deplete outside the ship. Interact (" + InventoryManager.Bound("Interact") + ") to refill your suit's oxygen.",
                0f,
                "o2_pickup");
        }
       
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("O2") || other.CompareTag("Mini O2"))
        {
            tank = null;
            playerNearby = false;
            if (pickupText != null)
                pickupText.text = "";
            InventoryManager.ClearDialogue("o2_pickup");
        }
    }

    // Refills the player's oxygen, completes the "o2" objective, and shows confirmation dialogue
    private void Pickup() 
    {
        
        playerNearby = false;
        if (pickupText != null)
            pickupText.text = "";

        playerScript.hasOxygen = true;

        if (tank.CompareTag("Mini O2"))
        {
            currentCapacity += miniIncrease;
            oxygenScript.SetHealth(currentCapacity, totalCapacity);
        }
        else if (tank.CompareTag("O2"))
        {
            currentCapacity = totalCapacity;
            oxygenScript.SetMaxHealth(totalCapacity);
        }

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.CompleteSubtask("o2");

        InventoryManager.ClearDialogue("o2_pickup");
        InventoryManager.ShowDialogue(
            "OXYGEN SUPPLY",
            "Oxygen refilled. That should buy enough time to search outside the ship.",
            3.5f,
            "o2_refilled");

        if (tank != null)
        {
            Destroy(tank);
        }
        tank = null;
    }

}
