using UnityEngine;

public class FishingHut : BuildingBase
{
    private float countTime;
    [SerializeField] private float radius = 1f;

    public override void OnBuildingClicked()
    {
        base.OnBuildingClicked();
        // Additional logic specific to the fishing building when clicked
        bigTabUI.SetActive(true);
        Debug.Log("FishingHut clicked!");
    }

    public override void OnBuildingPlaced()
    {
        base.OnBuildingPlaced();
        // Additional logic specific to the fishing building when placed
        Debug.Log("FishingHut placed!");
    }

    public override void OnBuildingMoved()
    {
        base.OnBuildingMoved();
        // Additional logic specific to the fishing building when moved
        Debug.Log("FishingHut moved!");
    }

    public override void OnBuildingUpgraded()
    {
        base.OnBuildingUpgraded();
        // Additional logic specific to the fishing building when upgraded
        buildingLevel++;

        if (buildingLevel >= 3)
        {
            upgradeButton.SetActive(false);
        }
    }

    private void CatchFood()
    {
        Collider[] objectsInRadius = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider food in objectsInRadius)
        {
            if (!food.CompareTag("Food")) continue;

            CityStatsManager.instance.food++;
            Destroy(food.gameObject);
        }
    }
}