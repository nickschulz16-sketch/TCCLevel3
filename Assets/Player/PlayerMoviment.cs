using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class PlayerMoviment : MonoBehaviour
{
    public float moveSpeed;
    bool grabbing = false;
    public GameObject RightHand;
    public GameObject LeftHand;
    Rigidbody rb;


    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 inputDirection = moveX * transform.right + moveZ * transform.forward;
        if (!grabbing)
        {
            rb.velocity = inputDirection * moveSpeed;
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            Grab();
        }

    }



    void Grab()
    {
        grabbing = true;
        LeftHand.transform.position += LeftHand.transform.forward * 3 * Time.deltaTime;
    }


}
