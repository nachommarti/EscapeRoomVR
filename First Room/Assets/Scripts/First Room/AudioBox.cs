using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit;

public class AudioBox : XRSimpleInteractable
{
    private string chatApiURL = "https://api.openai.com/v1/chat/completions";
    private string speechApiURL = "https://api.openai.com/v1/audio/speech";
    private string apiKey = "YOUR_API_KEY";
    private AudioSource audioSource; // Reference to the AudioSource component
    private string audioFilePath;
   

    void Start()
    {
        audioSource = GetComponent<AudioSource>(); // Ensure there's an AudioSource component
    }

    void Update()
    {
        if (!audioSource.isPlaying && audioSource.clip != null && System.IO.File.Exists(audioFilePath))
        {
            System.IO.File.Delete(audioFilePath); // Delete the audio file after playing
            audioSource.clip = null;
        }
    }

    /*public void OnMouseDown()
    {
        Debug.Log("Button clicked!");
        StartCoroutine(SendChatRequest("Explain the blockchain technology in 3 sentences!"));
    }*/

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        Debug.Log("Button clicked!");
        StartCoroutine(SendChatRequest("Explain the blockchain technology in 3 sentences!"));
    }

    IEnumerator SendChatRequest(string userMessage)
    {
        var requestData = new ChatRequestData
        {
            messages = new Message[]
            {
                new Message { role = "system", content = "You are a helpful assistant." },
                new Message { role = "user", content = userMessage }
            }
        };

        string json = JsonUtility.ToJson(requestData);
        using (UnityWebRequest webRequest = UnityWebRequest.PostWwwForm(chatApiURL, json))
        {
            byte[] jsonToSend = new System.Text.UTF8Encoding().GetBytes(json);
            webRequest.uploadHandler = (UploadHandler)new UploadHandlerRaw(jsonToSend);
            webRequest.downloadHandler = (DownloadHandler)new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Authorization", "Bearer " + apiKey);

            yield return webRequest.SendWebRequest();

            if (webRequest.isNetworkError || webRequest.isHttpError)
            {
                Debug.LogError("Error: " + webRequest.error);
            }
            else
            {
                var responseObject = JsonUtility.FromJson<ChatResponseData>(webRequest.downloadHandler.text);
                string assistantMessage = responseObject.choices[0].message.content;

                // Start speech synthesis coroutine
                StartCoroutine(SendSpeechRequest(assistantMessage));
            }
        }
    }

    IEnumerator SendSpeechRequest(string text)
    {
        var speechRequestData = new SpeechRequestData
        {
            input = text
        };

        string json = JsonUtility.ToJson(speechRequestData);

        using (UnityWebRequest webRequest = new UnityWebRequest(speechApiURL, "POST"))
        {
            byte[] jsonToSend = new System.Text.UTF8Encoding().GetBytes(json);
            webRequest.uploadHandler = (UploadHandler)new UploadHandlerRaw(jsonToSend);
            webRequest.downloadHandler = (DownloadHandler)new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Authorization", "Bearer " + apiKey);

            yield return webRequest.SendWebRequest();

            if (webRequest.isNetworkError || webRequest.isHttpError)
            {
                Debug.LogError("Error: " + webRequest.error);
            }
            else
            {
                // Save the received MP3 data to a local file
                audioFilePath = Application.persistentDataPath + "/speech.mp3";
                System.IO.File.WriteAllBytes(audioFilePath, webRequest.downloadHandler.data);

                // Load the saved MP3 file into an AudioClip
                using (UnityWebRequest audioRequest = UnityWebRequestMultimedia.GetAudioClip("file://" + audioFilePath, AudioType.MPEG))
                {
                    yield return audioRequest.SendWebRequest();

                    if (audioRequest.isNetworkError || audioRequest.isHttpError)
                    {
                        Debug.LogError("Error loading audio clip: " + audioRequest.error);
                    }
                    else
                    {
                        audioSource.clip = DownloadHandlerAudioClip.GetContent(audioRequest);
                        audioSource.Play();
                    }
                }
            }
        }
    }

    [System.Serializable]
    public class SpeechRequestData
    {
        public string model = "tts-1";
        public string input;
        public string voice = "onyx";
    }

    [System.Serializable]
    public class Message
    {
        public string role;
        public string content;
    }

    [System.Serializable]
    public class ChatRequestData
    {
        public string model = "gpt-3.5-turbo";
        public Message[] messages;
    }

    [System.Serializable]
    public class ChatResponseData
    {
        public Choice[] choices;
    }

    [System.Serializable]
    public class Choice
    {
        public Message message;
    }
}