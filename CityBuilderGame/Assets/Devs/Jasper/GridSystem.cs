using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[DisallowMultipleComponent]
public class GridSystem : MonoBehaviour
{
    public class Placement
    {
        public Vector3Int Origin;
        public TileBase Tile;
        public Vector3Int[] Cells;
        public GameObject InstanceObject;   // spawned prefab (can be null)
        public BuildingBase Instance;       // BuildingBase found on it (can be null)
    }

    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Tilemap buildingTilemap;
    [SerializeField] private Transform buildingParent;   // spawned building prefabs become children of this

    [SerializeField] private bool requireGroundTile = true;
    [SerializeField, Range(0f, 0.5f)] private float footprintTolerance = 0.1f;

    [SerializeField] private GameObject buildModeVisual;
    [SerializeField] private Color validColor = new Color(0.2f, 1f, 0.2f, 0.6f);
    [SerializeField] private Color invalidColor = new Color(1f, 0.2f, 0.2f, 0.6f);

    private readonly Dictionary<Vector3Int, Placement> placements = new Dictionary<Vector3Int, Placement>();
    private readonly Dictionary<TileBase, Vector3Int[]> offsetCache = new Dictionary<TileBase, Vector3Int[]>();
    private Tilemap previewTilemap;

    public Grid Grid { get; private set; }
    public bool BuildingMode { get; private set; }

    private void Awake()
    {
        if (groundTilemap == null) groundTilemap = GetComponentInChildren<Tilemap>();
        if (groundTilemap == null) groundTilemap = FindAnyObjectByType<Tilemap>();

        if (groundTilemap == null)
        {
            Debug.LogError("GridSystem: no Tilemap found. Assign 'Ground Tilemap'.", this);
            enabled = false;
            return;
        }

        Grid = groundTilemap.layoutGrid;

        if (buildingTilemap == null) buildingTilemap = CreateTilemap("Buildings", 1);
        previewTilemap = CreateTilemap("BuildPreview", 100);

        SetBuildingMode(false);
    }

    private Tilemap CreateTilemap(string objectName, int sortingOffset)
    {
        var go = new GameObject(objectName);
        go.transform.SetParent(Grid.transform, false);

        Tilemap map = go.AddComponent<Tilemap>();
        TilemapRenderer rend = go.AddComponent<TilemapRenderer>();

        var ground = groundTilemap.GetComponent<TilemapRenderer>();
        if (ground != null)
        {
            rend.sortingLayerID = ground.sortingLayerID;
            rend.sortingOrder = ground.sortingOrder + sortingOffset;
        }
        else
        {
            rend.sortingOrder = sortingOffset;
        }
        return map;
    }

    public void SetBuildingMode(bool value)
    {
        BuildingMode = value;
        if (buildModeVisual != null) buildModeVisual.SetActive(value);
        if (!value) HidePreview();
    }

    public Vector3Int WorldToCell(Vector3 worldPos)
    {
        Vector3Int cell = Grid.WorldToCell(worldPos);
        cell.z = 0;
        return cell;
    }

    public bool IsOccupied(Vector3Int cell) =>
        placements.ContainsKey(cell) || buildingTilemap.HasTile(cell);

    public bool TryGetPlacement(Vector3Int cell, out Placement placement) =>
        placements.TryGetValue(cell, out placement);

    public bool CanPlace(TileBase tile, Vector3Int origin) => CanPlace(tile, origin, out _);

    public bool CanPlace(TileBase tile, Vector3Int origin, out string reason)
    {
        reason = null;

        foreach (Vector3Int offset in GetOffsets(tile))
        {
            Vector3Int cell = origin + offset;

            if (requireGroundTile && !groundTilemap.HasTile(cell))
            {
                reason = $"No ground tile at {cell} on '{groundTilemap.name}'.";
                return false;
            }

            if (IsOccupied(cell))
            {
                reason = $"Cell {cell} is already occupied.";
                return false;
            }
        }
        return true;
    }

    public bool Place(BuildingData data, Vector3Int origin)
    {
        if (data == null)
        {
            Debug.LogError("GridSystem.Place: BuildingData is null. Assign it on the Player.", this);
            return false;
        }

        Placement placement = PlaceTile(data.tile, origin);
        if (placement == null) return false;

        if (data.prefab != null)
            SpawnBuilding(data.prefab, placement);

        return true;
    }

    private void SpawnBuilding(GameObject prefab, Placement placement)
    {
        GameObject host = buildingTilemap.GetInstantiatedObject(placement.Origin);

        if (host == null)
        {
            // The tilemap can create its tile object a moment after SetTile, so try again next frame.
            StartCoroutine(SpawnNextFrame(prefab, placement));
            return;
        }

        AttachBuilding(prefab, placement, host.transform);
    }

