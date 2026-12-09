using System;
using System.Collections.Generic;
using UnityEngine;

public class WaterSystem : MonoBehaviour
{
    [Serializable]
    public struct CellOverride
    {
        public Vector2Int cell;
        [Range(0f, 100f)] public float pollution;
    }

    [Header("References")]
    [SerializeField] private GridSystem gridSystemScript;

    [Header("Generation")]
    public bool pollutedCenter = false;
    public AnimationCurve falloff = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    [Range(0f, 100f)] public float minPollution = 0f;
    [Range(0f, 100f)] public float maxPollution = 100f;

    [Header("Manual Overrides")]
    public List<CellOverride> overrides = new List<CellOverride>();

    [Header("Gizmos")]
    public bool drawGizmos = true;
    [Range(0f, 1f)] public float gizmoAlpha = 0.5f;
    public float gizmoHeight = 0.02f;

    public event Action<Vector2Int, float> OnPollutionChanged;

    private float[,] pollution;

    public int Width => gridSystemScript.gridWidth;
    public int Height => gridSystemScript.gridHeight;

    private void Start()
    {
        if (gridSystemScript == null)
        {
            Debug.LogError("WaterSystem: GridSystem reference missing.", this);
            enabled = false;
            return;
        }

        GenerateFromCenter();
        gridSystemScript.OnBuildingPlaced += HandleBuildingPlaced;
    }

    private void OnDestroy()
    {
        if (gridSystemScript != null)
            gridSystemScript.OnBuildingPlaced -= HandleBuildingPlaced;
    }

    [ContextMenu("Regenerate")]
    public void GenerateFromCenter()
    {
        int w = Width, h = Height;
        pollution = new float[w, h];

        for (int x = 0; x < w; x++)
            for (int z = 0; z < h; z++)
                pollution[x, z] = ComputeCell(x, z, w, h);
    }

    private float ComputeCell(int x, int z, int w, int h)
    {
        float cx = (w - 1) * 0.5f;
        float cz = (h - 1) * 0.5f;
        float maxDist = Mathf.Sqrt(cx * cx + cz * cz);
        if (maxDist < 0.0001f) maxDist = 1f;

        float d = Mathf.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz)) / maxDist;
        float t = Mathf.Clamp01(falloff.Evaluate(d));
        if (pollutedCenter) t = 1f - t;
        float value = Mathf.Lerp(minPollution, maxPollution, t);

        foreach (CellOverride o in overrides)
            if (o.cell.x == x && o.cell.y == z)
                value = Mathf.Clamp(o.pollution, 0f, 100f);

        return value;
    }

    public bool InBounds(Vector2Int cell) =>
        cell.x >= 0 && cell.x < Width && cell.y >= 0 && cell.y < Height;

    public float GetPollution(Vector2Int cell) =>
        (pollution != null && InBounds(cell)) ? pollution[cell.x, cell.y] : -1f;

    public float GetPollutionAtWorld(Vector3 worldPos) =>
        GetPollution(WorldToCell(worldPos));

    public float GetAveragePollution(Vector2Int origin, Vector2Int size)
    {
        float sum = 0f; int count = 0;
        ForEachCell(origin, size, c => { sum += pollution[c.x, c.y]; count++; });
        return count > 0 ? sum / count : -1f;
    }

    public float GetMaxPollution(Vector2Int origin, Vector2Int size)
    {
        float max = -1f;
        ForEachCell(origin, size, c => max = Mathf.Max(max, pollution[c.x, c.y]));
        return max;
    }

    public float GetMinPollution(Vector2Int origin, Vector2Int size)
    {
        float min = float.MaxValue; bool any = false;
        ForEachCell(origin, size, c => { min = Mathf.Min(min, pollution[c.x, c.y]); any = true; });
        return any ? min : -1f;
    }

    public Vector2Int WorldToCell(Vector3 worldPos)
    {
        return new Vector2Int(
            Mathf.FloorToInt((worldPos.x - gridSystemScript.gridX) / gridSystemScript.gridSize),
            Mathf.FloorToInt((worldPos.z - gridSystemScript.gridZ) / gridSystemScript.gridSize));
    }

    public void SetPollution(Vector2Int cell, float value)
    {
        if (!InBounds(cell)) return;
        value = Mathf.Clamp(value, 0f, 100f);
        pollution[cell.x, cell.y] = value;
        OnPollutionChanged?.Invoke(cell, value);
    }

    public void AddPollution(Vector2Int cell, float delta)
    {
        if (InBounds(cell)) SetPollution(cell, pollution[cell.x, cell.y] + delta);
    }

    public void SetPollutionArea(Vector2Int origin, Vector2Int size, float value)
    {
        ForEachCell(origin, size, c => SetPollution(c, value));
    }

    public void AddPollutionArea(Vector2Int origin, Vector2Int size, float delta)
    {
        ForEachCell(origin, size, c => AddPollution(c, delta));
    }

    public void AddPollutionRadius(Vector2Int center, float radiusCells, float delta)
    {
        int r = Mathf.CeilToInt(radiusCells);
        for (int x = -r; x <= r; x++)
        {
            for (int z = -r; z <= r; z++)
            {
                float dist = Mathf.Sqrt(x * x + z * z);
                if (dist > radiusCells) continue;
                AddPollution(new Vector2Int(center.x + x, center.y + z), delta * (1f - dist / radiusCells));
            }
        }
    }

    private void HandleBuildingPlaced(Vector2Int origin, Vector2Int size, GameObject building)
    {
        float avg = GetAveragePollution(origin, size);
        Debug.Log($"Placed '{building.name}' at cell {origin} (size {size}). Avg water pollution under it: {avg:F1}");
    }

    private void ForEachCell(Vector2Int origin, Vector2Int size, Action<Vector2Int> action)
    {
        if (pollution == null) return;
        for (int x = 0; x < size.x; x++)
        {
            for (int z = 0; z < size.y; z++)
            {
                Vector2Int c = new Vector2Int(origin.x + x, origin.y + z);
                if (InBounds(c)) action(c);
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (!drawGizmos || gridSystemScript == null) return;

        int w = Width, h = Height;
        float size = gridSystemScript.gridSize;
        bool live = Application.isPlaying && pollution != null
                    && pollution.GetLength(0) == w && pollution.GetLength(1) == h;

        for (int x = 0; x < w; x++)
        {
            for (int z = 0; z < h; z++)
            {
                float value = live ? pollution[x, z] : ComputeCell(x, z, w, h);

                Color c = Color.HSVToRGB(Mathf.Lerp(0.33f, 0f, Mathf.Clamp01(value / 100f)), 0.85f, 1f);
                c.a = gizmoAlpha;

                Vector3 center = new Vector3(
                    gridSystemScript.gridX + (x + 0.5f) * size,
                    gridSystemScript.gridY,
                    gridSystemScript.gridZ + (z + 0.5f) * size);

                Gizmos.color = c;
                Gizmos.DrawCube(center, new Vector3(size * 0.95f, gizmoHeight, size * 0.95f));
            }
        }
    }
}