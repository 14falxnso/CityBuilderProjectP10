using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GridSystem gridSystem;
    [SerializeField] private LayerMask buildingLayer = ~0; // set to your Building layer in the Inspector
    [SerializeField] private float maxDistance = 200f;

    private Camera cam;
    private BuildingBase selectedBuilding;

    private void Start()
    {
        cam = Camera.main;

        if (gridSystem == null)
            gridSystem = FindFirstObjectByType<GridSystem>();
    }

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        if (cam == null) cam = Camera.main;
        if (cam == null) return;


        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance, buildingLayer, QueryTriggerInteraction.Ignore))
            return;

        Debug.Log($"Hit: {hit.collider.name} | layer: {LayerMask.LayerToName(hit.collider.gameObject.layer)} | root: {hit.collider.transform.root.name}", hit.collider);

        BuildingBase building = hit.collider.GetComponentInParent<BuildingBase>();
        if (building == null)
            building = hit.collider.GetComponentInChildren<BuildingBase>();

        Debug.Log($"Building found: {building != null}");


        if (building == null) return;

        selectedBuilding = building;
        building.OnBuildingClicked();

    }
}