using UnityEngine;

public class PlayerDetector : MonoBehaviour         // attached to child of red alien so that it doesn't interfere with capsule collider
{
    public Transform player; 

    void OnTriggerEnter(Collider other) // check if player collided with sphere collider
    {
        //Debug.Log("Alien is chasing you");
        if (other.CompareTag("Player"))
            player = other.transform;
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log("Alien doesn't care anymore");
        if (other.CompareTag("Player"))
            player = null;
    }
}