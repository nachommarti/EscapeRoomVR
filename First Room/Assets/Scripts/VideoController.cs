using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public Transform playerTransform;

    Renderer planeRenderer;

    // Start is called before the first frame update
    void Start()
    {
        videoPlayer.playOnAwake = false;
        planeRenderer = GetComponent<Renderer>();
        planeRenderer.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        // Check conditions for playing the video
        if (playerTransform.position.x > 2.5 &&
            playerTransform.position.x < 5 &&
            playerTransform.position.z > -12 &&
            playerTransform.position.z < -7)
        {
            if (!videoPlayer.isPlaying) // Ensure the video isn't already playing
            {
                planeRenderer.enabled = true;
                videoPlayer.Play();
            }
        }

        if (!videoPlayer.isPlaying) { 
            planeRenderer.enabled = false; 
        }
    }
}
