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
    }

    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Tilemap buildingTilemap;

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
        if (groundTilemap == null) groundTilemap = FindFirstObjectByType<Tilemap>();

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

    public bool Place(TileBase tile, Vector3Int origin)
    {
        if (tile == null)
        {
            Debug.LogError("GridSystem.Place: tile is null. Assign the building tile on the Player.", this);
            return false;
        }

        if (!CanPlace(tile, origin, out string reason))
        {
            Debug.Log($"Can't place: {reason}", this);
            return false;
        }

        Vector3Int[] offsets = GetOffsets(tile);
        var cells = new Vector3Int[offsets.Length];
        for (int i = 0; i < offsets.Length; i++) cells[i] = origin + offsets[i];

        buildingTilemap.SetTile(origin, tile);

        var placement = new Placement { Origin = origin, Tile = tile, Cells = cells };
        foreach (Vector3Int c in cells) placements[c] = placement;

        return true;
    }

    public bool Remove(Vector3Int cell)
    {
        if (placements.TryGetValue(cell, out Placement placement))
        {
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