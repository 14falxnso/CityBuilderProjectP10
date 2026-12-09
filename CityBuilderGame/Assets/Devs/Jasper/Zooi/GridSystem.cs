using System.Collections.Generic;
using UnityEngine;

public class GridSystem : MonoBehaviour
{
    [Header("Building")]
    public BuildingSriptable buildingData;
    private GameObject objectToPlace;
    private Vector2Int buildingSize = new Vector2Int(1, 1); // width (X) and depth (Z) in cells
    private float yOffset = 0.5f;                           // half the building's height if pivot is centered
    public KeyCode rotateKey = KeyCode.R;

    [Header("Pivot Correction")]
    private float pivotOffsetX = 0f;
    private float pivotOffsetZ = 0f;

    [Header("Grid")]
    public float gridSize = 1f;
    public int gridWidth = 20;
    public int gridHeight = 20;
    public float gridX = 0f;
    public float gridY = 0.01f;
    public float gridZ = 0f;

    [Header("Grid Lines")]
    public Material lineMaterial;
    public float lineWidth = 0.02f;

    public bool BuildingModeActive = false;

    private GameObject tempObject;
    public GameObject gridParent;
    private Renderer[] tempRenderers;

    private static readonly HashSet<Vector2Int> occupiedCells = new HashSet<Vector2Int>();
    private int rotationSteps = 0;
    private Vector2Int currentOrigin;
    private bool canPlace;

    public event System.Action<Vector2Int, Vector2Int, GameObject> OnBuildingPlaced;
    public Vector2Int CurrentOrigin => currentOrigin;
    public Vector2Int CurrentSize => EffectiveSize;

    private Vector2Int EffectiveSize =>
        (rotationSteps % 2 == 0) ? buildingSize : new Vector2Int(buildingSize.y, buildingSize.x);

    private void Awake()
    {
        objectToPlace = buildingData != null ? buildingData.buildingPrefab : objectToPlace;
        yOffset = buildingData != null ? buildingData.yOffset : yOffset;
        pivotOffsetX = buildingData != null ? buildingData.pivotOffsetX : pivotOffsetX;
        pivotOffsetZ = buildingData != null ? buildingData.pivotOffsetZ : pivotOffsetZ;
        buildingSize = buildingData != null ? buildingData.size : buildingSize;

        BuildingModeActive = true;
        occupiedCells.Clear();
    }


    public void SetBuildingMode(bool active)
    {
        BuildingModeActive = active;

        if (active)
        {
            if (tempObject == null) CreateTempObject();
            if (gridParent == null) DrawGrid();

            tempObject.SetActive(true);
            gridParent.SetActive(true);
        }
        else
        {
            if (tempObject != null) tempObject.SetActive(false);
            if (gridParent != null) gridParent.SetActive(false);
        }
    }

    private void Update()
    {
        if (!BuildingModeActive || tempObject == null) return;

        if (Input.GetKeyDown(rotateKey))
        {
            rotationSteps = (rotationSteps + 1) % 2; // use % 4 if you want all four directions
            tempObject.transform.rotation = Quaternion.Euler(0f, rotationSteps * 90f, 0f);
        }

        UpdateTempPosition();

        if (Input.GetMouseButtonDown(0) && canPlace)
            PlaceObject();
    }

