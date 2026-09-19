using System;

public interface IFishingMinigame
{
    event Action<bool> Finished;
    public void StartMinigame();
    public void Abort();
}
