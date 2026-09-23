using UnityEngine;
using UnityEngine.EventSystems;

// Put on a full-screen UI Image (alpha 0, Raycast Target on) behind the joystick.
// Drags that start on the joystick go to the joystick; drags anywhere else come here.
public class TouchSwipeArea : MonoBehaviour, IDragHandler
{
    private Vector2 dragDeltaThisFrame;
    private int lastDragFrame = -1;

    public void OnDrag(PointerEventData eventData)
    {
        // First drag event this frame: start a fresh total
        if (lastDragFrame != Time.frameCount)
        {
            dragDeltaThisFrame = Vector2.zero;
            lastDragFrame = Time.frameCount;
        }

        dragDeltaThisFrame += eventData.delta; // screen pixels
    }

    public Vector2 GetDragDeltaThisFrame()
    {
        if (lastDragFrame == Time.frameCount)
        {
            return dragDeltaThisFrame;
        }

        return Vector2.zero;
    }
}