    private void UpdateTempPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out RaycastHit hit)) return;

        Vector2Int size = EffectiveSize;

        int cellX = Mathf.FloorToInt((hit.point.x - gridX) / gridSize);
        int cellZ = Mathf.FloorToInt((hit.point.z - gridZ) / gridSize);

        currentOrigin = new Vector2Int(cellX - size.x / 2, cellZ - size.y / 2);

        tempObject.transform.position = GetPlacementPosition(currentOrigin, size);

        canPlace = IsAreaFree(currentOrigin, size);
        SetTempObjectColor(canPlace ? Color.green : Color.red);
    }

    private Vector3 GetPlacementPosition(Vector2Int origin, Vector2Int size)
    {
        Vector3 center = new Vector3(
            gridX + (origin.x + size.x / 2f) * gridSize,
            yOffset,
            gridZ + (origin.y + size.y / 2f) * gridSize
        );

        Quaternion rot = Quaternion.Euler(0f, rotationSteps * 90f, 0f);
        Vector3 offset = rot * new Vector3(pivotOffsetX, 0f, pivotOffsetZ);

        return center - offset;
    }

    private bool IsAreaFree(Vector2Int origin, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int z = 0; z < size.y; z++)
            {
                Vector2Int cell = new Vector2Int(origin.x + x, origin.y + z);

                bool outOfBounds = cell.x < 0 || cell.x >= gridWidth ||
                                   cell.y < 0 || cell.y >= gridHeight;

                if (outOfBounds || occupiedCells.Contains(cell))
                    return false;
            }
        }
        return true;
    }

    private void PlaceObject()
    {
        Vector2Int size = EffectiveSize;

        GameObject placed = Instantiate(objectToPlace, tempObject.transform.position, tempObject.transform.rotation);

        for (int x = 0; x < size.x; x++)
            for (int z = 0; z < size.y; z++)
                occupiedCells.Add(new Vector2Int(currentOrigin.x + x, currentOrigin.y + z));

        OnBuildingPlaced?.Invoke(currentOrigin, size, placed);
    }

    private void CreateTempObject()
    {
        // Instantiate a scene copy of the prefab. Never modify the prefab asset itself.
        tempObject = Instantiate(objectToPlace);
        tempObject.transform.rotation = Quaternion.Euler(0f, rotationSteps * 90f, 0f);

        foreach (Collider c in tempObject.GetComponentsInChildren<Collider>())
            c.enabled = false;

        tempRenderers = tempObject.GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in tempRenderers)
        {
            Material mat = renderer.material; // safe: this is a scene instance
            Color color = mat.color;
            color.a = 0.5f;
            mat.color = color;

            mat.SetFloat("_Mode", 2);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
        }
    }

    private void SetTempObjectColor(Color color)
    {
        if (tempRenderers == null) return;

        Color tinted = new Color(color.r, color.g, color.b, 0.5f);
        foreach (Renderer renderer in tempRenderers)
            renderer.material.color = tinted;
    }

    private void DrawGrid()
    {
        gridParent = new GameObject("Grid Lines");
        gridParent.transform.SetParent(transform);

        for (int x = 0; x <= gridWidth; x++)
            CreateLine(gridParent.transform,
                new Vector3(gridX + x * gridSize, gridY, gridZ),
                new Vector3(gridX + x * gridSize, gridY, gridZ + gridHeight * gridSize));

        for (int z = 0; z <= gridHeight; z++)
            CreateLine(gridParent.transform,
                new Vector3(gridX, gridY, gridZ + z * gridSize),
                new Vector3(gridX + gridWidth * gridSize, gridY, gridZ + z * gridSize));
    }

    private void CreateLine(Transform parent, Vector3 start, Vector3 end)
    {
        GameObject lineObj = new GameObject("Line");
        lineObj.transform.SetParent(parent);

        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        lr.material = lineMaterial;
        lr.startWidth = lr.endWidth = lineWidth;
        lr.positionCount = 2;
        lr.useWorldSpace = true;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);
    }

    private void OnDrawGizmos()
    {
        if (!BuildingModeActive) return;

        Gizmos.color = Color.red;

        foreach (Vector2Int cell in occupiedCells)
        {
            Vector3 cellCenter = new Vector3(
                gridX + (cell.x + 0.5f) * gridSize,
                gridY,
                gridZ + (cell.y + 0.5f) * gridSize
            );

            Gizmos.DrawWireCube(cellCenter, new Vector3(gridSize * 0.95f, 0.1f, gridSize * 0.95f));
        }
    }
}