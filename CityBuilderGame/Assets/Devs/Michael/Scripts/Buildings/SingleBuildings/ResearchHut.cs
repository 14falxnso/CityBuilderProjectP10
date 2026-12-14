using UnityEngine;

public class ResearchHut : BuildingBase
{
    // 
    public override void OnBuildingClicked()
    {
        base.OnBuildingClicked();
        // Additional logic specific to the cleaning building when clicked
        bigTabUI.SetActive(true);
        Debug.Log("ResidentHut clicked!");
    }

    public override void OnBuildingPlaced()
    {
        base.OnBuildingPlaced();
        // Additional logic specific to the fishing building when placed
        Debug.Log("ResidentHut placed!");
    }

    public override void OnBuildingMoved()
    {
        base.OnBuildingMoved();
        // Additional logic specific to the cleaning building when moved
        Debug.Log("ResidentHut moved!");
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
