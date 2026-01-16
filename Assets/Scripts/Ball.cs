using System.Dynamic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Ball : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    float speed = 9.0f;
    Vector3 GetRandomBallDirection()
    {
        int x = 1;
        int y = 1;
        if (Random.Range(0, 2) == 0)
        { // coin flip 
            x *= -1;
        }

        if (Random.Range(0, 2) == 0)
        { // coin flip 
            y *= -1;
        }

        Vector3 dir = new Vector3(x, y, 0);
        return dir;
    }

    private void Launch(Vector3 dir)
    {
        rb.AddForce(dir * speed, ForceMode.Impulse);
    }

    private void Reset()
    {
        transform.position = Vector3.zero; // Reset position
        rb.linearVelocity = Vector3.zero; // Reset velocity
        Launch(GetRandomBallDirection());
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Launch(GetRandomBallDirection());
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x > xBoundary)
        {
            scoreP1++;
            Reset();
        }
        else if (transform.position.x < (xBoundary * -1))
        {
            scoreP2++;
            Reset();
        }
    }
}
