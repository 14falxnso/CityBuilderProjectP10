using UnityEngine;

public class ResidentHouse : BuildingBase
{

    public int population = 4;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void OnBuildingClicked()
    {
        base.OnBuildingClicked();
        // Additional logic specific to the cleaning building when clicked
        bigTabUI.SetActive(true);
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
            upgradeButton.SetActive(false);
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
}
