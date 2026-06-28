using UnityEngine;
using UnityEngine.UI;

public class DesktopARCamera : MonoBehaviour
{
    private WebCamTexture webcamTexture;
    private RawImage backgroundImage;

    private void Start()
    {
        backgroundImage = GetComponentInChildren<RawImage>();

        if (backgroundImage == null)
        {
            Debug.LogError("No RawImage found!");
            return;
        }

        if (WebCamTexture.devices.Length == 0)
        {
            Debug.LogError("No webcam found!");
            return;
        }

        webcamTexture = new WebCamTexture();
        webcamTexture.Play();

        backgroundImage.texture = webcamTexture;
    }

    private void OnDisable()
    {
        if (webcamTexture != null)
            webcamTexture.Stop();
    }
}