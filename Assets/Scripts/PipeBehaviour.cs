using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UIElements;

public class PipeBehaviour : MonoBehaviour
{

    float delta = 0;
    float pipeSpeed = -0.2f;
    float destroyX = -15f;


    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        

    }

    // Update is called once per frame
    void Update()
    {

        delta += Time.deltaTime;
        gameObject.transform.position += new Vector3(1*pipeSpeed,0,0) * delta;
        if (gameObject.transform.position.x <= destroyX)
        {
            Destroy(gameObject);
        }
    }
}
