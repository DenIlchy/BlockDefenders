using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/Block")]
public class BlockData : ScriptableObject
{
    public string displayName;
    public int health;
    public int tier;
    public Sprite icon;
    public GameObject prefab;
    public UnitData producedUnit;

    [Min(0.1f)] public float productionInterval = 5f;
}
