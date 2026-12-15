using UnityEngine;

public class ResidentHouse : BuildingBase
{
    protected override ResourceType ProducedResource => ResourceType.Population;

    public int population = 4;
    public override void OnBuildingClicked()
    {
        base.OnBuildingClicked();
        // Additional logic specific to the cleaning building when clicked
        CollectButton.SetActive(true);
        Debug.Log("ResidentHouse clicked!");
    }

    public override void OnBuildingPlaced()
    {
        base.OnBuildingPlaced();
        CityStatsManager.Instance.AddPopulation(population);
        // Additional logic specific to the fishing building when placed
        Debug.Log("ResidentHouse placed!");
    }

    public override void OnBuildingMoved()
    {
        base.OnBuildingMoved();
        // Additional logic specific to the cleaning building when moved
        Debug.Log("ResidentHouse moved!");
    }

    public override void OnBuildingUpgraded()
    {
        base.OnBuildingUpgraded();
        // Additional logic specific to the cleaning building when upgraded

        if (buildingLevel >= 4)
        {
            UpgradeButton.SetActive(false);
            population = 24;
            CityStatsManager.Instance.AddPopulation(population);
        }
        else if (buildingLevel >= 3)
        {
            population = 14;
            CityStatsManager.Instance.AddPopulation(population);
        }
        else if (buildingLevel >= 2)
        {
            population = 8;
            CityStatsManager.Instance.AddPopulation(population);
        }

        buildingLevel++;
    }

    public override void CollectItem()
    {
    }
}
