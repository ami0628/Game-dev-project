using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AlienSpawnSpread : MonoBehaviour
{
    // drag into inspector
    public GameObject greenAlien;
    public GameObject redAlien;
    public int numItemsToSpawn = 10;

    public float xSpread = 50;
    public float ySpread = 0;
    public float zSpread = 50;

    // Start is called before the first frame update
    void Start()
    {
        // randomise number of green and red aliens
        int numGreenAliens = Random.Range(1, numItemsToSpawn - 1);
        int numRedAliens = numItemsToSpawn - numGreenAliens;

        for (int i = 0; i < numItemsToSpawn; i++)
        {
            if(i < numGreenAliens)
            {
                spreadItem(greenAlien);
            }
            else
            {
                spreadItem(redAlien);
            }
        }
    }

    void spreadItem(GameObject alien)
    {
        for (int attempts = 0; attempts < 10; attempts++)
        {
            Vector3 randPosition = new Vector3(Random.Range(-xSpread, xSpread), ySpread, Random.Range(-zSpread, zSpread)) + transform.position; // assign random position to each alien (fixed y)
            if (NavMesh.SamplePosition(randPosition, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                GameObject clone = Instantiate(alien, hit.position, Quaternion.identity); // instantiate the game object in scene
                clone.GetComponent<NavMeshAgent>().Warp(hit.position);
                return;
            }
        }
        Debug.Log("Suitable spawn location not found");
    }
}
