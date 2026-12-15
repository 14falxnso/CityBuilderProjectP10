using UnityEngine;

public class TrawlingNet : BuildingBase
{
    protected override ResourceType ProducedResource => ResourceType.Bamboo;

    private static readonly ResourceType[] materials =
    {
        ResourceType.Bamboo,
        ResourceType.Metal,
        ResourceType.Wood
    };

    private readonly int[] storedMaterials = new int[materials.Length];

    public override void OnBuildingClicked()
    {
        base.OnBuildingClicked();
        Debug.Log("TrawlingNet clicked!");
    }

    public override void OnBuildingPlaced()
    {
        base.OnBuildingPlaced();
        Debug.Log("TrawlingNet placed!");
    }

    public override void OnBuildingMoved()
    {
        base.OnBuildingMoved();
        Debug.Log("TrawlingNet moved!");
    }

    public override void OnBuildingUpgraded()
    {
        base.OnBuildingUpgraded();

        if (buildingLevel >= 3 && UpgradeButton != null)
            UpgradeButton.SetActive(false);
    }

    public override void CollectItem()
    {
        if (currentCount >= maxCapacity)
        {
            StartCoroutine(ShowNotification());
            return;
        }

        int index = Random.Range(0, materials.Length);
        storedMaterials[index]++;
        currentCount++;
    }

    public override void CollectStoredItems()
    {
        if (currentCount <= 0) return;
        if (CityStatsManager.Instance == null) return;

        for (int i = 0; i < materials.Length; i++)
        {
            if (storedMaterials[i] <= 0) continue;

            int added = CityStatsManager.Instance.Add(materials[i], storedMaterials[i]);
            storedMaterials[i] -= added;
            currentCount -= added;
        }
    }
}