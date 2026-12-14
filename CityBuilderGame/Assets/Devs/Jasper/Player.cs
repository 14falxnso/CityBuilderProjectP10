using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

public class Player : MonoBehaviour
{
    [SerializeField] private GridSystem gridSystem;
    [SerializeField] private TileBase gebouwOmTeBouwen;

    [SerializeField] private bool isInBuildingMode = false;
    [SerializeField] private KeyCode toggleKey = KeyCode.B;

    [SerializeField] private bool blockClicksOverUI = true;
    [SerializeField] private bool showPreview = true;

    public event Action<GridSystem.Placement> BuildingClicked;

    private Camera cam;
    private Vector3Int lastPreviewCell = new Vector3Int(int.MinValue, int.MinValue, 0);
    private bool previewDirty = true;

    public GridSystem.Placement SelectedBuilding { get; private set; }

    public bool IsInBuildingMode
    {
        get => isInBuildingMode;
        set
        {
            if (isInBuildingMode == value) return;
            isInBuildingMode = value;
            ApplyBuildingMode();
        }
    }

    private void Start()
    {
        cam = Camera.main;

        if (gridSystem == null)
            gridSystem = FindFirstObjectByType<GridSystem>();

        if (gridSystem == null)
        {
            Debug.LogError("Player: no GridSystem found in the scene.", this);
            enabled = false;
            return;
        }

        ApplyBuildingMode();
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
            IsInBuildingMode = !isInBuildingMode;

        if (isInBuildingMode && Input.GetKeyDown(KeyCode.Escape))
            IsInBuildingMode = false;

        if (isInBuildingMode)
            HandleBuilding();
        else
            HandleSelection();
    }

    private void OnDisable()
    {
        if (gridSystem != null) gridSystem.HidePreview();
    }

    private void ApplyBuildingMode()
    {
        gridSystem.SetBuildingMode(isInBuildingMode);
        previewDirty = true;

        if (isInBuildingMode) SelectedBuilding = null;
    }

    private void HandleBuilding()
    {
        if (!TryGetMouseCell(out Vector3Int cell) || IsBlockedByUI())
        {
            gridSystem.HidePreview();
            previewDirty = true;
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (gridSystem.Place(gebouwOmTeBouwen, cell))
                previewDirty = true;
        }
        else if (Input.GetMouseButtonDown(1))
        {
            if (gridSystem.Remove(cell))
                previewDirty = true;
        }

        if (showPreview && (previewDirty || cell != lastPreviewCell))
        {
            lastPreviewCell = cell;
            previewDirty = false;
            gridSystem.ShowPreview(gebouwOmTeBouwen, cell);
        }
    }

    private void HandleSelection()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (IsBlockedByUI()) return;
        if (!TryGetMouseCell(out Vector3Int cell)) return;

        if (!gridSystem.TryGetPlacement(cell, out GridSystem.Placement placement)) return;

        SelectedBuilding = placement;
        Debug.Log($"Selected building at {placement.Origin} ({placement.Tile.name})");
        BuildingClicked?.Invoke(placement);
    }

    private bool TryGetMouseCell(out Vector3Int cell)
    {
        cell = default;

        if (cam == null) cam = Camera.main;
        if (cam == null) return false;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        var plane = new Plane(Vector3.forward, gridSystem.Grid.transform.position);

        if (!plane.Raycast(ray, out float enter)) return false;

        cell = gridSystem.WorldToCell(ray.GetPoint(enter));
        return true;
    }

    private bool IsBlockedByUI() =>
        blockClicksOverUI && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
}