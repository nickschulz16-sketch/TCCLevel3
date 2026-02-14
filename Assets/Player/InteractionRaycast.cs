using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionRaycast : MonoBehaviour
{
    public LayerMask interactLayer;
    public float interactionDistance;
    public Transform rayOrigin;

    public GameObject rightHand;
    public GameObject leftHand;



    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Hands handScript = rightHand.GetComponent<Hands>();
            handScript.Launch();
            Rigidbody handRB = rightHand.GetComponent<Rigidbody>();
            handRB.AddForce(rayOrigin.forward * 50, ForceMode.Impulse);
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            Hands handScript = leftHand.GetComponent<Hands>();
            handScript.Launch();
            Rigidbody handRB = leftHand.GetComponent<Rigidbody>();
            handRB.AddForce(rayOrigin.forward * 50, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            Ray raycast = new Ray(rayOrigin.position, rayOrigin.forward);
            RaycastHit hit;
            if (Physics.Raycast(raycast, out hit, interactionDistance, interactLayer))
            {
                IInteractable interactable = hit.collider.gameObject.GetComponent<IInteractable>();
                if (interactable != null)
                {
                    interactable.Interact(gameObject);
                }
            }
        }
    }
}



// sensibilidade da câmera
// "atirar" as mãos para pegar os itens
