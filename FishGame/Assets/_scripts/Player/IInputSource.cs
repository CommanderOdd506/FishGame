using UnityEngine;

public interface IInputSource
{
    InputState ReadInput();
}

public struct InputState
{
    public Vector2 Move;
    public Vector2 Look;
    public bool Interact;
    public bool StartFishing;
    public bool OpenInventory;
}