    private IEnumerator SpawnNextFrame(GameObject prefab, Placement placement)
    {
        yield return null;

        if (!placements.TryGetValue(placement.Origin, out Placement current) || current != placement) yield break;

        GameObject host = buildingTilemap.GetInstantiatedObject(placement.Origin);
        Transform parent = host != null ? host.transform : (buildingParent != null ? buildingParent : buildingTilemap.transform);

        if (host == null)
            Debug.LogWarning("GridSystem: tile has no spawned GameObject. Set the 'Game Object' slot on the tile asset. Using fallback parent.", this);

        AttachBuilding(prefab, placement, parent);
    }

    private void AttachBuilding(GameObject prefab, Placement placement, Transform parent)
    {
        GameObject instance = Instantiate(prefab, parent);
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localRotation = Quaternion.identity;

        placement.InstanceObject = instance;

        // Optional: hook up BuildingBase if the prefab has one (on the root or a child)
        BuildingBase building = instance.GetComponentInChildren<BuildingBase>(true);
        placement.Instance = building;

        if (building != null)
        {
            building.Placement = placement;
            building.OnBuildingPlaced();
        }
    }

    private Placement PlaceTile(TileBase tile, Vector3Int origin)
    {
        if (tile == null)
        {
            Debug.LogError("GridSystem.Place: tile is null. Assign a tile on the BuildingData.", this);
            return null;
        }

        if (!CanPlace(tile, origin, out string reason))
        {
            Debug.Log($"Can't place: {reason}", this);
            return null;
        }

        Vector3Int[] offsets = GetOffsets(tile);
        var cells = new Vector3Int[offsets.Length];
        for (int i = 0; i < offsets.Length; i++) cells[i] = origin + offsets[i];

        buildingTilemap.SetTile(origin, tile);

        var placement = new Placement { Origin = origin, Tile = tile, Cells = cells };
        foreach (Vector3Int c in cells) placements[c] = placement;

        return placement;
    }

    public bool Remove(Vector3Int cell)
    {
        if (placements.TryGetValue(cell, out Placement placement))
        {
            if (placement.InstanceObject != null) Destroy(placement.InstanceObject);

            buildingTilemap.SetTile(placement.Origin, null);
            foreach (Vector3Int c in placement.Cells) placements.Remove(c);
            return true;
        }

        if (buildingTilemap.HasTile(cell))
        {
            buildingTilemap.SetTile(cell, null);
            return true;
        }

        return false;
    }

    public void ShowPreview(TileBase tile, Vector3Int origin)
    {
        if (tile == null) return;

        previewTilemap.ClearAllTiles();
        previewTilemap.SetTile(origin, tile);
        previewTilemap.color = CanPlace(tile, origin) ? validColor : invalidColor;
    }

    public void HidePreview()
    {
        if (previewTilemap != null) previewTilemap.ClearAllTiles();
    }

    private Vector3Int[] GetOffsets(TileBase tile)
    {
        if (tile == null) return new[] { Vector3Int.zero };

        if (!offsetCache.TryGetValue(tile, out Vector3Int[] offsets))
        {
            offsets = ComputeOffsets(tile);
            offsetCache[tile] = offsets;
        }
        return offsets;
    }

    private Vector3Int[] ComputeOffsets(TileBase tile)
    {
        var plainTile = tile as Tile;
        Sprite sprite = plainTile != null ? plainTile.sprite : null;

        if (sprite == null)
        {
            Debug.LogWarning($"GridSystem: '{tile.name}' has no sprite to measure, using a 1x1 footprint.", this);
            return new[] { Vector3Int.zero };
        }

        Vector3 cellSize = Grid.cellSize;
        Vector3 anchor = buildingTilemap.tileAnchor;
        Bounds b = sprite.bounds;

        int minX = Mathf.FloorToInt(anchor.x + b.min.x / cellSize.x + footprintTolerance);
        int maxX = Mathf.CeilToInt(anchor.x + b.max.x / cellSize.x - footprintTolerance) - 1;
        int minY = Mathf.FloorToInt(anchor.y + b.min.y / cellSize.y + footprintTolerance);
        int maxY = Mathf.CeilToInt(anchor.y + b.max.y / cellSize.y - footprintTolerance) - 1;

        if (maxX < minX) minX = maxX = 0;
        if (maxY < minY) minY = maxY = 0;

        var list = new List<Vector3Int>();
        for (int x = minX; x <= maxX; x++)
            for (int y = minY; y <= maxY; y++)
                list.Add(new Vector3Int(x, y, 0));

        return list.ToArray();
    }
}