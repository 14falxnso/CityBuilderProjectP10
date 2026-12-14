using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "Game/Building", fileName = "NewBuilding")]
public class BuildingData : ScriptableObject
{
    [Tooltip("The tile drawn on the Buildings tilemap (also defines the footprint).")]
    public TileBase tile;

    [Tooltip("Optional prefab (any GameObject). If it has a BuildingBase script on it or a child, that is used for logic/UI. Spawned when placed.")]
    public GameObject prefab;
}