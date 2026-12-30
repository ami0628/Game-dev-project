using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shipMovement : MonoBehaviour
{
    public float speed = 4f;

    private float timeElapsed;
    private Vector3 backShotPos = new Vector3(363.616516f, 85.7249451f, -98.8141403f);

    // Start is called before the first frame update
    void Start()
    {
        timeElapsed = 0;
        transform.position = backShotPos; 
    }

    // Update is called once per frame
    void Update()
    {
        timeElapsed += Time.deltaTime;
        if (timeElapsed > 5 && timeElapsed < 9) { 
            transform.Translate(Vector3.forward * (speed * Time.deltaTime), Space.Self);
            transform.localScale = Vector3.one * Mathf.Max(0.05f, transform.localScale.x - 0.7f * Time.deltaTime);
        }
    }
}
