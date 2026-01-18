using System.IO;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Networking;

public class LrcEditor : MonoBehaviour
{
    // private AudioClip _clip;
    // private Texture2D _texture;
    [SerializeField]
    private EditorContext _context;

    /// <summary>
    /// Loads an audio file & Starts new LRC editing session
    /// </summary>
    /// <param name="path"></param>
    internal void LoadAudio(string path)
    {
        _context = new EditorContext();

        var request = UnityWebRequestMultimedia.GetAudioClip(path, GetAudioType(path));
        var operation = request.SendWebRequest();
        operation.completed += OnAudioLoaded;
    }

    private void OnAudioLoaded(AsyncOperation asyncOperation)
    {
        var request = ((UnityWebRequestAsyncOperation)asyncOperation).webRequest;
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Failed to load audio: " + request.error);
            return;
        }

        _context.Clip = DownloadHandlerAudioClip.GetContent(request);
        Debug.Log("Audio loaded successfully: " + _context.Clip.name);

        var waveformTexture = GenerateWaveformTexture(_context.Clip, 512, 128, Color.white, Color.clear);
        _context.WaveformTexture = waveformTexture;
    }

    private AudioType GetAudioType(string path)
    {
        var extension = Path.GetExtension(path).ToLower();
        return extension switch
        {
            ".mp3" => AudioType.MPEG,
            ".wav" => AudioType.WAV,
            ".ogg" => AudioType.OGGVORBIS,
            ".aiff" or ".aif" => AudioType.AIFF,
            _ => AudioType.UNKNOWN
        };
    }

    private Texture2D GenerateWaveformTexture(AudioClip clip, int width, int height, Color? waveColor = null, Color? backgroundColor = null)
    {
        var texture = new Texture2D(width, height);
        var samples = new float[clip.samples * clip.channels];
        clip.GetData(samples, 0);

        var step = samples.Length / width;
        for (var x = 0; x < width; x++)
        {
            var sum = 0f;
            for (var i = 0; i < step; i++) sum += Mathf.Abs(samples[x * step + i]);
            var average = sum / step;
            var y = (int)(average * height);
            for (var j = 0; j < height; j++)
            {
                var color = j < y ? waveColor ?? Color.yellow : backgroundColor ?? Color.black;
                texture.SetPixel(x, j, color);
            }
        }

        texture.Apply();
        return texture;
    }
#if UNITY_EDITOR
    [SerializeField]
    private string _debugAudioPath = "Assets/Audio/test.mp3";

    [Button]
    private void DebugLoadAudio()
    {
        LoadAudio(_debugAudioPath);
    }
#endif
}