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
    public string userPromptBeginning = "I have a unity \"escape the room\" project. The context of the game: " +
        "I am a person who is really interested in blockchain technologies and want my friend also learn and show " +
        "interest in blockchain technologies, but he never shows interest. So I lock my friend in this " +
        "\"escape the room\" game, so the only way of him escaping is solving puzzles about blockchain technologies " +
        "and by that he will learn things about blockchain technologies. Until finishing the game, the player should " +
        "not know who locked him there.\r\nDuring the game, there is microphone in the room, from there comes a " +
        "voice(actually me, but the player will not understand it, since the voice is anonymous).";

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

    public void PromptToSpeech(string prompt)
    {
        StartCoroutine(SendChatRequest(userPromptBeginning + prompt));
    }

    public void TextToSpeech(string text)
    {
        StartCoroutine(SendSpeechRequest(text));
    }

    IEnumerator SendChatRequest(string userMessage)
    {
        var requestData = new ChatRequestData
        {
            messages = new Message[]
            {
                new Message { role = "system", content = "You are a helpful assistant embedded within a blockchain-themed 'Escape the Room' game. " +
                "Your primary role is to guide the player through various blockchain-related puzzles and challenges. " +
                "While doing so, you should maintain an informal and friendly tone, subtly educating the player about blockchain technology. " +
                "Your responses should be concise, engaging, and designed to assist the player in solving puzzles while fostering a deeper interest " +
                "and understanding of blockchain concepts. You can also mock and taunt the player sometimes since you are actually a close friend." },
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
        public string model = "gpt-4-0125-preview";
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