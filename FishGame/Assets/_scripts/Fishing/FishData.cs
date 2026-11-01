using UnityEngine;

[CreateAssetMenu(fileName = "Fish Data", menuName = "Fish Data")]
public class FishData : ScriptableObject
{
    public string id;
    public string name;
    public string description;
    public int tier;
    public int price;
    public int stackAmount = 4;
    public Sprite image;
}
