using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float distance = 50f;

    private Vector3 startPos;
    private bool movingRight = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float rightBound = startPos.x + distance;
        float leftBound = startPos.x - distance;
        if (movingRight)
        {
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(rightBound, transform.position.y, transform.position.z), speed * Time.deltaTime);
            if (transform.position.x >= rightBound)
            {
                movingRight = false;
                Flip();
            }
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(leftBound, transform.position.y, transform.position.z), speed * Time.deltaTime);
            if (transform.position.x <= leftBound)
            {
                movingRight = true;
                Flip();
            }
        }

    }
    void Flip()
    {
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }
}
