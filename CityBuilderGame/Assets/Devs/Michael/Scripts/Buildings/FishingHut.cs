using UnityEngine;

public class FishingHut : BuildingBase
{
    // currenteffiency voor material
    [Range(0, 150)] // food is voor food - logisch he
    public int foodEfficiency = 100;

    public override void OnBuildingClicked()
    {
        base.OnBuildingClicked();
        // Additional logic specific to the cleaning building when clicked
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
        // Additional logic specific to the cleaning building when moved
        Debug.Log("FishingHut moved!");
    }

    public override void OnBuildingUpgraded()
    {
        base.OnBuildingUpgraded();
        // Additional logic specific to the cleaning building when upgraded
        buildingLevel++;

        if (buildingLevel >= 3)
        {
            upgradeButton.SetActive(false);
        }
    }
}
