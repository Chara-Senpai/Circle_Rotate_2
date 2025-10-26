using UnityEngine;

public class Circling : MonoBehaviour
{

    public Transform center;
    public float speed = 2f; 
    public float radius = 2f;
    public float angle = 0f;
    private bool clockwise = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {

            clockwise = !clockwise;

        }

        if (clockwise)
        angle -= speed * Time.deltaTime;

        else
        angle += speed * Time.deltaTime;

        float x = Mathf.Cos(angle) * radius;
        float y = Mathf.Sin(angle) * radius;

        transform.position = new Vector3(center.position.x + x, center.position.y + y, 0f);

    }
}
