using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class RandomVideoPlayer : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject videoDisplayObject; // the RawImage GameObject

    [Header("Random Delay (seconds)")]
    [SerializeField] private float minimumDelay = 0f;
    [SerializeField] private float maximumDelay = 120f;

    private void Start()
    {
        videoDisplayObject.SetActive(false);
        videoPlayer.isLooping = false;
        videoPlayer.playOnAwake = false;
        videoPlayer.loopPointReached += OnVideoFinished;

        StartCoroutine(PlayAfterRandomDelay());
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoFinished;
    }

    private IEnumerator PlayAfterRandomDelay()
    {
        float randomDelay = Random.Range(minimumDelay, maximumDelay);
        yield return new WaitForSeconds(randomDelay);

        // prepare first so there's no black frame when it turns on
        videoPlayer.Prepare();
        while (!videoPlayer.isPrepared)
            yield return null;

        videoDisplayObject.SetActive(true);
        videoPlayer.Play();
    }

    private void OnVideoFinished(VideoPlayer finishedPlayer)
    {
        videoPlayer.Stop();
        videoDisplayObject.SetActive(false);
    }

    // keeps min from going above max in the Inspector
    private void OnValidate()
    {
        minimumDelay = Mathf.Max(0f, minimumDelay);
        maximumDelay = Mathf.Max(minimumDelay, maximumDelay);
    }
}