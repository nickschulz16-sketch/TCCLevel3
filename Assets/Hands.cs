using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hands : MonoBehaviour
{
    public bool Locked = true;
    public Transform Origin;
    bool returning = false;


    public void Launch()
    {
        Locked = false;
        Invoke("ReturnToOrigin", 1);
    }

    void FixedUpdate()
    {
        if (Locked)
        {
            transform.position = Origin.position;
        }

        if (returning)
        {
            transform.position = Vector3.Lerp(transform.position, Origin.position, 150 * Time.deltaTime);
        }

    }

    void OnTriggerEnter(Collider collider)
    {
        if(collider.CompareTag("Interact"))
        {
            print("aaaaaaaaaaaaaaaa");
        }
    }

    void ReturnToOrigin()
    {
        if (!returning)
        {
            returning = true;
        }
    }
}
