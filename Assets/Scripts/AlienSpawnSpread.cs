using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlienSpawnSpread : MonoBehaviour
{

    public GameObject greenAlien;
    public GameObject redAlien;
    public int numItemsToSpawn = 10;

    public float xSpread = 50;
    public float ySpread = 0;
    public float zSpread = 50;

    // Start is called before the first frame update
    void Start()
    {
        int numGreenAliens = Random.Range(1, numItemsToSpawn - 1);
        int numRedAliens = numItemsToSpawn - numGreenAliens;

        for (int i = 0; i < numItemsToSpawn; i++)
        {
            if(i <= numGreenAliens)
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
        Vector3 randPosition = new Vector3(Random.Range(-xSpread, xSpread), ySpread, Random.Range(-zSpread, zSpread)) + transform.position;
        GameObject clone = Instantiate(alien, randPosition, Quaternion.identity);
    }
}
