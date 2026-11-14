using UnityEngine;

public enum AugmentType { Active, Passive }
[CreateAssetMenu(fileName = "Augment Data", menuName = "Augment Data")]
public class AugmentData : ScriptableObject
{
    public string id;
    public string name;
    public string description;
    public int cost;
    public AugmentType type;
    public Upgrade[] upgrades;
    public Sprite rootNodeSprite;
}

