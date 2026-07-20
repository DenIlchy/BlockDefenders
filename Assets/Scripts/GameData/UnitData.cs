using UnityEngine;

[CreateAssetMenu(menuName = "Game Data/Unit")]
public class UnitData : ScriptableObject
{
    public string displayName;
    public GameObject prefab;

    [Min(1f)] public float maximumHealth = 10f;
    [Min(0f)] public float attackDamage = 2f;
    [Min(0f)] public float attackSpeed = 1f;
    [Min(0f)] public float movementSpeed = 2f;
}
