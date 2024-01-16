using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public Transform Player;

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
        if(Player)
        {
            // Check conditions for playing the video
            float dist = Vector3.Distance(Player.position, transform.position);

            if (dist < 3)
            {
                if (!videoPlayer.isPlaying) // Ensure the video isn't already playing
                {
                    planeRenderer.enabled = true;
                    videoPlayer.Play();
                }
            }

            if (!videoPlayer.isPlaying)
            {
                planeRenderer.enabled = false;
            }
        }
    }
}
