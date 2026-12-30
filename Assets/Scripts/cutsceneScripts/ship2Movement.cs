using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ship2Movement : MonoBehaviour
{

    public float speed = 12f;

    private float timeElapsed;

    private Vector3 shot1Pos = new Vector3(336.744995f, 94.584877f, -8.50464344f);

    private Boolean movedOnce = false;
    private Vector3 shot2Pos = new Vector3(368.540009f, 91.7900009f, -6.40999985f);

    // Start is called before the first frame update
    void Start()
    {
        timeElapsed = 0;
    }

    // Update is called once per frame
    void Update()
    {
        timeElapsed += Time.deltaTime;
        if (timeElapsed >= 9)
        {
            if (!movedOnce) { transform.position = shot2Pos; movedOnce = true; }
            transform.Translate(Vector3.forward * (speed * Time.deltaTime), Space.Self);
        }
        else { transform.position = shot1Pos; }
    }
}
