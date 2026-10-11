using UnityEngine;
using UnityEngine.EventSystems;

public class FloatingStickBackground : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform stickBackground;

    private RectTransform backgroundParent;
    private Vector2 startingPosition;

    private void Awake()
    {
        backgroundParent = stickBackground.parent as RectTransform;
        startingPosition = stickBackground.localPosition;
        //stickBackground.gameObject.SetActive(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Convert the touch from screen pixels into the background parent's local space
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            backgroundParent, eventData.position, eventData.pressEventCamera, out Vector2 touchPosition);

        stickBackground.localPosition = touchPosition;
        //stickBackground.gameObject.SetActive(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        //stickBackground.gameObject.SetActive(false);
        stickBackground.localPosition = startingPosition;
    }

    // Covers the stick being disabled mid-touch (e.g. a UI screen opening)
    private void OnDisable()
    {
        if (stickBackground != null)
        {
            //stickBackground.gameObject.SetActive(false);
        }
    }
}