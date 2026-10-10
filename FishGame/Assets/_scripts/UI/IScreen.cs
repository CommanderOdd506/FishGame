using UnityEngine;
using System;

[Serializable]
public enum ScreenID
{
    Shop = 0,
    Inventory = 1,
    Dock = 2,
    Upgrades = 3,
    Licenses = 4,
    Quests = 5
}

public interface IScreen
{

    public ScreenID ScreenID { get; }

    void OnShow();

    void OnHide();
}
