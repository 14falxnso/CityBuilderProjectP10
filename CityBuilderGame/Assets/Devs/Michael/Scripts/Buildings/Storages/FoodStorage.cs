using UnityEngine;

public class FoodStorage : StoragesBase
{

    private int foodCapacity;
    private int maxCapacity = 100;

    private void Update()
    {
        currentStorage = CityStatsManager.instance.food;
    }
    private void Start()
    {
        currentStorage = CityStatsManager.instance.food;
        maxAmountStorage = 250;
    }

    public override void OnBuildingClicked()
    {
        base.OnBuildingClicked();
        // Additional logic specific to the cleaning building when clicked
        bigTabUI.SetActive(true);
    }

    public override void OnBuildingPlaced()
    {
        base.OnBuildingPlaced();
        // Additional logic specific to the fishing building when placed

    }

    public override void OnBuildingMoved()
    {
        base.OnBuildingMoved();
        // Additional logic specific to the cleaning building when moved

    }

    public override void OnBuildingUpgraded()
    {
        //Upgrade the building, make it more efficient, etc
        //Sounds, animations, etc
        storageLevel++;
        if (storageLevel == 3)
        {
            maxAmountStorage *= 2;
            upgradeButton.SetActive(false);
        }
        else if (storageLevel == 2)
        {
            maxAmountStorage *= 2;
        }
    }

}
