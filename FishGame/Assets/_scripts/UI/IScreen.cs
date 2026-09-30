using UnityEngine;
using System;

[Serializable]
public enum ScreenID
{
    Shop = 0,
    Inventory = 1,
}

public interface IScreen
{

    public ScreenID ScreenID { get; }

    void OnShow();

    void OnHide();
}
