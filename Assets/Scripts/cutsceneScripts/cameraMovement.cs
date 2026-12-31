using System;
using UnityEngine;

public class cameraMovement : MonoBehaviour
{
    public GameObject explosion;

    private float timeElapsed;
    private Vector3 wideShot = new Vector3(368.94f, 78.07f, 36.47f);

    private Vector3 shipSideShot = new Vector3(340.77f, 94.82f, -5.95f);
    private float shipSideShotEndX = 330.26f;

    private Vector3 planetShot = new Vector3(402.30f, 94.82f, 8.01f);

    private Vector3 shipBackShot = new Vector3(363.600006f, 86.3000031f, -99.2200012f);

    private Vector3 collisionShot = new Vector3(390.019989f, 93.4199982f, 13.8199997f);

    private Boolean exploded = false;
    // Start is called before the first frame update
    void Start()
    {
        timeElapsed = 0;
    }

    // Update is called once per frame
    void Update()
    {
        timeElapsed += Time.deltaTime;

        if (timeElapsed < 3) {transform.position = planetShot;}


        if (timeElapsed > 3 && timeElapsed < 6)
        {
            float coefficient = (timeElapsed - 3) / 3;
            transform.position = new Vector3 (Mathf.Lerp(shipSideShot.x, shipSideShotEndX, coefficient), shipSideShot.y, shipSideShot.z);
        }

        if (timeElapsed > 5 && timeElapsed < 9) { transform.position = shipBackShot; }

        if (timeElapsed > 9) { transform.position = collisionShot; }

        if (timeElapsed > 11.35 && !exploded)
        {
            explosion.SetActive(true);
            explosion.GetComponent<ParticleSystem>()?.Play(true);
            exploded = true;
        }


    }
}
