/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;


public class VRCameraControlScript : MonoBehaviour
{

    // public XRNode inputSource;
    private float moveSpeed = 4.0f;
    private float rotateSpeed = 200.0f;
    private XRGrabInteractable grabInteractable;


    // Start is called before the first frame update
    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

    }

    // Update is called once per frame
    void Update()
    {
        // Use XR input to move the player
        // Use XR input to move the player
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector3 inputDirection = new Vector3(horizontalInput, 0, verticalInput);
        transform.Translate(inputDirection * moveSpeed * Time.deltaTime);

        // Use XR input to rotate the player
        float rotationInput = Input.GetAxis("RotateThumbstick");
        transform.Rotate(Vector3.up, rotationInput * rotateSpeed * Time.deltaTime);
    }
}

*/