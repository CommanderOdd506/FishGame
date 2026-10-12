using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SquishOnK : MonoBehaviour
{
    [SerializeField] private Transform visual;

    private Vector3 originalScale;
    private Vector3 originalPosition;
    private Vector3 centerOffset;
    private Coroutine squishRoutine;

    private void Awake()
    {
        if (visual == null || visual == transform)
        {
            Debug.LogError(
                "Assign Visual to a child object that contains the player model.",
                this
            );
            enabled = false;
            return;
        }

        originalScale = visual.localScale;
        originalPosition = visual.localPosition;

        Renderer[] renderers = visual.GetComponentsInChildren<Renderer>();

        if (renderers.Length > 0)
        {
            Bounds bounds = renderers[0].bounds;

            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            centerOffset = visual.InverseTransformPoint(bounds.center);
        }
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.kKey.wasPressedThisFrame)
        {
            if (squishRoutine != null)
                StopCoroutine(squishRoutine);

            squishRoutine = StartCoroutine(Squish());
        }
    }

    private IEnumerator Squish()
    {
        yield return ScaleTo(
            Scaled(new Vector3(0.96f, 0.96f, 0.96f)),
            0.04f
        );

        yield return ScaleTo(
            Scaled(new Vector3(1.22f, 0.58f, 1.22f)),
            0.09f
        );

        yield return ScaleTo(
            Scaled(new Vector3(1.06f, 1.10f, 1.06f)),
            0.07f
        );

        yield return new WaitForSeconds(0.04f);

        yield return ScaleTo(originalScale, 0.11f);

        squishRoutine = null;
    }

    private Vector3 Scaled(Vector3 multiplier)
    {
        return Vector3.Scale(originalScale, multiplier);
    }

    private IEnumerator ScaleTo(Vector3 endScale, float duration)
    {
        Vector3 startScale = visual.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            t = Mathf.SmoothStep(0f, 1f, t);

            visual.localScale = Vector3.Lerp(startScale, endScale, t);
            KeepVisibleCenterInPlace();

            yield return null;
        }

        visual.localScale = endScale;
        KeepVisibleCenterInPlace();
    }

    private void KeepVisibleCenterInPlace()
    {
        Vector3 scaleDifference = originalScale - visual.localScale;
        Vector3 correction =
            visual.localRotation *
            Vector3.Scale(scaleDifference, centerOffset);

        visual.localPosition = originalPosition + correction;
    }
}