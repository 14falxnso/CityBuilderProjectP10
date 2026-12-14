using UnityEngine;

public class ResidentHouse : BuildingBase
{
    protected override ResourceType ProducedResource => ResourceType.Bamboo; //Temporary, change to a new ResourceType for population when implemented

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
            ManageButton.SetActive(false);
            population = 24;
        }
        else if (buildingLevel >= 3)
        {
            population = 14;
        }
        else if (buildingLevel >= 2)
        {
            population = 8;
        }

        buildingLevel++;
    }

    public override void CollectItem()
    {
        base.CollectItem();
        //Update in game UI to display the correct count of this building produces
    }
}
