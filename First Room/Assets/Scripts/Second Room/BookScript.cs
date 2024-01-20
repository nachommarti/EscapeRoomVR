using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BookScript : MonoBehaviour
{
    public RawImage bookImage;
    public Text bookText;

    bool isBookOpen;
    bool hasBeenOpened;
    bool mouseClickProcessed;

    void Start()
    {
        isBookOpen = false;
        hasBeenOpened = false;
        mouseClickProcessed = false;
        bookImage.gameObject.SetActive(false);
        bookText.gameObject.SetActive(false);
    }

    private void OnMouseDown()
    {
        bookImage.gameObject.SetActive(true);
        bookText.gameObject.SetActive(true);
        if (!isBookOpen) 
        {
            if (!hasBeenOpened)
            {
                // GPT saying “Oh! Three usages and three couch spots! What a coincidence!”
            }
            isBookOpen = true;
        }
    }

    
    private void Update()
    {
        if (isBookOpen) 
        {
            if (!mouseClickProcessed) mouseClickProcessed = true;
            else
            {
                if (Input.GetMouseButtonDown(0))
                {
                    bookImage.gameObject.SetActive(false);
                    bookText.gameObject.SetActive(false);
                    isBookOpen = false;
                    mouseClickProcessed = false;
                }
            }
        }
    }
}
