using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

public class VoiceBackendConnection : MonoBehaviour
{
    public static VoiceBackendConnection Instance { get; private set; }

    [Header("Backend Settings")]
    public string serverUrl = "http://127.0.0.1:8000";
    public float connectionTimeout = 5f;

    [Header("Status")]
    public bool isConnected = false;

    [Header("Events")]
    public UnityEngine.Events.UnityEvent OnConnected;
    public UnityEngine.Events.UnityEvent OnDisconnected;
    public UnityEngine.Events.UnityEvent<string> OnMessageReceived;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        StartCoroutine(TestConnection());
    }

    private IEnumerator TestConnection()
    {
        Debug.Log($"[VoiceBackend] Testing connection to {serverUrl}...");

        UnityWebRequest request = UnityWebRequest.Get(serverUrl);
        request.timeout = (int)connectionTimeout;

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            isConnected = true;
            Debug.Log("[VoiceBackend] Connection successful!");
            OnConnected?.Invoke();
        }
        else
        {
            isConnected = false;
            Debug.LogWarning($"[VoiceBackend] Connection failed: {request.error}");
            OnDisconnected?.Invoke();
        }
    }

    public void SendTextToBackend(string text)
    {
        StartCoroutine(SendTextRequest(text));
    }

    private IEnumerator SendTextRequest(string text)
    {
        string endpoint = $"{serverUrl}/process";

        string jsonData = JsonUtility.ToJson(new TextRequest { text = text });
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);

        UnityWebRequest request = new UnityWebRequest(endpoint, "POST");
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.timeout = (int)connectionTimeout;

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string response = request.downloadHandler.text;
            Debug.Log($"[VoiceBackend] Response: {response}");
            OnMessageReceived?.Invoke(response);
        }
        else
        {
            Debug.LogError($"[VoiceBackend] Request failed: {request.error}");
        }
    }

    public void SendAudioToBackend(AudioClip clip)
    {
        StartCoroutine(SendAudioRequest(clip));
    }

    private IEnumerator SendAudioRequest(AudioClip clip)
    {
        string endpoint = $"{serverUrl}/process-audio";

        byte[] audioData = WavUtility.FromAudioClip(clip);

        UnityWebRequest request = new UnityWebRequest(endpoint, "POST");
        request.uploadHandler = new UploadHandlerRaw(audioData);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "audio/wav");
        request.timeout = (int)connectionTimeout;

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string response = request.downloadHandler.text;
            Debug.Log($"[VoiceBackend] Audio response: {response}");
            OnMessageReceived?.Invoke(response);
        }
        else
        {
            Debug.LogError($"[VoiceBackend] Audio request failed: {request.error}");
        }
    }

    [System.Serializable]
    private class TextRequest
    {
        public string text;
    }
}
