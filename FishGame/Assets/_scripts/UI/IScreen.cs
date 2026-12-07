using System;

[Serializable]
public enum ScreenID
{
    Shop = 0,
    Inventory = 1,
    Dock = 2,
    Upgrades = 3,
    Licenses = 4,
    Quests = 5,
    Dev = 6,
    Settings = 7,
    Beastiary = 8,
    BossPopup = 9,
    BossReward = 10,
    Plinko = 11,
    Wheel = 12,
    Certificate = 13
}

public interface IScreen
{

    public ScreenID ScreenID { get; }

    void OnShow();

    void OnHide();
}
