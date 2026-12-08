using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlienSpawnSpread : MonoBehaviour
{

    public GameObject itemToSpread;
    [SerializeField] public int numItemsToSpawn = 10;

    public float xSpread = 10;
    public float ySpread = 10;
    public float zSpread = 0;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            spreadItem();
        }
    }

    void spreadItem()
    {
        Vector3 randPosition = new Vector3(Random.Range(-xSpread, xSpread), Random.Range(-ySpread, ySpread), zSpread) + transform.position;
        GameObject clone = Instantiate(itemToSpread, randPosition, Quaternion.identity);
    }
}
