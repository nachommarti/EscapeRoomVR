using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class KeyScript : MonoBehaviour
{
    public Transform player;

    private void OnMouseDown()
    {
        Debug.Log("Mouse over key");

        if (player)
        {
            float dist = Vector3.Distance(player.position, transform.position);
            if (dist < 5)
            {
                gameObject.SetActive(false);
            }
        }

    }
}
