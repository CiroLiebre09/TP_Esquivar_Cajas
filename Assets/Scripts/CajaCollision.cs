using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CajaCollision : MonoBehaviour
{
    public CajaMovement movement;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnCollisionEnter(Collision col)
    {
        if(col.gameObject.CompareTag("Player"))
        {
            Destroy(col.gameObject);
            movement.speed = 0f;
            GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezePositionY;
        }
        else if(col.gameObject.CompareTag("Piso"))
        {
            int[] numeros = { -4, 0, 4};
            int elegido = numeros[Random.Range(0, numeros.Length)];
            transform.position = new Vector3(elegido, 7.71f, 0f);
            movement.speed += 0.1f;
        }
    }
}