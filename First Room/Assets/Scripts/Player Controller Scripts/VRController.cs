using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit; // Include XR Interaction Toolkit namespace
using UnityEngine.XR;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public InputDevice rightHandController; // Reference to the right hand VR controller
    public Transform vrCamera; // Reference to the VR headset (Camera)
    public float moveSpeed = 5f;
    public float gravity = -15f;
    public float rotateSpeed = 200.0f;

    private Vector3 velocity;
    private bool isGrounded;

    private bool primary2DAxisClick;
    private Vector2 primary2DAxis;

    private void Start()
    {
        rightHandController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        if (!vrCamera)
        {
            vrCamera = Camera.main.transform; // Find the main camera if not assigned
        }
    }

    void Update()
    {
        if (rightHandController.isValid)
        {
            if (rightHandController.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out primary2DAxisClick) && primary2DAxisClick)
            {
                rightHandController.TryGetFeatureValue(CommonUsages.primary2DAxis, out primary2DAxis);

                Vector3 direction = vrCamera.forward * primary2DAxis.y + vrCamera.right * primary2DAxis.x;
                direction.y = 0; // Ignore vertical component of the headset's rotation
                Vector3 movementVector = direction.normalized * moveSpeed * Time.deltaTime;
                controller.Move(movementVector);
            }

            isGrounded = controller.isGrounded;
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }

            velocity.y += gravity * Time.deltaTime;

            controller.Move(velocity * Time.deltaTime);
        }

        // Keyboard and Mouse Input for Non-VR Testing (Can be removed for VR-only gameplay)
        float h = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
        float v = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
        Vector3 movement = transform.forward * v + transform.right * h;
        movement.y = 0;
        controller.Move(movement);

        float yaw = Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;
        transform.Rotate(0, yaw, 0, Space.World);
    }
}
