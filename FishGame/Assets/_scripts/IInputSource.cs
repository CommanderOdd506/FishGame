using UnityEngine;

public interface IInputSource
{
    InputState ReadInput();
}

public struct InputState
{
    public Vector2 Move;
}