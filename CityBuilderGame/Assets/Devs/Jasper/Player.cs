using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Player : MonoBehaviour
{
    [SerializeField] private GridSystem gridSystem;
    [SerializeField] public BuildingData buildingToBuild;

    [SerializeField] private bool isInBuildingMode = false;
    [SerializeField] private KeyCode toggleKey = KeyCode.B;

    [SerializeField] private bool blockClicksOverUI = true;
    [SerializeField] private bool showPreview = true;

    public event Action<GridSystem.Placement> BuildingClicked;
    public event Action BuildingDeselected;

    private static readonly List<RaycastResult> uiHits = new List<RaycastResult>();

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

    public void SetBuildingToBuild(BuildingData data)
    {
        buildingToBuild = data;
        previewDirty = true;
    }

    private void Start()
    {
        cam = Camera.main;

        if (gridSystem == null)
            gridSystem = FindAnyObjectByType<GridSystem>();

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

        if (isInBuildingMode) Deselect();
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
            if (gridSystem.Place(buildingToBuild, cell))
            {
                IsInBuildingMode = false;
                return;
            }
        }
        else if (Input.GetMouseButtonDown(1))
        {
            if (gridSystem.Remove(cell))
                previewDirty = true;
        }

        if (showPreview && buildingToBuild != null && (previewDirty || cell != lastPreviewCell))
        {
            lastPreviewCell = cell;
            previewDirty = false;
            gridSystem.ShowPreview(buildingToBuild.tile, cell);
        }
    }

    private void HandleSelection()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (IsPointerOverSelectedBuildingUI()) return;
        if (IsBlockedByUI()) return;
        if (!TryGetMouseCell(out Vector3Int cell)) return;

        if (!gridSystem.TryGetPlacement(cell, out GridSystem.Placement placement))
        {
            Deselect();
            return;
        }

        if (placement != SelectedBuilding)
        {
            Deselect();
            SelectedBuilding = placement;
        }

        if (placement.Instance != null) placement.Instance.OnBuildingClicked();

        Debug.Log($"Selected building at {placement.Origin} ({placement.Tile.name})");
        BuildingClicked?.Invoke(placement);
    }

    private void Deselect()
    {
        if (SelectedBuilding == null) return;

        if (SelectedBuilding.Instance != null) SelectedBuilding.Instance.CloseBuildingUI();
        SelectedBuilding = null;
        BuildingDeselected?.Invoke();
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

    private bool IsPointerOverSelectedBuildingUI()
    {
        if (SelectedBuilding == null || SelectedBuilding.Instance == null) return false;
        if (EventSystem.current == null) return false;

        var data = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
        uiHits.Clear();
        EventSystem.current.RaycastAll(data, uiHits);

        foreach (var hit in uiHits)
        {
            if (SelectedBuilding.Instance.OwnsUIObject(hit.gameObject))
                return true;
        }
        return false;
    }
}