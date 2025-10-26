using System;
using UnityEngine;

public class MoveScript : MonoBehaviour
{
    public float speed = 3f;
    public float Rotspeed = 180f;
    private Vector3 targetPosition;


    void Start()
    {
        if (transform.position.x < 0)
        {
            targetPosition = new Vector3(10f, transform.position.y, 0f);
        }
        else
        {
            targetPosition = new Vector3(-10f, transform.position.y, 0f);
        }
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        transform.Rotate(0f, 0f, Rotspeed * Time.deltaTime);
        
        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            Destroy(gameObject);
        }

    }
}

