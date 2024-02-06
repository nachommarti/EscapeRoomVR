using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CameraControlScript : MonoBehaviour
{
    // speed
    private float moveSpeed = 4.0f;
    private float rotateSpeed = 200.0f;
    //public TutorialScript tutorialScript;
    
    // Start is called before the first frame update
    void Start()
    {
        //tutorialScript = FindObjectOfType(typeof(TutorialScript)) as TutorialScript;
    }

    // Update is called once per frame
    void Update()
    {
        // movement
        float h = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
        float v = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
        // transform.Translate(h, 0, v, Space.Self);
        Vector3 movement = transform.forward * v + transform.right * h;
        movement.y = 0;
        transform.position += movement;
        if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
        {
            //if (tutorialScript != null) StartCoroutine(tutorialScript.ShowInteractTutorial());
        }

        // rotation
        float yaw = Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;
        float pitch = Input.GetAxis("Mouse Y") * rotateSpeed * Time.deltaTime;
        transform.Rotate(0, yaw, 0, Space.World);
        transform.Rotate(-pitch, 0, 0, Space.Self);
    }
}
