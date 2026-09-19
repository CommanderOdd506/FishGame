using UnityEngine;
using UnityEngine.InputSystem;

public class KeyboardMouseInputSource : MonoBehaviour, IInputSource
{
    public InputState ReadInput()
    {
        InputState state = new InputState();

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return state;

        Vector2 move = Vector2.zero;
        if (keyboard.wKey.isPressed) move.y += 1f;
        if (keyboard.sKey.isPressed) move.y -= 1f;
        if (keyboard.dKey.isPressed) move.x += 1f;
        if (keyboard.aKey.isPressed) move.x -= 1f;

        state.Interact = keyboard.spaceKey.wasPressedThisFrame;
        state.StartFishing = keyboard.eKey.wasPressedThisFrame;
        state.Move = move.normalized;
        return state;
    }
}