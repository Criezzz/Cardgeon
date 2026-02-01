using UnityEngine;

[ExecuteInEditMode]
public class PixelPerfectScaler : MonoBehaviour
{
    [Header("Settings")]
    public float targetPPU = 64f; // Matches our Asset PPU
    public float scaleFactor = 3f; // 360p x 3 = 1080p

    private Camera _cam;

    void Awake()
    {
        _cam = GetComponent<Camera>();
    }

    void Update()
    {
        if (_cam.orthographic)
        {
            // Formula: Ortho Size = ((Screen Height) / (Scale * PPU)) * 0.5f
            // Using Screen.height to support Windowed mode correctly
            float orthoSize = (Screen.height / (targetPPU * scaleFactor)) * 0.5f;
            
            _cam.orthographicSize = orthoSize;
        }
    }
}
