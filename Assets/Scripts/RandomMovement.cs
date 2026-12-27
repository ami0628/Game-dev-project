using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

[RequireComponent(typeof(NavMeshAgent))]
public class RandomMovement : MonoBehaviour
{
    [Header("Movement")]
    public float range = 10f; //radius of sphere
    public float minDistance = 3f;
    public float viewAngle = 120f;  // total viewing angle in front of alien

    //[Header("Player Detector")]
    //public float visionRange = 20f; // radius for red alien, if player enters this area red alien follows player

    public PlayerDetector detector;

    public float minWait = 2f;
    public float maxWait = 5f;

    private NavMeshAgent agent;
    private Coroutine wanderCoroutine;
    private bool isChasing;

    //public GameObject player;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        StartWandering();
    }

    private void Update() // check if the alien should chase the player (only applies to red aliens)
    {
        bool canChase = CompareTag("Red Alien") && detector != null && detector.player != null;

        if (canChase)
        {
            if (!isChasing)
            {
                isChasing = true;
                StopWandering();
            }

            if (agent.isOnNavMesh)
            {
                agent.SetDestination(detector.player.position);
            }
        }

        else if (isChasing)
        {
            isChasing = false;
            if (agent.isOnNavMesh)
            {
                agent.ResetPath();
            }
            StartWandering();
        }
    }

    IEnumerator Wander()
    {
        yield return new WaitForSeconds(Random.Range(0f, maxWait)); // random first pause so NPC's don't move all together

        while (true)
        {
            Vector3 start = transform.position;

            PickDestination();
            yield return null;

            float giveUp = Time.time + 15f;

            while (agent.isOnNavMesh && (agent.pathPending || agent.remainingDistance > agent.stoppingDistance) && Time.time < giveUp)
            {
                yield return null;
            }
            if (agent.isOnNavMesh)
            {
                agent.ResetPath();
            }

            if (Vector3.Distance(start, transform.position) < minDistance)
            {
                transform.Rotate(0f, 180f, 0f);
            }
            else
            {
                yield return new WaitForSeconds(Random.Range(minWait, maxWait));
            }
        }
    }

    void StartWandering() // call coroutine
    {
        if (wanderCoroutine == null)
        {
            wanderCoroutine = StartCoroutine(Wander());
        }
    }

    void StopWandering() // stop coroutine
    {
        if (wanderCoroutine != null)
        {
            StopCoroutine(wanderCoroutine);
            wanderCoroutine = null;
        }
    }

    void PickDestination()
    {
        if (!agent.isOnNavMesh)
        {
            return;
        }

        float angle = Random.Range(-viewAngle / 2f, viewAngle / 2f);
        Vector3 dir = Quaternion.Euler(0f, angle, 0f) * transform.forward;
        Vector3 target = transform.position + dir * Random.Range(minDistance, range);

        // snap to navmesh if target has crossed boundary
        if (NavMesh.SamplePosition(target, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}

