using UnityEngine;

public class Paddle : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    private float speed = 9.0f;
    float vert;

    void Start()
    {

    }

    void Update()
    {
        vert = Input.GetAxis("Vertical");
    }

    private void FixedUpdate()
    {
        Vector3 movement = Vector3.up * vert * Time.deltaTime * speed;
    }
}
