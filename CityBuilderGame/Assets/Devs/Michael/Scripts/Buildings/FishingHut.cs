using UnityEngine;

public class FishingHut : BuildingBase
{
    protected override ResourceType ProducedResource => ResourceType.Food;
    public override void OnBuildingClicked()
    {
        base.OnBuildingClicked();
        // Additional logic specific to the fishing building when clicked
        CollectButton.SetActive(true);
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
        Debug.Log("FishingHut upgraded to level " + buildingLevel);
        if (buildingLevel >= 3)
        {
            UpgradeButton.SetActive(false);
        }
    }

}