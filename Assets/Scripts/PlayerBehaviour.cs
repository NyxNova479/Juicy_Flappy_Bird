using UnityEngine;


public class PlayerBehaviour : MonoBehaviour
{

    Rigidbody rb;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.angularVelocity = Vector3.zero;
            rb.AddForce(new Vector3 (0,10,0), ForceMode.Impulse);

        }
    }
}
