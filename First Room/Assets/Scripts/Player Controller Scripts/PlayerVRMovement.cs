using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;

namespace SojaExiles
{
    public class PlayerVRMovement : MonoBehaviour
    {
        private XRController controller;
        private CharacterController characterController;
        public float speed = 5f;

        private void Start()
        {
            controller = GetComponentInChildren<XRController>();
            characterController = GetComponent<CharacterController>();
        }

        // Update is called once per frame
        void Update()
        {
            if (controller.inputDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 inputVector))
            {
                Vector3 moveDirection = transform.TransformDirection(new Vector3(inputVector.x, 0, inputVector.y));

                characterController.Move(moveDirection * speed * Time.deltaTime);
            }
        }
    }
}