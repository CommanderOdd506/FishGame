
using UnityEngine;
using TMPro;

public class FPSCounter : MonoBehaviour
{
    public TextMeshProUGUI fpsText;

    public float updateInterval = 0.5f;

    private float elapsedTime;
    private int frameCount;

    void Update()
    {
        elapsedTime += Time.unscaledDeltaTime;
        frameCount++;

        if (elapsedTime >= updateInterval)
        {
            float fps = frameCount / elapsedTime;

            fpsText.text = "FPS: " + Mathf.RoundToInt(fps);

            elapsedTime = 0f;
            frameCount = 0;
        }
    }
}
