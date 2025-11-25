using System.Collections;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class MapBehaviour : MonoBehaviour
{

    [SerializeField]
    GameObject tubePrefab;

    GameObject tube;

    float yPos = 0;
    float delta = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        delta += Time.deltaTime;
        if (delta >= 1)
        {
            StartCoroutine(Spawn());
            delta = 0;
        }
    }


    IEnumerator Spawn()
    {
        yPos = Random.Range(-20,20);
        yield return new WaitForSeconds(0.01f);
        tube = Instantiate(tubePrefab, new Vector3(12, yPos, 0), Quaternion.identity);
    }

}
